using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// TMP 字体图集运行时自愈。
/// 图集贴图被 Resources.UnloadUnusedAssets、资源重载等销毁后，TMP 动态补字会在
/// TryAddCharacterInternal 里访问已销毁的 m_AtlasTextures（MissingReferenceException）。
/// 这里在开窗口、切换语言、卸载资源后检测并重建图集，并用托管引用避免图集再被卸载。
/// </summary>
public static class 字体图集修复
{
    private static readonly List<TMP_FontAsset> 缓存字体 = new List<TMP_FontAsset>();
    private static readonly HashSet<int> 已重建 = new HashSet<int>();
    // 用托管引用持有字体与图集，避免 Resources.UnloadUnusedAssets 把图集贴图销毁。
    // 不用 hideFlags 是为了不弄脏字体资源（避免 TMP 回写把 .asset 改坏）。
    private static readonly HashSet<Object> 图集保护 = new HashSet<Object>();

    /// <summary>扫描所有已加载的字体资源，损坏则重建；未损坏则登记保护引用。可频繁调用。</summary>
    public static void 检查并修复()
    {
        收集字体();
        for (int i = 0; i < 缓存字体.Count; i++)
            修复(缓存字体[i]);
    }

    private static void 收集字体()
    {
        缓存字体.Clear();
        var fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        for (int i = 0; i < fonts.Length; i++)
        {
            var font = fonts[i];
            if (font == null) continue;
            缓存字体.Add(font);
            var fallbacks = font.fallbackFontAssetTable;
            if (fallbacks == null) continue;
            for (int j = 0; j < fallbacks.Count; j++)
            {
                var fallback = fallbacks[j];
                if (fallback != null && !缓存字体.Contains(fallback)) 缓存字体.Add(fallback);
            }
        }
        var defaultFont = TMP_Settings.defaultFontAsset;
        if (defaultFont != null && !缓存字体.Contains(defaultFont)) 缓存字体.Add(defaultFont);
    }

    private static void 修复(TMP_FontAsset font)
    {
        var textures = font.atlasTextures;
        if (textures == null || textures.Length == 0) return;

        // 关键：TMP 动态补字只往"当前页"写，写满后自动滚到下一页。只要下一页是空槽
        //（资源里残留的空图集槽，例如主字体第 30 页），补字就会访问空引用贴图：
        // 编辑器抛 MissingReferenceException 还能继续，打包版会在原生层按非法长度申请内存直接闪退。
        // 所以空槽必须全部补上，不能只补"当前页"那一个。
        int 当前页 = Mathf.Min(font.atlasTextureCount - 1, textures.Length - 1);
        bool 当前页是空槽 = 当前页 >= 0 && textures[当前页] == null;

        // 1) 先用可写的空白贴图补上所有空槽位
        bool 补过空槽 = false;
        for (int i = 0; i < textures.Length; i++)
        {
            if (textures[i] != null) continue;
            textures[i] = 新建空白图集(font);
            补过空槽 = true;
        }
        if (补过空槽) font.atlasTextures = textures;

        // 当前页原本不是空槽：各页字形都在，只登记保护引用即可，不要乱重建
        if (!当前页是空槽 || !已重建.Add(font.GetInstanceID()))
        {
            加保护(font);
            return;
        }

        // 没有源字体或不是动态字体时无法重新烘焙，只能补空槽，避免把已有字形清空
        bool 可重建 = font.atlasPopulationMode == AtlasPopulationMode.Dynamic && font.sourceFontFile != null;
        if (!可重建)
        {
            加保护(font);
            刷新所有文本();
            return;
        }

        // 2) 记录已收录字符，重建后补回，保证不缺字
        List<uint> 字符表 = new List<uint>();
        var characters = font.characterTable;
        if (characters != null)
        {
            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i] != null) 字符表.Add(characters[i].unicode);
            }
        }

        try
        {
            // 3) 清空并重建图集（动态字体，会按需重新生成图集页）
            font.ClearFontAssetData(false);
            if (字符表.Count > 0)
            {
                uint[] 缺失;
                font.TryAddCharacters(字符表.ToArray(), out 缺失);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("字体图集重建失败：" + font.name + " " + e.Message);
            return;
        }

        加保护(font);

        // 4) 让已显示的文本重新取字排版
        刷新所有文本();
        Debug.Log("字体图集已重建：" + font.name + "（补回字符 " + 字符表.Count + " 个）");
    }

    private static void 刷新所有文本()
    {
        var texts = Resources.FindObjectsOfTypeAll<TMP_Text>();
        for (int i = 0; i < texts.Length; i++)
        {
            var text = texts[i];
            if (text != null) text.SetAllDirty();
        }
    }

    private static Texture2D 新建空白图集(TMP_FontAsset font)
    {
        int width = Mathf.Max(1, font.atlasWidth);
        int height = Mathf.Max(1, font.atlasHeight);
        var texture = new Texture2D(width, height, TextureFormat.Alpha8, false);
        texture.name = font.name + "_AtlasRepaired";
        texture.hideFlags = HideFlags.DontSave;
        texture.SetPixels32(new Color32[width * height]);
        texture.Apply(false, false);
        图集保护.Add(texture);
        return texture;
    }

    private static void 加保护(TMP_FontAsset font)
    {
        图集保护.Add(font);
        var textures = font.atlasTextures;
        if (textures == null) return;
        for (int i = 0; i < textures.Length; i++)
        {
            var texture = textures[i];
            if (texture != null) 图集保护.Add(texture);
        }
    }
}
