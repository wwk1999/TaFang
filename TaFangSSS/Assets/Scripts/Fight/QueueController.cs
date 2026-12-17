using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Config;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QueueController:XSingleton<QueueController>
{
    [NonSerialized] public Queue<主页秘境item> 主页秘境itemQueue = new Queue<主页秘境item>();

    // 所有伤害数字共享同一个 World Space Canvas：1500 个数字同层合批为 1 个 draw call，
    // 避免每个数字自带 Canvas 导致的独立批次与逐 Canvas 重建开销
    private Transform _伤害数字CanvasRoot;
    public Transform 伤害数字CanvasRoot
    {
        get
        {
            if (_伤害数字CanvasRoot == null)
            {
                var go = new GameObject("伤害数字Canvas");
                go.layer = 5; // UI 层
                var canvas = go.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.sortingOrder = 10000;
                var rt = (RectTransform)go.transform;
                rt.SetParent(transform, false);
                rt.localPosition = Vector3.zero;
                rt.localRotation = Quaternion.identity;
                rt.localScale = Vector3.one;
                rt.sizeDelta = new Vector2(100f, 100f);
                _伤害数字CanvasRoot = rt;
            }
            return _伤害数字CanvasRoot;
        }
    }

    [NonSerialized] public Queue<黑暗印记爆炸> 黑暗印记爆炸Queue = new Queue<黑暗印记爆炸>();

    [NonSerialized] public Queue<伤害数字> 伤害数字Queue = new Queue<伤害数字>();
    [NonSerialized] public Queue<Spine纯显示一次> 普通怪死亡Queue = new Queue<Spine纯显示一次>();
    [NonSerialized] public Queue<Spine纯显示一次> 精英怪死亡Queue = new Queue<Spine纯显示一次>();
    [NonSerialized] public Queue<Spine纯显示一次> 首领怪死亡Queue = new Queue<Spine纯显示一次>();
    [NonSerialized] public Queue<普通怪> 普通怪Queue = new Queue<普通怪>();
    [NonSerialized] public Queue<精英怪> 精英怪Queue = new Queue<精英怪>();
    [NonSerialized] public Queue<首领怪> 首领怪Queue = new Queue<首领怪>();
    
    [NonSerialized] public Queue<序列纯显示一次> 电魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 黑暗飞箭PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 黑暗剑气PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 物理箭PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 紫鬼弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 黑暗花魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 冰爆气魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 电龙魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 电爆气魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 冰大魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 火虎魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 黑暗魔法弹PengQueue = new Queue<序列纯显示一次>();
    [NonSerialized] public Queue<序列纯显示一次> 丹童神通PengQueue = new Queue<序列纯显示一次>();

    
    [NonSerialized] public Queue<普通魔法弹带peng> 电魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 黑暗飞箭Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 黑暗剑气Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 物理箭Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 紫鬼弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 黑暗花魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 冰爆气魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 电龙魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 电爆气魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 冰大魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 火虎魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 黑暗魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 普通火魔法弹Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized] public Queue<普通魔法弹带peng> 冰剑气Queue = new Queue<普通魔法弹带peng>();

    
    
    [NonSerialized]public Queue<序列一次伤害技能>冰刺Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<石敢当锤子>石敢当锤子Queue = new Queue<石敢当锤子>();
    [NonSerialized]public Queue<序列一次伤害技能>玄女技能Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>龟丞相技能Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>落雷Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>嫦娥技能Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>冰龙Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>黑暗符Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>冰符Queue = new Queue<冰符>();
    [NonSerialized]public Queue<冰符>火符Queue = new Queue<冰符>();
    [NonSerialized]public Queue<冰符>盘古拳Queue = new Queue<冰符>();
    [NonSerialized] public Queue<循环伤害技能> 冰旋风Queue = new Queue<循环伤害技能>();
    [NonSerialized] public Queue<Spine一次伤害> 陨石Queue = new Queue<Spine一次伤害>();
    [NonSerialized]public Dictionary<Collider2D,MonsterBase>MonsterColliderDic = new Dictionary<Collider2D,MonsterBase>();

    
    
    
    
    
    
    [NonSerialized] public Queue<普通魔法弹带peng> 丹童神通Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized]public Queue<冰符>云霄神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>元始神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>哪吒神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>土地神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>多闻天王神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized] public Queue<普通魔法弹带peng> 太白金星神通Queue = new Queue<普通魔法弹带peng>();
    [NonSerialized]public Queue<冰符>嫦娥神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<冰符>孙悟空神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>常曦神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>广木天王神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>月老神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>杨戬神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>河伯神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>牛魔王神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>玄女神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>琼霄神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>盘古神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>石敢当神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>碧霄神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>老子神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>羲和神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<冰符>通天神通Queue = new Queue<冰符>();
    [NonSerialized]public Queue<序列一次伤害技能>雷震子神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<序列一次伤害技能>鸿钧神通Queue = new Queue<序列一次伤害技能>();
    [NonSerialized]public Queue<冰符>龟丞相神通Queue = new Queue<冰符>();

    
    
    protected override void Awake()
    {
        // 30fps 节流在部分机器上受光标位置影响（鼠标在窗口内/外节流行为不同），
        // 叠加 3 倍速后造成怪物移动速度不一致；60fps 消除该差异
        Application.targetFrameRate = 60;
        DontDestroyOnLoad(gameObject);
        // 临时诊断：画布刷新阶段探针（定位崩溃后整段删除）
        Canvas.willRenderCanvases += 诊断画布刷新;
    }

    // 临时诊断：原地重置后统计剩余帧，逐帧打印阶段，定位崩溃发生在 Update 前/后还是画布刷新阶段
    public static int 诊断剩余帧 = 0;

    private void 诊断画布刷新()
    {
        if (诊断剩余帧 <= 0) return;
        Debug.Log("[诊断] 画布刷新 frame=" + Time.frameCount + " 剩=" + 诊断剩余帧);
        // 找出会污染 UI 合批的脏数据：非法 Rect / 非法缩放 / 超长文本 / 字体图集丢失
        int graphicCount = 0, tmpCount = 0;
        foreach (var g in FindObjectsOfType<UnityEngine.UI.Graphic>(true))
        {
            graphicCount++;
            Rect r = g.rectTransform.rect;
            Vector3 p = g.rectTransform.position;
            Vector3 s = g.rectTransform.lossyScale;
            bool bad = float.IsNaN(r.width) || float.IsNaN(r.height) || float.IsInfinity(r.width) ||
                       float.IsInfinity(r.height) || float.IsNaN(p.x) || float.IsNaN(p.y) ||
                       float.IsNaN(s.x) || float.IsNaN(s.y) || s.x == 0f || s.y == 0f ||
                       Mathf.Abs(r.width) > 200000f || Mathf.Abs(r.height) > 200000f;
            if (bad)
            {
                string extra = "";
                var img = g as UnityEngine.UI.Image;
                if (img != null) extra = " fill=" + img.fillAmount + " type=" + img.type;
                Debug.LogWarning("[诊断] 非法UI: " + g.name + " w=" + r.width + " h=" + r.height +
                    " pos=" + p + " scale=" + s + extra);
            }
        }
        bool 已报图集缺失 = false;
        foreach (var t in FindObjectsOfType<TMPro.TMP_Text>(true))
        {
            tmpCount++;
            int meshVerts = t.mesh != null ? t.mesh.vertexCount : -1;
            if ((t.text != null && t.text.Length > 200) || meshVerts > 20000 ||
                (t.textInfo != null && t.textInfo.characterCount > 2000))
            {
                string head = t.text != null && t.text.Length > 40 ? t.text.Substring(0, 40) : t.text;
                Debug.LogWarning("[诊断] 异常文本: " + t.name + " len=" + (t.text != null ? t.text.Length : -1) +
                    " chars=" + (t.textInfo != null ? t.textInfo.characterCount : -1) +
                    " verts=" + meshVerts + " 开头=" + head);
            }
            if (!已报图集缺失 && t.font != null && t.font.atlasTextures != null)
            {
                for (int i = 0; i < t.font.atlasTextures.Length; i++)
                {
                    if (t.font.atlasTextures[i] == null)
                    {
                        Debug.LogWarning("[诊断] 字体图集丢失: " + t.name + " 字体=" + t.font.name + " 第" + i + "页");
                        已报图集缺失 = true;
                        break;
                    }
                }
            }
        }
        Debug.Log("[诊断] 统计 Graphic=" + graphicCount + " TMP=" + tmpCount + " timeScale=" + Time.timeScale);
    }

    private void Update()
    {
        if (诊断剩余帧 > 0)
        {
            诊断剩余帧--;
            Debug.Log("[诊断] Update 帧首 frame=" + Time.frameCount + " 剩=" + 诊断剩余帧);
        }
    }

    private void LateUpdate()
    {
        if (诊断剩余帧 > 0)
        {
            Debug.Log("[诊断] LateUpdate 帧尾 frame=" + Time.frameCount + " 剩=" + 诊断剩余帧);
        }
    }

    /// <summary>
    /// 退出战斗前调用：停用所有仍在飞行/播放的池化战斗对象（怪物、弹道、死亡特效、伤害数字等）。
    /// 这些对象都挂在 DontDestroyOnLoad 的 QueueController 下会跨场景存活，
    /// 若保持 active 回到 UIScene，它们的 Update 访问 FightController.S 时
    /// XSingleton 找不到实例会自动 new 一个 FightController 挂到 UIScene 上。
    /// </summary>
    public void 回收所有战斗对象()
    {
        // 先把场上活怪回池：只停用的话它们永远回不到队列，下次 Init 按队列数量补齐时
        // 又会 new 一批，越打越多（实测 Graphics 堆到 3.9 万、TMP 文本 1.2 万）
        回收活怪();
        // 仍在播放/飞行中的池化对象：必须走各自统一的回池入口，而不是直接停用。
        // 这些特效的"回池"都写在播放结束回调里（Spine 事件结束 / 序列结束 / Invoke / 协程），
        // 被外部停用后回调不会再触发，对象永远回不到队列；而 Init 只按队列数量补齐，
        // 于是每轮战斗都再 new 一批，越打越多（Spine 特效泄漏）。
        // 没有统一回池入口的少数特效（陨石等）直接销毁，由下一轮预热按需补建，总量始终有界。
        // 注意：未激活的对象已在各自队列里，必须保留
        Scene 战斗场景 = SceneManager.GetSceneByName("FightScene");
        bool 可以回池 = 战斗场景.IsValid() && 战斗场景.isLoaded;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i);
            if (child == _伤害数字CanvasRoot) continue;
            var go = child.gameObject;
            if (!go.activeSelf) continue;
            var 怪 = go.GetComponent<MonsterBase>();
            if (怪 != null && 怪.Collider2D != null) MonsterColliderDic.Remove(怪.Collider2D);
            if (可以回池 && 回池特效(go)) continue;
            if (是池化战斗对象(go)) Destroy(go);
            else go.SetActive(false);   // 主页秘境item / 藏品百科item 等常驻 UI，只停用
        }
        // 伤害数字/黑暗印记爆炸挂在 Canvas 根节点下，停用时保持 Canvas 根节点本身 active
        if (_伤害数字CanvasRoot != null)
        {
            for (int i = 0; i < _伤害数字CanvasRoot.childCount; i++)
            {
                var child = _伤害数字CanvasRoot.GetChild(i);
                if (!child.gameObject.activeSelf) continue;
                // 激活中的伤害数字/印记爆炸是"借出未回池"的：直接停用会让它们的
                // DOTween.OnComplete / Invoke 永远不触发，也就永远不入队，必须走各自 Hide() 回池
                var 数字 = child.GetComponent<伤害数字>();
                if (数字 != null)
                {
                    数字.Hide();
                    continue;
                }
                var 爆炸 = child.GetComponent<黑暗印记爆炸>();
                if (爆炸 != null)
                {
                    爆炸.Hide();
                    continue;
                }
                child.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 让"仍在播放/飞行中"的特效走各自统一的回池入口，返回 true 表示已回池。
    /// 这些特效原本只在播放结束回调里回池，被外部直接停用就会永远滞留在场景里。
    /// </summary>
    private bool 回池特效(GameObject go)
    {
        // 怪物死亡特效（普通/精英/首领共用 Spine纯显示一次）
        var 死亡 = go.GetComponent<Spine纯显示一次>();
        if (死亡 != null)
        {
            FightController.S.Spine纯显示一次Hide(死亡, 死亡.特效Type, go);
            return true;
        }
        // 弹幕命中 Peng 特效
        var peng = go.GetComponent<序列纯显示一次>();
        if (peng != null)
        {
            FightController.S.序列纯显示一次Hide(peng, peng.pengType, go);
            return true;
        }
        // 魔法弹本体
        var 魔法弹 = go.GetComponent<普通魔法弹带peng>();
        if (魔法弹 != null)
        {
            FightController.S.普通魔法弹Hide(魔法弹, 魔法弹.Type, go);
            return true;
        }
        // 序列类技能（落雷/冰龙/神通等）与冰符类的 Hide() 内部依赖成员引用（Obj/obj 未被赋值），
        // 直接调用会空引用，统一交给下面的销毁兜底

        // 持续伤害技能（冰旋风）
        var 循环 = go.GetComponent<循环伤害技能>();
        if (循环 != null)
        {
            循环.Hide();
            return true;
        }
        // 石敢当锤子
        var 锤子 = go.GetComponent<石敢当锤子>();
        if (锤子 != null)
        {
            锤子.Hide();
            return true;
        }
        return false;
    }

    /// <summary>
    /// 是否是"战斗期间才借出"的池化对象（怪物 / 攻击特效 / 死亡特效）。
    /// 注意 主页秘境item、藏品百科item 这类常驻 UI 也在 QueueController 下，不能算进来。
    /// </summary>
    private static bool 是池化战斗对象(GameObject go)
    {
        return go.GetComponent<MonsterBase>() != null ||
               go.GetComponent<Spine纯显示一次>() != null ||
               go.GetComponent<序列纯显示一次>() != null ||
               go.GetComponent<普通魔法弹带peng>() != null ||
               go.GetComponent<序列一次伤害技能>() != null ||
               go.GetComponent<冰符>() != null ||
               go.GetComponent<循环伤害技能>() != null ||
               go.GetComponent<Spine一次伤害>() != null ||
               go.GetComponent<石敢当锤子>() != null;
    }

    /// <summary>
    /// 把场上还活着的怪物回池（与 MonsterBase.Die 的回收逻辑一致，但不做击杀/胜利判定）。
    /// 失败原地重开、退出战斗都要调，否则"借出未回池"的怪会一直留在场景里当垃圾占内存。
    /// </summary>
    public void 回收活怪()
    {
        // 不在战斗场景时直接返回：避免 FightController.S 找不到实例又凭空 new 一个挂到 UIScene 上
        Scene fightScene = SceneManager.GetSceneByName("FightScene");
        if (!fightScene.IsValid() || !fightScene.isLoaded) return;
        var 控制器 = FightController.S;
        foreach (var monster in 控制器.当前怪物Set.ToList())
        {
            if (monster == null || monster.isDead) continue;
            monster.isDead = true;   // 与 Die 互斥：飞行中的弹幕再调 Hurt/Die 不会重复入队
            switch (MonsterConfig.MonsterTypeDic[monster.MonsterTypeName])
            {
                case MonsterType.Normal: 普通怪Queue.Enqueue(monster as 普通怪); break;
                case MonsterType.Elite: 精英怪Queue.Enqueue(monster as 精英怪); break;
                case MonsterType.Boss: 首领怪Queue.Enqueue(monster as 首领怪); break;
            }
            for (int i = 1; i <= 7; i++)
            {
                控制器.Monster分区Dic[i].Remove(monster);
            }
            monster.gameObject.SetActive(false);
        }
        控制器.当前怪物Set.Clear();
    }

    /// <summary>
    /// 退出战斗时调用：回收池化战斗对象，并在新场景加载后强制重建一次 UGUI 全局画布排序。
    /// 单场景切换后常驻的伤害数字 Canvas(order10000) 与新场景 Canvas 的全局排序缓存
    /// 可能不重算（Game视图层级错、Scene视图对，手动改一次任意 sortingOrder 即恢复），
    /// 这里在加载完成后的帧用"order+1再还原"模拟该手动操作。
    /// </summary>
    public void 退出战斗()
    {
        回收所有战斗对象();
        StartCoroutine(场景切换后刷新画布排序());
    }

    /// <summary>additive 返回道场后也可调：仅刷新画布排序，不回收战斗对象</summary>
    public void 下一帧刷新画布排序()
    {
        StartCoroutine(场景切换后刷新画布排序());
    }

    /// <summary>
    /// 战斗弹窗"再战一次/重试"：卸载当前战斗场景，重新走 LoadScene→FightScene 加载流程。
    /// 必须由常驻的 QueueController 执行协程：弹窗自身在 FightScene 里，场景一卸载协程就中断。
    /// 绝不能用 Single LoadScene：会把常驻的 UIScene 一起卸掉（WindowController/MainWindow 全挂
    /// 在 UIScene 下会被销毁，之后单例在 FightScene 重建、UIScene 重载，两套 UI 混杂导致画布排序必乱）。
    /// </summary>
    public void 重开战斗()
    {
        StartCoroutine(重开战斗协程());
    }

    private IEnumerator 重开战斗协程()
    {
        回收所有战斗对象();
        // 卸载战斗场景 + 可能残留的加载场景（LoadWindow 完成任务后已会自行卸载 LoadScene）。
        // 注意：场景未加载时 UnloadSceneAsync(名字) 会直接抛异常，必须先判断 isLoaded
        AsyncOperation unloadFight = null;
        AsyncOperation unloadLoad = null;
        Scene fightScene = SceneManager.GetSceneByName("FightScene");
        if (fightScene.IsValid() && fightScene.isLoaded)
        {
            unloadFight = SceneManager.UnloadSceneAsync("FightScene");
        }
        Scene 残留loadScene = SceneManager.GetSceneByName("LoadScene");
        if (残留loadScene.IsValid() && 残留loadScene.isLoaded)
        {
            unloadLoad = SceneManager.UnloadSceneAsync("LoadScene");
        }
        while ((unloadFight != null && !unloadFight.isDone) ||
               (unloadLoad != null && !unloadLoad.isDone))
        {
            yield return null;
        }
        Debug.Log("[诊断] 重开战斗 卸载场景完成 frame=" + Time.frameCount);
        // 先保护字体：Player 里 UnloadUnusedAssets 会真的销毁已无人引用的中文动态字体
        //（含多页图集），之后新战斗场景渲染中文时 TMP 拿到已销毁字体，会在原生层算出
        // 非法长度（负数）去分配内存，直接崩溃闪退。字体图集修复只能在卸载后补空槽，
        // 救不回被销毁的字体资源，所以保护必须放在卸载之前。
        字体图集修复.检查并修复();
        // 同"退出战斗回道场"：卸载场景后释放它引用的原生资源，防止重开循环累积
        yield return Resources.UnloadUnusedAssets();
        字体图集修复.检查并修复();
        Debug.Log("[诊断] 重开战斗 卸载未使用资源完成 frame=" + Time.frameCount);
        // additive 重新走加载流程，LoadWindow.Start 会自动加载新 FightScene 并切换 active scene
        var load = SceneManager.LoadSceneAsync("LoadScene", LoadSceneMode.Additive);
        while (load != null && !load.isDone)
        {
            yield return null;
        }
        var loadScene = SceneManager.GetSceneByName("LoadScene");
        if (loadScene.IsValid() && loadScene.isLoaded)
        {
            SceneManager.SetActiveScene(loadScene);
        }
        ObserverModuleManager.S.SendEvent("设置护盾");
    }

    /// <summary>
    /// 战斗弹窗"退出"：卸载战斗场景，直接切回还活着的 UIScene（不重载）。
    /// 原来的 Single LoadScene("UIScene") 会把旧 UIScene 连同挂在其下的
    /// WindowController/MainWindow/所有窗口销毁再重建，破坏 additive 双场景架构。
    /// </summary>
    public void 退出战斗回道场()
    {
        退出战斗();
        StartCoroutine(卸载战斗场景回道场协程());
    }

    private IEnumerator 卸载战斗场景回道场协程()
    {
        AsyncOperation unload = null;
        Scene fightScene = SceneManager.GetSceneByName("FightScene");
        if (fightScene.IsValid() && fightScene.isLoaded)
        {
            unload = SceneManager.UnloadSceneAsync("FightScene");
        }
        while (unload != null && !unload.isDone)
        {
            yield return null;
        }
        Debug.Log("[诊断] 退出战斗 卸载场景完成 frame=" + Time.frameCount);
        // 卸载前先登记字体与图集的托管引用，避免 Player 里把中文动态字体一起销毁
        //（销毁后 TMP 补字走原生路径会崩溃，详见"重开战斗协程"里的说明）
        字体图集修复.检查并修复();
        // 场景卸载不会自动释放它引用的原生资源（纹理/材质/动画等），
        // 每次往返战斗会累积一套场景资源导致内存只涨不降，必须手动卸载未使用资源
        yield return Resources.UnloadUnusedAssets();
        // 卸载未使用资源可能连带销毁 TMP 图集贴图，立即检查修复，避免之后补字报错
        字体图集修复.检查并修复();
        Debug.Log("[诊断] 退出战斗 卸载未使用资源完成 frame=" + Time.frameCount);
        Scene uiScene = SceneManager.GetSceneByName("UIScene");
        if (uiScene.IsValid() && uiScene.isLoaded)
        {
            SceneManager.SetActiveScene(uiScene);
            WindowController.S.打开窗口(WindowController.S.MainWindow);
        }
        else
        {
            // 兜底：UIScene 意外不在了（例如旧存档冷启动路径），才整体重载
            SceneManager.LoadScene("UIScene");
        }
    }

    private IEnumerator 场景切换后刷新画布排序()
    {
        // 等两帧：第1帧新场景 Awake/Start 完成，第2帧确保 Instantiate 的窗口 Canvas 全部注册
        yield return null;
        yield return null;
        // 用 Canvas.ForceUpdateCanvases() 替代之前的批量 +1/-1 hack：
        // FindObjectsOfType 跨两帧 +1/-1 会导致漏减、sortingOrder 永久偏移，
        // ForceUpdateCanvases 不碰任何 sortingOrder 属性，只更新 UGUI 内部排序缓存
        Canvas.ForceUpdateCanvases();
    }

    
    public IEnumerator InitHeroSkill()
    {
        var herolist=PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1];
        int count = 0;
        foreach (var hero in herolist)
        {
            if (HeroConfig.HeroSkillDic.ContainsKey(hero)&&hero!=HeroType.None)
            {
                foreach (var item in HeroConfig.HeroSkillDic[hero].攻击特效List)
                {
                    StartCoroutine(Init攻击特效(item));
                }
                foreach (var item in HeroConfig.HeroSkillDic[hero].PengList)
                {
                    StartCoroutine(InitPeng(item));
                }
            }
        }

        yield return null;
    }
    
    
    public IEnumerator InitPeng(PengType type,int fream=10)
    {
        int count = 0;
        for (int i = 0; i < 100; i++)
        {
            switch (type)
            {
                case PengType.电魔法弹Peng:
                    if (电魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 电魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/电魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    电魔法弹Peng.gameObject.SetActive(false);
                    电魔法弹PengQueue.Enqueue(电魔法弹Peng);
                    break;
                case PengType.黑暗飞箭Peng:
                    if (黑暗飞箭PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗飞箭Peng = Instantiate(Resources.Load("Prefabs/特效/黑暗飞箭Peng"),transform).GetComponent<序列纯显示一次>();
                    黑暗飞箭Peng.gameObject.SetActive(false);
                    黑暗飞箭PengQueue.Enqueue(黑暗飞箭Peng);
                    break;
                case PengType.黑暗剑气Peng:
                    if (黑暗剑气PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗剑气Peng = Instantiate(Resources.Load("Prefabs/特效/黑暗剑气Peng"),transform).GetComponent<序列纯显示一次>();
                    黑暗剑气Peng.gameObject.SetActive(false);
                    黑暗剑气PengQueue.Enqueue(黑暗剑气Peng);
                    break;
                case PengType.物理箭Peng:
                    if (物理箭PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 物理箭Peng = Instantiate(Resources.Load("Prefabs/特效/物理箭Peng"),transform).GetComponent<序列纯显示一次>();
                    物理箭Peng.gameObject.SetActive(false);
                    物理箭PengQueue.Enqueue(物理箭Peng);
                    break;
                case PengType.紫鬼弹Peng:
                    if (紫鬼弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 紫鬼弹Peng = Instantiate(Resources.Load("Prefabs/特效/紫鬼弹Peng"),transform).GetComponent<序列纯显示一次>();
                    紫鬼弹Peng.gameObject.SetActive(false);
                    紫鬼弹PengQueue.Enqueue(紫鬼弹Peng);
                    break;
                case PengType.黑暗花魔法弹Peng:
                    if (黑暗花魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗花魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/黑暗花魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    黑暗花魔法弹Peng.gameObject.SetActive(false);
                    黑暗花魔法弹PengQueue.Enqueue(黑暗花魔法弹Peng);
                    break;
                case PengType.冰爆气魔法弹Peng:
                    if (冰爆气魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 冰爆气魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/冰爆气魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    冰爆气魔法弹Peng.gameObject.SetActive(false);
                    冰爆气魔法弹PengQueue.Enqueue(冰爆气魔法弹Peng);
                    break;
                case PengType.电龙魔法弹Peng:
                    if (电龙魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 电龙魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/电龙魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    电龙魔法弹Peng.gameObject.SetActive(false);
                    电龙魔法弹PengQueue.Enqueue(电龙魔法弹Peng);
                    break;
                case PengType.电爆气魔法弹Peng:
                    if (电爆气魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 电爆气魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/电爆气魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    电爆气魔法弹Peng.gameObject.SetActive(false);
                    电爆气魔法弹PengQueue.Enqueue(电爆气魔法弹Peng);
                    break;
                case PengType.冰大魔法弹Peng:
                    if (冰大魔法弹PengQueue.Count >= 200)
                    {
                        break;
                    }
                    var 冰大魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/冰大魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    冰大魔法弹Peng.gameObject.SetActive(false);
                    冰大魔法弹PengQueue.Enqueue(冰大魔法弹Peng);
                    break;
                case PengType.火虎魔法弹Peng:
                    if (火虎魔法弹PengQueue.Count >= 200)
                    {
                        break;
                    }
                    var 火虎魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/火虎魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    火虎魔法弹Peng.gameObject.SetActive(false);
                    火虎魔法弹PengQueue.Enqueue(火虎魔法弹Peng);
                    break;
                case PengType.黑暗魔法弹Peng:
                    if (黑暗魔法弹PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗魔法弹Peng = Instantiate(Resources.Load("Prefabs/特效/黑暗魔法弹Peng"),transform).GetComponent<序列纯显示一次>();
                    黑暗魔法弹Peng.gameObject.SetActive(false);
                    黑暗魔法弹PengQueue.Enqueue(黑暗魔法弹Peng);
                    break;
                
                case PengType.丹童神通Peng:
                    if (丹童神通PengQueue.Count >= 100)
                    {
                        break;
                    }
                    var 丹童神通Peng = Instantiate(Resources.Load("Prefabs/特效/神通/丹童神通peng"),transform).GetComponent<序列纯显示一次>();
                    丹童神通Peng.gameObject.SetActive(false);
                    丹童神通PengQueue.Enqueue(丹童神通Peng);
                    break;
                case PengType.None:
                default:
                    // None 或未知类型不处理，可根据需要添加日志或异常
                    break;
            }
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }
    }


    public IEnumerator Init主页秘境itemQueue(int fream=5)
    {
        int count = 0;
        for (int i = 0; i < 150; i++)
        {
            count++;
           var item = Instantiate(Resources.Load("Prefabs/Window/主页秘境item"),transform).GetComponent<主页秘境item>();
            item.gameObject.SetActive(false);
            if (count % fream == 0)
            {
                yield return null;
            }
        }
    }

    [NonSerialized] public Queue<藏品百科item> 藏品百科itemQueue = new Queue<藏品百科item>();

    /// <summary>
    /// 赌坊藏品百科 item 全局对象池预热：按藏品配置总数分帧实例化。
    /// 在开始游戏加载界面（StartLoadWindow）阶段调用，首次打开百科弹窗不再卡顿。
    /// </summary>
    public IEnumerator Init藏品百科itemQueue(int fream = 5)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Window/赌坊/藏品百科item");
        if (prefab == null) yield break;
        int count = 0;
        for (int i = 0; i < 赌坊Config.藏品配置.Count; i++)
        {
            count++;
            藏品百科item item = Instantiate(prefab, transform).GetComponent<藏品百科item>();
            if (item != null)
            {
                item.gameObject.SetActive(false);
                藏品百科itemQueue.Enqueue(item);
            }
            if (count % fream == 0)
            {
                yield return null;
            }
        }
    }

    
     public IEnumerator Init怪物Queue(int fream=10)
     {
         int 普通怪数量 = 0;
         int 精英怪数量 = 0;
         if (LevelConfig.当前关卡类型 == 关卡类型.主线关卡)
         {
             普通怪数量 = LevelConfig.LevelInfos[LevelConfig.当前主线关卡Type].NormalMonsterCount;
             精英怪数量 = LevelConfig.LevelInfos[LevelConfig.当前主线关卡Type].EliteMonsterCount;
         }
         else if (LevelConfig.当前关卡类型 == 关卡类型.洞天秘境)
         {
             普通怪数量 = LevelConfig.洞天LevelInfos[new 洞天关卡Item(){JingJieType = PlayerData.S.当前轮回境界,qualityType = LevelConfig.当前洞天QualityType}].NormalMonsterCount;
             精英怪数量 = LevelConfig.洞天LevelInfos[new 洞天关卡Item(){JingJieType = PlayerData.S.当前轮回境界,qualityType = LevelConfig.当前洞天QualityType}].EliteMonsterCount;
         }
         else if (LevelConfig.当前关卡类型 == 关卡类型.远古遗迹)
         {
             普通怪数量 = 神物Config.遗迹关卡信息Dic[LevelConfig.当前神物Type].NormalMonsterCount;
             精英怪数量 = 神物Config.遗迹关卡信息Dic[LevelConfig.当前神物Type].EliteMonsterCount;
         }else if (LevelConfig.当前关卡类型 == 关卡类型.符文之地)
         {
             普通怪数量 = 符文之地Config.符文之地信息Dic[LevelConfig.当前符文之地Type].NormalMonsterCount;
             精英怪数量 = 符文之地Config.符文之地信息Dic[LevelConfig.当前符文之地Type].EliteMonsterCount;
         }


        int count = 0;
        for (int i = 0; i < 普通怪数量; i++)
        {
            if (普通怪Queue.Count >= 普通怪数量)
            {
                break;
            }
             var 普通怪 = Instantiate(Resources.Load("Prefabs/Fight/普通怪物Item"),transform).GetComponent<普通怪>();
             普通怪.gameObject.SetActive(false);
             普通怪Queue.Enqueue(普通怪);
             MonsterColliderDic[普通怪.Collider2D] = 普通怪;
             count++;
             if (count % fream == 0)
             {
                 yield return null;
             }
        }

        for (int i = 0; i < 1500; i++)
        {
            if (伤害数字Queue.Count >= 1500)
            {
                break;
            }
            var 伤害数字 = Instantiate(Resources.Load("Prefabs/Fight/伤害数字"), 伤害数字CanvasRoot).GetComponent<伤害数字>();
            伤害数字.gameObject.SetActive(false);
            伤害数字Queue.Enqueue(伤害数字);
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }

        for (int i = 0; i < 150; i++)
        {
            if (普通怪死亡Queue.Count >= 50)
            {
                break;
            }
            var 普通怪死亡 = Instantiate(Resources.Load("Prefabs/特效/怪物死亡特效/普通怪死亡"), transform).GetComponent<Spine纯显示一次>();
            普通怪死亡.gameObject.SetActive(false);
            普通怪死亡Queue.Enqueue(普通怪死亡);
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }
        for (int i = 0; i < 精英怪数量; i++)
        {
            if (精英怪Queue.Count >= 精英怪数量)
            {
                break;
            }
            var 精英怪 = Instantiate(Resources.Load("Prefabs/Fight/精英怪物Item"),transform).GetComponent<精英怪>();
            精英怪.gameObject.SetActive(false);
            精英怪Queue.Enqueue(精英怪);
            MonsterColliderDic[精英怪.Collider2D] = 精英怪;
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }

        for (int i = 0; i < 5; i++)
        {
            if (精英怪死亡Queue.Count >= 5)
            {
                break;
            }
            var 精英怪死亡 = Instantiate(Resources.Load("Prefabs/特效/怪物死亡特效/精英怪死亡"), transform).GetComponent<Spine纯显示一次>();
            精英怪死亡.gameObject.SetActive(false);
            精英怪死亡Queue.Enqueue(精英怪死亡);
        }

        for (int i = 0; i < 5; i++)
        {
            if (首领怪Queue.Count >= 5)
            {
                break;
            }
        var 首领怪死亡 = Instantiate(Resources.Load("Prefabs/特效/怪物死亡特效/首领怪死亡"),transform).GetComponent<Spine纯显示一次>();
            首领怪死亡.gameObject.SetActive(false);
            首领怪死亡Queue.Enqueue(首领怪死亡);
            
            var 首领怪 = Instantiate(Resources.Load("Prefabs/Fight/首领怪物Item"),transform).GetComponent<首领怪>();
            首领怪.gameObject.SetActive(false);
            首领怪Queue.Enqueue(首领怪);
            MonsterColliderDic[首领怪.Collider2D] = 首领怪;
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }
    }
    
     public IEnumerator Init攻击特效(攻击特效Type type,int fream=10)
    {
        int count = 0;
        for (int i = 0; i < 100; i++)
        {
            if (黑暗印记爆炸Queue.Count < 100)
            {
                var 黑暗印记爆炸 = Instantiate(Resources.Load("Prefabs/特效/黑暗印记爆炸"), 伤害数字CanvasRoot).GetComponent<黑暗印记爆炸>();
                黑暗印记爆炸.gameObject.SetActive(false);
                黑暗印记爆炸Queue.Enqueue(黑暗印记爆炸);
                count++;
                if (count % fream == 0)
                {
                    yield return null;
                }
            }

            switch (type)
            {
                case 攻击特效Type.陨石:
                    if (陨石Queue.Count >= 50)
                    {
                        break;
                    }
                    var 陨石 = Instantiate(Resources.Load("Prefabs/特效/陨石"),transform).GetComponent<Spine一次伤害>();
                    陨石.gameObject.SetActive(false);
                    陨石Queue.Enqueue(陨石);
                    break;
                case 攻击特效Type.冰旋风:
                    if (冰旋风Queue.Count >= 50)
                    {
                        break;
                    }
                    var 冰旋风 = Instantiate(Resources.Load("Prefabs/特效/冰旋风"),transform).GetComponent<循环伤害技能>();
                    冰旋风.gameObject.SetActive(false);
                    冰旋风Queue.Enqueue(冰旋风);
                    break;
                case 攻击特效Type.冰剑气:
                    if (冰剑气Queue.Count >= 50)
                    {
                        break;
                    }
                    var 冰剑气 = Instantiate(Resources.Load("Prefabs/特效/冰剑气"),transform).GetComponent<普通魔法弹带peng>();
                    冰剑气.gameObject.SetActive(false);
                    冰剑气Queue.Enqueue(冰剑气);
                    break;
                case 攻击特效Type.盘古拳:
                    if (盘古拳Queue.Count >= 3)
                    {
                        break;
                    }
                    var 盘古拳 = Instantiate(Resources.Load("Prefabs/特效/盘古拳"),transform).GetComponent<冰符>();
                    盘古拳.gameObject.SetActive(false);
                    盘古拳Queue.Enqueue(盘古拳);
                    break;
                case 攻击特效Type.火符:
                    if (火符Queue.Count >= 2)
                    {
                        break;
                    }
                    var 火符 = Instantiate(Resources.Load("Prefabs/特效/火符"),transform).GetComponent<冰符>();
                    火符.gameObject.SetActive(false);
                    火符Queue.Enqueue(火符);
                    break;
                case 攻击特效Type.冰符:
                    if (冰符Queue.Count >= 2)
                    {
                        break;
                    }
                    var 冰符 = Instantiate(Resources.Load("Prefabs/特效/冰符"),transform).GetComponent<冰符>();
                    冰符.gameObject.SetActive(false);
                    冰符Queue.Enqueue(冰符);
                    break;
                case 攻击特效Type.黑暗符:
                    if (黑暗符Queue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗符 = Instantiate(Resources.Load("Prefabs/特效/黑暗符"),transform).GetComponent<序列一次伤害技能>();
                    黑暗符.gameObject.SetActive(false);
                    黑暗符Queue.Enqueue(黑暗符);
                    break;
                case 攻击特效Type.冰龙:
                    if (冰龙Queue.Count >= 100)
                    {
                        break;
                    }
                    var 冰龙 = Instantiate(Resources.Load("Prefabs/特效/冰龙"),transform).GetComponent<序列一次伤害技能>();
                    冰龙.gameObject.SetActive(false);
                    冰龙Queue.Enqueue(冰龙);
                    break;
                case 攻击特效Type.嫦娥技能:
                    if (嫦娥技能Queue.Count >= 100)
                    {
                        break;
                    }
                    var 嫦娥技能 = Instantiate(Resources.Load("Prefabs/特效/嫦娥技能"),transform).GetComponent<序列一次伤害技能>();
                    嫦娥技能.gameObject.SetActive(false);
                    嫦娥技能Queue.Enqueue(嫦娥技能);
                    break;
                case 攻击特效Type.落雷:
                    if (落雷Queue.Count >= 100)
                    {
                        break;
                    }
                    var 落雷 = Instantiate(Resources.Load("Prefabs/特效/落雷"),transform).GetComponent<序列一次伤害技能>();
                    落雷.gameObject.SetActive(false);
                    落雷Queue.Enqueue(落雷);
                    break;
                case 攻击特效Type.龟丞相技能:
                    if (龟丞相技能Queue.Count >= 100)
                    {
                        break;
                    }
                    var 龟丞相技能 = Instantiate(Resources.Load("Prefabs/特效/龟丞相技能"),transform).GetComponent<序列一次伤害技能>();
                    龟丞相技能.gameObject.SetActive(false);
                    龟丞相技能Queue.Enqueue(龟丞相技能);
                    break;
                case 攻击特效Type.玄女技能:
                    if (玄女技能Queue.Count >= 100)
                    {
                        break;
                    }
                    var 玄女技能 = Instantiate(Resources.Load("Prefabs/特效/玄女技能"),transform).GetComponent<序列一次伤害技能>();
                    玄女技能.gameObject.SetActive(false);
                    玄女技能Queue.Enqueue(玄女技能);
                    break;
                case 攻击特效Type.石敢当锤子:
                    if (石敢当锤子Queue.Count >= 100)
                    {
                        break;
                    }
                    var 石敢当锤子 = Instantiate(Resources.Load("Prefabs/特效/石敢当锤子"),transform).GetComponent<石敢当锤子>();
                    石敢当锤子.gameObject.SetActive(false);
                    石敢当锤子Queue.Enqueue(石敢当锤子);
                    break;
                case 攻击特效Type.电魔法弹:
                    if (电魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 电魔法弹 = Instantiate(Resources.Load("Prefabs/特效/电魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    电魔法弹.gameObject.SetActive(false);
                    电魔法弹Queue.Enqueue(电魔法弹);
                    break;
                case 攻击特效Type.黑暗飞箭:
                    if (黑暗飞箭Queue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗飞箭 = Instantiate(Resources.Load("Prefabs/特效/黑暗飞箭"),transform).GetComponent<普通魔法弹带peng>();
                    黑暗飞箭.gameObject.SetActive(false);
                    黑暗飞箭Queue.Enqueue(黑暗飞箭);
                    break;
                case 攻击特效Type.黑暗剑气:
                    if (黑暗剑气Queue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗剑气 = Instantiate(Resources.Load("Prefabs/特效/黑暗剑气"),transform).GetComponent<普通魔法弹带peng>();
                    黑暗剑气.gameObject.SetActive(false);
                    黑暗剑气Queue.Enqueue(黑暗剑气);
                    break;
                case 攻击特效Type.物理箭:
                    if (物理箭Queue.Count >= 250)
                    {
                        break;
                    }
                    var 物理箭 = Instantiate(Resources.Load("Prefabs/特效/物理箭"),transform).GetComponent<普通魔法弹带peng>();
                    物理箭.gameObject.SetActive(false);
                    物理箭Queue.Enqueue(物理箭);
                    break;
                case 攻击特效Type.紫鬼弹:
                    if (紫鬼弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 紫鬼弹 = Instantiate(Resources.Load("Prefabs/特效/紫鬼弹"),transform).GetComponent<普通魔法弹带peng>();
                    紫鬼弹.gameObject.SetActive(false);
                    紫鬼弹Queue.Enqueue(紫鬼弹);
                    break;
                case 攻击特效Type.黑暗花魔法弹:
                    if (黑暗花魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗花魔法弹 = Instantiate(Resources.Load("Prefabs/特效/黑暗花魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    黑暗花魔法弹.gameObject.SetActive(false);
                    黑暗花魔法弹Queue.Enqueue(黑暗花魔法弹);
                    break;
                case 攻击特效Type.冰爆气魔法弹:
                    if (冰爆气魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 冰爆气魔法弹 = Instantiate(Resources.Load("Prefabs/特效/冰爆气魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    冰爆气魔法弹.gameObject.SetActive(false);
                    冰爆气魔法弹Queue.Enqueue(冰爆气魔法弹);
                    break;
                case 攻击特效Type.电龙魔法弹:
                    if (电龙魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 电龙魔法弹 = Instantiate(Resources.Load("Prefabs/特效/电龙魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    电龙魔法弹.gameObject.SetActive(false);
                    电龙魔法弹Queue.Enqueue(电龙魔法弹);
                    break;
                case 攻击特效Type.电爆气魔法弹:
                    if (电爆气魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 电爆气魔法弹 = Instantiate(Resources.Load("Prefabs/特效/电爆气魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    电爆气魔法弹.gameObject.SetActive(false);
                    电爆气魔法弹Queue.Enqueue(电爆气魔法弹);
                    break;
                case 攻击特效Type.冰大魔法弹:
                    if (冰大魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 冰大魔法弹 = Instantiate(Resources.Load("Prefabs/特效/冰大魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    冰大魔法弹.gameObject.SetActive(false);
                    冰大魔法弹Queue.Enqueue(冰大魔法弹);
                    break;
                case 攻击特效Type.火虎魔法弹:
                    if (火虎魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 火虎魔法弹 = Instantiate(Resources.Load("Prefabs/特效/火虎魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    火虎魔法弹.gameObject.SetActive(false);
                    火虎魔法弹Queue.Enqueue(火虎魔法弹);
                    break;
                case 攻击特效Type.普通火魔法弹:
                    if (普通火魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 普通火魔法弹 = Instantiate(Resources.Load("Prefabs/特效/普通火魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    普通火魔法弹.gameObject.SetActive(false);
                    普通火魔法弹Queue.Enqueue(普通火魔法弹);
                    break;
                case 攻击特效Type.黑暗魔法弹:
                    if (黑暗魔法弹Queue.Count >= 100)
                    {
                        break;
                    }
                    var 黑暗魔法弹 = Instantiate(Resources.Load("Prefabs/特效/黑暗魔法弹"),transform).GetComponent<普通魔法弹带peng>();
                    黑暗魔法弹.gameObject.SetActive(false);
                    黑暗魔法弹Queue.Enqueue(黑暗魔法弹);
                    break;
                
                case 攻击特效Type.冰刺:
                    if (冰刺Queue.Count >= 100)
                    {
                        break;
                    }
                    var 冰刺 = Instantiate(Resources.Load("Prefabs/特效/冰刺"),transform).GetComponent<序列一次伤害技能>();
                    冰刺.gameObject.SetActive(false);
                    冰刺Queue.Enqueue(冰刺);
                    break;
                
                
                
                
                
                case 攻击特效Type.丹童神通:
                    if (丹童神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 丹童神通 = Instantiate(Resources.Load("Prefabs/特效/神通/丹童神通"),transform).GetComponent<普通魔法弹带peng>();
                    丹童神通.gameObject.SetActive(false);
                    丹童神通Queue.Enqueue(丹童神通);
                    break;
                
                case 攻击特效Type.太白金星神通:
                    if (太白金星神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 太白金星神通 = Instantiate(Resources.Load("Prefabs/特效/神通/太白金星神通"),transform).GetComponent<普通魔法弹带peng>();
                    太白金星神通.gameObject.SetActive(false);
                    太白金星神通Queue.Enqueue(太白金星神通);
                    break;
                
                case 攻击特效Type.云霄神通:
                    if (云霄神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 云霄神通 = Instantiate(Resources.Load("Prefabs/特效/神通/云霄神通"),transform).GetComponent<冰符>();
                    云霄神通.gameObject.SetActive(false);
                    云霄神通Queue.Enqueue(云霄神通);
                    break;
                
                case 攻击特效Type.土地神通:
                    if (土地神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 土地神通 = Instantiate(Resources.Load("Prefabs/特效/神通/土地神通"),transform).GetComponent<冰符>();
                    土地神通.gameObject.SetActive(false);
                    土地神通Queue.Enqueue(土地神通);
                    break;
                case 攻击特效Type.孙悟空神通:
                    if (孙悟空神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 孙悟空神通 = Instantiate(Resources.Load("Prefabs/特效/神通/孙悟空神通"),transform).GetComponent<冰符>();
                    孙悟空神通.gameObject.SetActive(false);
                    孙悟空神通Queue.Enqueue(孙悟空神通);
                    break;
                case 攻击特效Type.琼霄神通:
                    if (琼霄神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 琼霄神通 = Instantiate(Resources.Load("Prefabs/特效/神通/琼霄神通"),transform).GetComponent<冰符>();
                    琼霄神通.gameObject.SetActive(false);
                    琼霄神通Queue.Enqueue(琼霄神通);
                    break;
                case 攻击特效Type.嫦娥神通:
                    if (嫦娥神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 嫦娥神通 = Instantiate(Resources.Load("Prefabs/特效/神通/嫦娥神通"),transform).GetComponent<冰符>();
                    嫦娥神通.gameObject.SetActive(false);
                    嫦娥神通Queue.Enqueue(嫦娥神通);
                    break;
                case 攻击特效Type.羲和神通:
                    if (羲和神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 羲和神通 = Instantiate(Resources.Load("Prefabs/特效/神通/羲和神通"),transform).GetComponent<冰符>();
                    羲和神通.gameObject.SetActive(false);
                    羲和神通Queue.Enqueue(羲和神通);
                    break;
                case 攻击特效Type.通天神通:
                    if (通天神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 通天神通 = Instantiate(Resources.Load("Prefabs/特效/神通/通天神通"),transform).GetComponent<冰符>();
                    通天神通.gameObject.SetActive(false);
                    通天神通Queue.Enqueue(通天神通);
                    break;
                case 攻击特效Type.河伯神通:
                    if (河伯神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 河伯神通 = Instantiate(Resources.Load("Prefabs/特效/神通/河伯神通"),transform).GetComponent<冰符>();
                    河伯神通.gameObject.SetActive(false);
                    河伯神通Queue.Enqueue(河伯神通);
                    break;
                case 攻击特效Type.龟丞相神通:
                    if (龟丞相神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 龟丞相神通 = Instantiate(Resources.Load("Prefabs/特效/神通/龟丞相神通"),transform).GetComponent<冰符>();
                    龟丞相神通.gameObject.SetActive(false);
                    龟丞相神通Queue.Enqueue(龟丞相神通);
                    break;
                
                
                case 攻击特效Type.元始神通:
                    if (元始神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 元始神通 = Instantiate(Resources.Load("Prefabs/特效/神通/元始神通"),transform).GetComponent<序列一次伤害技能>();
                    元始神通.gameObject.SetActive(false);
                    元始神通Queue.Enqueue(元始神通);
                    break;
                
                case 攻击特效Type.鸿钧神通:
                    if (鸿钧神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 鸿钧神通 = Instantiate(Resources.Load("Prefabs/特效/神通/鸿钧神通"),transform).GetComponent<序列一次伤害技能>();
                    鸿钧神通.gameObject.SetActive(false);
                    鸿钧神通Queue.Enqueue(鸿钧神通);
                    break;
                
                case 攻击特效Type.老子神通:
                    if (老子神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 老子神通 = Instantiate(Resources.Load("Prefabs/特效/神通/老子神通"),transform).GetComponent<序列一次伤害技能>();
                    老子神通.gameObject.SetActive(false);
                    老子神通Queue.Enqueue(老子神通);
                    break;
                
                case 攻击特效Type.碧霄神通:
                    if (碧霄神通Queue.Count >= 30)
                    {
                        break;
                    }
                    var 碧霄神通 = Instantiate(Resources.Load("Prefabs/特效/神通/碧霄神通"),transform).GetComponent<序列一次伤害技能>();
                    碧霄神通.gameObject.SetActive(false);
                    碧霄神通Queue.Enqueue(碧霄神通);
                    break;
                
                case 攻击特效Type.石敢当神通:
                    if (石敢当神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 石敢当神通 = Instantiate(Resources.Load("Prefabs/特效/神通/石敢当神通"),transform).GetComponent<序列一次伤害技能>();
                    石敢当神通.gameObject.SetActive(false);
                    石敢当神通Queue.Enqueue(石敢当神通);
                    break;
                
                case 攻击特效Type.盘古神通:
                    if (盘古神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 盘古神通 = Instantiate(Resources.Load("Prefabs/特效/神通/盘古神通"),transform).GetComponent<序列一次伤害技能>();
                    盘古神通.gameObject.SetActive(false);
                    盘古神通Queue.Enqueue(盘古神通);
                    break;
                
                case 攻击特效Type.玄女神通:
                    if (玄女神通Queue.Count >= 30)
                    {
                        break;
                    }
                    var 玄女神通 = Instantiate(Resources.Load("Prefabs/特效/神通/玄女神通"),transform).GetComponent<序列一次伤害技能>();
                    玄女神通.gameObject.SetActive(false);
                    玄女神通Queue.Enqueue(玄女神通);
                    break;
                
                case 攻击特效Type.牛魔王神通:
                    if (牛魔王神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 牛魔王神通 = Instantiate(Resources.Load("Prefabs/特效/神通/牛魔王神通"),transform).GetComponent<序列一次伤害技能>();
                    牛魔王神通.gameObject.SetActive(false);
                    牛魔王神通Queue.Enqueue(牛魔王神通);
                    break;
                
                case 攻击特效Type.杨戬神通:
                    if (杨戬神通Queue.Count >= 6)
                    {
                        break;
                    }
                    var 杨戬神通 = Instantiate(Resources.Load("Prefabs/特效/神通/杨戬神通"),transform).GetComponent<序列一次伤害技能>();
                    杨戬神通.gameObject.SetActive(false);
                    杨戬神通Queue.Enqueue(杨戬神通);
                    break;
                case 攻击特效Type.月老神通:
                    if (月老神通Queue.Count >= 20)
                    {
                        break;
                    }
                    var 月老神通 = Instantiate(Resources.Load("Prefabs/特效/神通/月老神通"),transform).GetComponent<序列一次伤害技能>();
                    月老神通.gameObject.SetActive(false);
                    月老神通Queue.Enqueue(月老神通);
                    break;
                
                case 攻击特效Type.常曦神通:
                    if (常曦神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 常曦神通 = Instantiate(Resources.Load("Prefabs/特效/神通/常曦神通"),transform).GetComponent<序列一次伤害技能>();
                    常曦神通.gameObject.SetActive(false);
                    常曦神通Queue.Enqueue(常曦神通);
                    break;
                
                case 攻击特效Type.广木天王神通:
                    if (广木天王神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 广木天王神通 = Instantiate(Resources.Load("Prefabs/特效/神通/广木天王神通"),transform).GetComponent<序列一次伤害技能>();
                    广木天王神通.gameObject.SetActive(false);
                    广木天王神通Queue.Enqueue(广木天王神通);
                    break;
                
                case 攻击特效Type.多闻天王神通:
                    if (多闻天王神通Queue.Count >= 2)
                    {
                        break;
                    }
                    var 多闻天王神通 = Instantiate(Resources.Load("Prefabs/特效/神通/多闻天王神通"),transform).GetComponent<序列一次伤害技能>();
                    多闻天王神通.gameObject.SetActive(false);
                    多闻天王神通Queue.Enqueue(多闻天王神通);
                    break;
                
                case 攻击特效Type.哪吒神通:
                    if (哪吒神通Queue.Count >= 30)
                    {
                        break;
                    }
                    var 哪吒神通 = Instantiate(Resources.Load("Prefabs/特效/神通/哪吒神通"),transform).GetComponent<序列一次伤害技能>();
                    哪吒神通.gameObject.SetActive(false);
                    哪吒神通Queue.Enqueue(哪吒神通);
                    break;
                
                case 攻击特效Type.雷震子神通:
                    if (雷震子神通Queue.Count >= 30)
                    {
                        break;
                    }
                    var 雷震子神通 = Instantiate(Resources.Load("Prefabs/特效/神通/雷震子神通"),transform).GetComponent<序列一次伤害技能>();
                    雷震子神通.gameObject.SetActive(false);
                    雷震子神通Queue.Enqueue(雷震子神通);
                    break;
                
                
                case 攻击特效Type.None:
                default:
                    // None 或未知类型不处理，或可抛出异常
                    break;
            }
            count++;
            if (count % fream == 0)
            {
                yield return null;
            }
        }
    }
}
