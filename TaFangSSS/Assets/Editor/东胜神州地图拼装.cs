using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「选关地图_全六图_V07_程序包」的 layout.json 重拼 MainWindow 里 地图/东胜神州 这一页。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸统一乘 0.75。
/// 地形改为单张纯地景（自带地标与雾效），旧的地景衔接与地标底层一律删除，避免建筑重影。
/// 名签由 frame/分隔紋/序號/地名 四层切片按 layout 的 rect 与 tint 逐状态叠出。
/// 菜单：工具 / 拼装东胜神州地图
/// </summary>
public static class 东胜神州地图拼装
{
    const string 美术根 = "Assets/Art/美术终版/选关地图_全六图_V07_程序包/";
    const string 贴图目录 = "Assets/Resources/Sprite/东胜神州新/";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    class 切片 { public string 图; public float x, y, w, h; public string 色; }
    class 名签状态 { public string 名; public 切片 frame, 分隔, 序号, 地名; }
    class 关卡配置 { public string 节点, 遮罩, 预选, 按下; public float x, y, w, h; public 名签状态[] 状态; }

    static readonly 关卡配置[] 关卡 =
    {
        new 关卡配置 { 节点="花果山", x=1392f, y=548f, w=840f, h=720f,
            遮罩="地图组件/01_东胜神洲/交互/01_花果山/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/01_花果山/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/01_花果山/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_常态.png", x=1340f, y=630f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1355f, y=679f, w=42f, h=12f, 色="#755E3D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/一.png", x=1359f, y=655f, w=34f, h=14f, 色="#6C4827" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/花果山.png", x=1354f, y=694f, w=44f, h=136f, 色="#19322A" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_预选.png", x=1340f, y=630f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1355f, y=679f, w=42f, h=12f, 色="#AA542D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/一.png", x=1359f, y=655f, w=34f, h=14f, 色="#9B3A22" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/花果山.png", x=1354f, y=694f, w=44f, h=136f, 色="#982F1D" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_选中.png", x=1340f, y=630f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1355f, y=679f, w=42f, h=12f, 色="#F9D79B" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/一.png", x=1359f, y=655f, w=34f, h=14f, 色="#FFE6B1" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/花果山.png", x=1354f, y=694f, w=44f, h=136f, 色="#FFF6DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_按下.png", x=1340f, y=632f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1355f, y=681f, w=42f, h=12f, 色="#E6AE62" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/一.png", x=1359f, y=657f, w=34f, h=14f, 色="#F8D99B" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/花果山.png", x=1354f, y=696f, w=44f, h=136f, 色="#FFE5B7" } },
            } },
        new 关卡配置 { 节点="五行山", x=274f, y=442f, w=684f, h=556f,
            遮罩="地图组件/01_东胜神洲/交互/04_五行山/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/04_五行山/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/04_五行山/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_常态.png", x=300f, y=593f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=315f, y=642f, w=42f, h=12f, 色="#755E3D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/四.png", x=320f, y=612f, w=32f, h=26f, 色="#6C4827" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/五行山.png", x=315f, y=659f, w=42f, h=134f, 色="#19322A" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_预选.png", x=300f, y=593f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=315f, y=642f, w=42f, h=12f, 色="#AA542D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/四.png", x=320f, y=612f, w=32f, h=26f, 色="#9B3A22" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/五行山.png", x=315f, y=659f, w=42f, h=134f, 色="#982F1D" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_选中.png", x=300f, y=593f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=315f, y=642f, w=42f, h=12f, 色="#F9D79B" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/四.png", x=320f, y=612f, w=32f, h=26f, 色="#FFE6B1" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/五行山.png", x=315f, y=659f, w=42f, h=134f, 色="#FFF6DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_按下.png", x=300f, y=595f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=315f, y=644f, w=42f, h=12f, 色="#E6AE62" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/四.png", x=320f, y=614f, w=32f, h=26f, 色="#F8D99B" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/五行山.png", x=315f, y=661f, w=42f, h=134f, 色="#FFE5B7" } },
            } },
        new 关卡配置 { 节点="通天塔", x=1067f, y=200f, w=438f, h=474f,
            遮罩="地图组件/01_东胜神洲/交互/07_通天塔/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/07_通天塔/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/07_通天塔/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_常态.png", x=1462f, y=288f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=1477f, y=342f, w=62f, h=14f, 色="#D3B77F" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=1477f, y=315f, w=62f, h=31f, 色="#D3B77F" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/通天塔.png", x=1485f, y=362f, w=46f, h=147f, 色="#F7DEB0" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_预选.png", x=1460f, y=278f, w=97f, h=275f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=1476f, y=335f, w=65f, h=14f, 色="#FFE3A3" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=1476f, y=306f, w=65f, h=33f, 色="#FFE3A3" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/通天塔.png", x=1484f, y=356f, w=48f, h=153f, 色="#FFF3CA" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_选中.png", x=1462f, y=288f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=1477f, y=342f, w=62f, h=14f, 色="#FCE2AC" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=1477f, y=315f, w=62f, h=31f, 色="#FCE2AC" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/通天塔.png", x=1485f, y=362f, w=46f, h=147f, 色="#FFF9DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_按下.png", x=1462f, y=290f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=1477f, y=344f, w=62f, h=14f, 色="#EAB776" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=1477f, y=317f, w=62f, h=31f, 色="#EAB776" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/通天塔.png", x=1485f, y=364f, w=46f, h=147f, 色="#FFE7BC" } },
            } },
        new 关卡配置 { 节点="紫霄宫", x=438f, y=210f, w=566f, h=419f,
            遮罩="地图组件/01_东胜神洲/交互/05_紫霄宫/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/05_紫霄宫/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/05_紫霄宫/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_常态.png", x=376f, y=214f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=391f, y=268f, w=62f, h=14f, 色="#D3B77F" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=391f, y=241f, w=62f, h=31f, 色="#D3B77F" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/紫霄宮.png", x=402f, y=286f, w=40f, h=149f, 色="#F7DEB0" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_预选.png", x=374f, y=204f, w=97f, h=275f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=390f, y=261f, w=65f, h=14f, 色="#FFE3A3" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=390f, y=232f, w=65f, h=33f, 色="#FFE3A3" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/紫霄宮.png", x=401f, y=280f, w=42f, h=155f, 色="#FFF3CA" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_选中.png", x=376f, y=214f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=391f, y=268f, w=62f, h=14f, 色="#FCE2AC" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=391f, y=241f, w=62f, h=31f, 色="#FCE2AC" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/紫霄宮.png", x=402f, y=286f, w=40f, h=149f, 色="#FFF9DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/祕境/三字_按下.png", x=376f, y=216f, w=93f, h=263f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=391f, y=270f, w=62f, h=14f, 色="#EAB776" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=391f, y=243f, w=62f, h=31f, 色="#EAB776" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/紫霄宮.png", x=402f, y=288f, w=40f, h=149f, 色="#FFE7BC" } },
            } },
        new 关卡配置 { 节点="洞天福地", x=160f, y=898f, w=548f, h=442f,
            遮罩="地图组件/01_东胜神洲/交互/06_洞天福地/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/06_洞天福地/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/06_洞天福地/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/祕境/四字_常态.png", x=640f, y=940f, w=93f, h=315f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=655f, y=994f, w=62f, h=14f, 色="#D3B77F" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=655f, y=967f, w=62f, h=31f, 色="#D3B77F" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/洞天福地.png", x=663f, y=1017f, w=46f, h=193f, 色="#F7DEB0" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/祕境/四字_预选.png", x=638f, y=929f, w=97f, h=329f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=654f, y=986f, w=65f, h=14f, 色="#FFE3A3" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=654f, y=957f, w=65f, h=33f, 色="#FFE3A3" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/洞天福地.png", x=662f, y=1010f, w=48f, h=201f, 色="#FFF3CA" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/祕境/四字_选中.png", x=640f, y=940f, w=93f, h=315f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=655f, y=994f, w=62f, h=14f, 色="#FCE2AC" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=655f, y=967f, w=62f, h=31f, 色="#FCE2AC" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/洞天福地.png", x=663f, y=1017f, w=46f, h=193f, 色="#FFF9DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/祕境/四字_按下.png", x=640f, y=942f, w=93f, h=315f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/祕境/分隔紋.png", x=655f, y=996f, w=62f, h=14f, 色="#EAB776" },
                    序号=new 切片{ 图="地图组件/共用/名签/祕境/祕境.png", x=655f, y=969f, w=62f, h=31f, 色="#EAB776" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/洞天福地.png", x=663f, y=1019f, w=46f, h=193f, 色="#FFE7BC" } },
            } },
        new 关卡配置 { 节点="蓬莱仙岛", x=1890f, y=145f, w=604f, h=453f,
            遮罩="地图组件/01_东胜神洲/交互/03_蓬莱仙岛/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/03_蓬莱仙岛/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/03_蓬莱仙岛/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/關卡/四字_常态.png", x=1822f, y=259f, w=74f, h=281f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1837f, y=308f, w=42f, h=12f, 色="#755E3D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/三.png", x=1841f, y=276f, w=34f, h=30f, 色="#6C4827" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/蓬萊仙島.png", x=1836f, y=321f, w=44f, h=191f, 色="#19322A" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/關卡/四字_预选.png", x=1822f, y=259f, w=74f, h=281f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1837f, y=308f, w=42f, h=12f, 色="#AA542D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/三.png", x=1841f, y=276f, w=34f, h=30f, 色="#9B3A22" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/蓬萊仙島.png", x=1836f, y=321f, w=44f, h=191f, 色="#982F1D" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/關卡/四字_选中.png", x=1822f, y=259f, w=74f, h=281f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1837f, y=308f, w=42f, h=12f, 色="#F9D79B" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/三.png", x=1841f, y=276f, w=34f, h=30f, 色="#FFE6B1" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/蓬萊仙島.png", x=1836f, y=321f, w=44f, h=191f, 色="#FFF6DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/關卡/四字_按下.png", x=1822f, y=261f, w=74f, h=281f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=1837f, y=310f, w=42f, h=12f, 色="#E6AE62" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/三.png", x=1841f, y=278f, w=34f, h=30f, 色="#F8D99B" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/蓬萊仙島.png", x=1836f, y=323f, w=44f, h=191f, 色="#FFE5B7" } },
            } },
        new 关卡配置 { 节点="水帘洞", x=1580f, y=788f, w=550f, h=530f,
            遮罩="地图组件/01_东胜神洲/交互/02_水帘洞/点击遮罩.png", 预选="地图组件/01_东胜神洲/交互/02_水帘洞/预选浅金.png", 按下="地图组件/01_东胜神洲/交互/02_水帘洞/按下.png",
            状态 = new[]
            {
                new 名签状态 { 名="常态", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_常态.png", x=2107f, y=913f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=2122f, y=962f, w=42f, h=12f, 色="#755E3D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/二.png", x=2127f, y=933f, w=32f, h=24f, 色="#6C4827" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/水簾洞.png", x=2120f, y=979f, w=46f, h=134f, 色="#19322A" } },
                new 名签状态 { 名="预选", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_预选.png", x=2107f, y=913f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=2122f, y=962f, w=42f, h=12f, 色="#AA542D" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/二.png", x=2127f, y=933f, w=32f, h=24f, 色="#9B3A22" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/水簾洞.png", x=2120f, y=979f, w=46f, h=134f, 色="#982F1D" } },
                new 名签状态 { 名="选中", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_选中.png", x=2107f, y=913f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=2122f, y=962f, w=42f, h=12f, 色="#F9D79B" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/二.png", x=2127f, y=933f, w=32f, h=24f, 色="#FFE6B1" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/水簾洞.png", x=2120f, y=979f, w=46f, h=134f, 色="#FFF6DF" } },
                new 名签状态 { 名="按下", frame=new 切片{ 图="地图组件/共用/名签/關卡/三字_按下.png", x=2107f, y=915f, w=74f, h=233f, 色="#ffffff" }, 分隔=new 切片{ 图="地图组件/共用/名签/關卡/分隔紋.png", x=2122f, y=964f, w=42f, h=12f, 色="#E6AE62" },
                    序号=new 切片{ 图="地图组件/共用/名签/關卡/序號/二.png", x=2127f, y=935f, w=32f, h=24f, 色="#F8D99B" }, 地名=new 切片{ 图="地图组件/01_东胜神洲/地名/水簾洞.png", x=2120f, y=981f, w=46f, h=134f, 色="#FFE5B7" } },
            } },
    };

    // 洲名题字沿用旧版（旧版在 道场 素材里，不在本次选关地图包内），位置与装饰都保持原样
    const string 洲名贴图 = "Assets/Art/美术终版/地图/兩洲_青綠地圖與新增UI/新增UI/東勝神洲/洲名/東勝神洲.png";
    const string 左饰线贴图 = "Assets/Art/美术终版/道场_青绿水墨_石阶版/游戏素材/13_补充/01_玩家/ruleA.png";
    const string 右饰线贴图 = "Assets/Art/美术终版/道场_青绿水墨_石阶版/游戏素材/13_补充/01_玩家/ruleB.png";
    const string 印底贴图 = "Assets/Art/美术终版/道场_青绿水墨_石阶版/游戏素材/10_顶栏/07_洪荒印底.png";
    const string 印文贴图 = "Assets/Art/美术终版/道场_青绿水墨_石阶版/游戏素材/10_顶栏/20_印文.png";

    static readonly (切片 片, string 显示)[] 点景 =
    {
        (new 切片{ 图="地图组件/01_东胜神洲/点景/飞鹤.png", x=1512f, y=176f, w=185f, h=96f, 色="#ffffff" }, ""),
        (new 切片{ 图="地图组件/01_东胜神洲/点景/洞天左云.png", x=314f, y=1124f, w=106f, h=24f, 色="#ffffff" }, ""),
        (new 切片{ 图="地图组件/01_东胜神洲/点景/洞天右云.png", x=490f, y=1168f, w=138f, h=29f, 色="#ffffff" }, ""),
        (new 切片{ 图="地图组件/01_东胜神洲/点景/东海_收起.png", x=2300f, y=742f, w=48f, h=119f, 色="#ffffff" }, "closed"),
        (new 切片{ 图="地图组件/01_东胜神洲/点景/东海_展开.png", x=2471f, y=328f, w=48f, h=119f, 色="#ffffff" }, "open"),
    };

    const string 地景 = "纯地景/01_东胜神洲.png";

    [MenuItem("工具/拼装东胜神州地图")]
    public static void 生成()
    {
        导入切图();

        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            重拼(root);
            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("东胜神州地图拼装完成");
    }

    #region 素材

    /// <summary>layout 里的资源路径 → Resources 下的相对路径。</summary>
    static string 目标相对(string 源相对)
    {
        const string 共用 = "地图组件/共用/";
        const string 洲 = "地图组件/01_东胜神洲/";
        const string 地景 = "纯地景/";
        if (源相对.StartsWith(共用)) return 源相对.Substring(共用.Length);
        if (源相对.StartsWith(洲)) return 源相对.Substring(洲.Length);
        if (源相对.StartsWith(地景)) return "地景/" + 源相对.Substring(地景.Length);
        return 源相对;
    }

    static void 确保目录(string 目录)
    {
        if (AssetDatabase.IsValidFolder(目录)) return;
        string 父 = 目录.Substring(0, 目录.LastIndexOf('/'));
        string 名 = 目录.Substring(目录.LastIndexOf('/') + 1);
        确保目录(父);
        AssetDatabase.CreateFolder(父, 名);
    }

    static void 收图(System.Collections.Generic.List<string> 表, string 源相对)
    {
        if (string.IsNullOrEmpty(源相对)) return;
        if (!表.Contains(源相对)) 表.Add(源相对);
    }

    static void 导入切图()
    {
        确保目录(贴图目录.TrimEnd('/'));

        var 表 = new System.Collections.Generic.List<string>();
        收图(表, 地景);
        foreach (var 关卡 in 关卡)
        {
            收图(表, 关卡.遮罩);
            收图(表, 关卡.预选);
            收图(表, 关卡.按下);
            foreach (var 状态 in 关卡.状态)
            {
                收图(表, 状态.frame.图);
                收图(表, 状态.分隔.图);
                收图(表, 状态.序号.图);
                收图(表, 状态.地名.图);
            }
        }
        foreach (var 项 in 点景) 收图(表, 项.片.图);

        foreach (var 源相对 in 表)
        {
            string 源 = 美术根 + 源相对;
            string 目标 = 贴图目录 + 目标相对(源相对);
            确保目录(目标.Substring(0, 目标.LastIndexOf('/')));
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null)
            {
                Debug.LogError("缺少美术切图：" + 源);
                continue;
            }
            AssetDatabase.CopyAsset(源, 目标);
        }

        AssetDatabase.Refresh();
        设置导入();
    }

    static void 设置导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图目录.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
            bool 脏 = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏 = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; 脏 = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; 脏 = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏 = true; }
            if (ti.maxTextureSize < 4096) { ti.maxTextureSize = 4096; 脏 = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏 = true; }
            // 点击遮罩要参与 alphaHitTest，必须可读
            if (!ti.isReadable) { ti.isReadable = true; 脏 = true; }
            if (脏) ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    static Sprite 取图(string 源相对)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 目标相对(源相对));
        if (s == null) Debug.LogError("缺少切图：" + 源相对);
        return s;
    }

    static Color 取色(string 十六进制)
    {
        return ColorUtility.TryParseHtmlString(十六进制, out var c) ? c : Color.white;
    }

    #endregion

    #region 基础节点

    /// <summary>左上锚点节点；x/y/w/h 传美术 2560 稿坐标，内部统一乘 0.75。</summary>
    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x * 比例, -y * 比例);
        rt.sizeDelta = new Vector2(w * 比例, h * 比例);
        rt.localScale = Vector3.one;
        return rt;
    }

    /// <summary>铺满父节点。</summary>
    static RectTransform 铺满(string 名, Transform 父)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        return rt;
    }

    static Image 叠图(string 名, Transform 父, 切片 片)
    {
        var rt = 节点(名, 父, 片.x, 片.y, 片.w, 片.h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(片.图);
        img.color = 取色(片.色);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.raycastTarget = false;
        return img;
    }

    static Image 铺图(string 名, Transform 父, string 源相对)
    {
        var rt = 铺满(名, 父);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(源相对);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.raycastTarget = false;
        return img;
    }

    #endregion

    #region 拼装

    static void 重拼(GameObject root)
    {
        var 页面 = root.transform.Find("地图/东胜神州") as RectTransform;
        if (页面 == null) { Debug.LogError("找不到节点：地图/东胜神州"); return; }

        重做地形(页面);
        重做点景(页面);
        重做标题(页面);

        foreach (var 关卡 in 关卡) 重做关卡(页面, 关卡);
    }

    static void 重做地形(RectTransform 页面)
    {
        // 旧的地标叠层与旧标题整块删除（地形已含地标，避免重影）
        var 旧地标 = 页面.Find("Image");
        if (旧地标 != null) Object.DestroyImmediate(旧地标.gameObject);
        var 旧标题 = 页面.Find("Title");
        if (旧标题 != null) Object.DestroyImmediate(旧标题.gameObject);

        var img = 页面.GetComponent<Image>();
        if (img == null) img = 页面.gameObject.AddComponent<Image>();
        img.sprite = 取图(地景);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.color = Color.white;
        img.raycastTarget = true;
    }

    static void 重做点景(RectTransform 页面)
    {
        var 旧 = 页面.Find("点景");
        if (旧 != null) Object.DestroyImmediate(旧.gameObject);

        var 根 = 铺满("点景", 页面);
        foreach (var 项 in 点景)
        {
            var img = 叠图(项.片.图.Substring(项.片.图.LastIndexOf('/') + 1).Replace(".png", ""), 根, 项.片);
            // closed：任务栏收起时显示；open：任务栏展开时显示
            img.gameObject.SetActive(项.显示 != "open");
        }
        // 点景压在关卡上面、题字下面
        var 标题 = 页面.Find("标题");
        if (标题 != null) 根.SetSiblingIndex(标题.GetSiblingIndex());
    }

    static void 重做标题(RectTransform 页面)
    {
        var 旧 = 页面.Find("标题");
        if (旧 != null) Object.DestroyImmediate(旧.gameObject);

        // 旧版题字：洲名切图 + 左右饰线 + 洪荒印，尺寸与坐标保持原样
        var 根 = new GameObject("标题", typeof(RectTransform), typeof(Canvas), typeof(CanvasRenderer)).GetComponent<RectTransform>();
        根.SetParent(页面, false);
        根.anchorMin = new Vector2(0.5f, 0.5f);
        根.anchorMax = new Vector2(0.5f, 0.5f);
        根.pivot = new Vector2(0.5f, 0.5f);
        根.anchoredPosition = new Vector2(-24f, 492f);
        根.sizeDelta = new Vector2(216.28f, 54.58f);
        根.localScale = Vector3.one;

        var 画布 = 根.GetComponent<Canvas>();
        画布.overrideSorting = true;
        画布.sortingOrder = 3;

        旧图("Image", 根, 洲名贴图, true);

        var 左 = 旧图("左装饰", 根, 左饰线贴图, false).rectTransform;
        左.anchoredPosition = new Vector2(-190.95f, -0.3f);
        左.sizeDelta = new Vector2(-106.11f, -40.24f);

        var 右 = 旧图("右装饰", 根, 右饰线贴图, false).rectTransform;
        右.anchoredPosition = new Vector2(232.3f, -0.3f);
        右.sizeDelta = new Vector2(-106.11f, -40.24f);

        var 标签Rt = new GameObject("标签", typeof(RectTransform)).GetComponent<RectTransform>();
        标签Rt.SetParent(根, false);
        标签Rt.anchorMin = new Vector2(0.5f, 0.5f);
        标签Rt.anchorMax = new Vector2(0.5f, 0.5f);
        标签Rt.pivot = new Vector2(0.5f, 0.5f);
        标签Rt.anchoredPosition = new Vector2(140.61f, 0f);
        标签Rt.sizeDelta = new Vector2(32.61f, 54.58f);
        标签Rt.localScale = Vector3.one;

        var 印底 = 旧图("bg", 标签Rt, 印底贴图, false);
        var 印文 = 旧图("Image", 印底.rectTransform, 印文贴图, false).rectTransform;
        印文.anchoredPosition = Vector2.zero;
        印文.sizeDelta = new Vector2(-16f, -16f);

        // 题字压在点景之上、通天塔收获弹窗之下
        var 弹窗 = 页面.Find("通天塔收获弹窗");
        if (弹窗 != null) 根.SetSiblingIndex(弹窗.GetSiblingIndex());
    }

    /// <summary>旧版美术贴图节点（直接引用 Assets/Art 下的切图，不走 Resources 拷贝）。铺满父节点。</summary>
    static Image 旧图(string 名, Transform 父, string 路径, bool 射线)
    {
        var rt = 铺满(名, 父);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(路径);
        if (img.sprite == null) Debug.LogError("缺少旧版切图：" + 路径);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.color = Color.white;
        img.raycastTarget = 射线;
        return img;
    }

    static void 重做关卡(RectTransform 页面, 关卡配置 配置)
    {
        var 节点Transform = 页面.Find(配置.节点) as RectTransform;
        if (节点Transform == null) { Debug.LogError("找不到关卡节点：" + 配置.节点); return; }

        // 节点矩形按 layout 重排（左上锚点，pivot 归到左上便于计算名签偏移）
        节点Transform.anchorMin = new Vector2(0, 1);
        节点Transform.anchorMax = new Vector2(0, 1);
        节点Transform.pivot = new Vector2(0, 1);
        节点Transform.anchoredPosition = new Vector2(配置.x * 比例, -配置.y * 比例);
        节点Transform.sizeDelta = new Vector2(配置.w * 比例, 配置.h * 比例);
        节点Transform.localScale = Vector3.one;

        // 旧的 地图衔接 / 地标常态 / 旧叠层 / 旧名签 全部清掉，只保留 Button（MainWindow 直接引用它）
        for (int i = 节点Transform.childCount - 1; i >= 0; i--)
        {
            var 子 = 节点Transform.GetChild(i);
            if (子.name == "Button") continue;
            Object.DestroyImmediate(子.gameObject);
        }

        var 点击 = 节点Transform.Find("Button") as RectTransform;
        if (点击 == null)
        {
            var go = new GameObject("Button", typeof(RectTransform));
            点击 = (RectTransform)go.transform;
            点击.SetParent(节点Transform, false);
        }
        点击.anchorMin = Vector2.zero;
        点击.anchorMax = Vector2.one;
        点击.pivot = new Vector2(0.5f, 0.5f);
        点击.offsetMin = Vector2.zero;
        点击.offsetMax = Vector2.zero;
        点击.localScale = Vector3.one;
        点击.SetSiblingIndex(0);

        var 遮罩图 = 点击.GetComponent<Image>();
        if (遮罩图 == null) 遮罩图 = 点击.gameObject.AddComponent<Image>();
        遮罩图.sprite = 取图(配置.遮罩);
        遮罩图.type = Image.Type.Simple;
        遮罩图.preserveAspect = false;
        // 点击遮罩只当射线用，颜色全透明；命中与否交给 alphaHitTest 采样贴图 alpha
        遮罩图.color = new Color(1f, 1f, 1f, 0f);
        遮罩图.raycastTarget = true;

        var 按钮 = 点击.GetComponent<Button>();
        if (按钮 == null) 按钮 = 点击.gameObject.AddComponent<Button>();
        按钮.targetGraphic = 遮罩图;
        按钮.transition = Selectable.Transition.None;

        // 悬停/按下整层（美术的预选浅金与按下图）
        var 预选 = 铺图("预选叠层", 节点Transform, 配置.预选);
        var 按下 = 铺图("按下叠层", 节点Transform, 配置.按下);
        预选.gameObject.SetActive(false);
        按下.gameObject.SetActive(false);

        // 名签：四状态 × 四层切片
        var 标签 = 铺满("标签", 节点Transform);
        Image 常态图 = null;
        var 状态节点 = new System.Collections.Generic.Dictionary<string, GameObject>();
        foreach (var 状态 in 配置.状态)
        {
            var 组 = 铺满(状态.名, 标签);
            名签片("frame", 组, 状态.frame, 配置);
            名签片("分隔紋", 组, 状态.分隔, 配置);
            名签片("序號", 组, 状态.序号, 配置);
            var 地名 = 名签片("地名", 组, 状态.地名, 配置);
            if (状态.名 == "常态") 常态图 = 地名;
            组.gameObject.SetActive(状态.名 == "常态");
            状态节点[状态.名] = 组.gameObject;
        }

        状态节点.TryGetValue("常态", out var 标签常态);
        状态节点.TryGetValue("预选", out var 标签预选);
        状态节点.TryGetValue("按下", out var 标签按下);
        状态节点.TryGetValue("选中", out var 标签选中);

        var 交互 = 点击.GetComponent<关卡交互>();
        if (交互 == null) 交互 = 点击.gameObject.AddComponent<关卡交互>();
        交互.选中叠层 = 预选.gameObject;
        交互.按下叠层 = 按下.gameObject;
        交互.标签常态 = 标签常态;
        交互.标签预选 = 标签预选;
        交互.标签按下 = 标签按下;
        交互.标签选中 = 标签选中;

        // 主线关卡节点：把 主线关卡地图item 的引用接回新建的 Button / 标签
        var 地图item = 节点Transform.GetComponent<主线关卡地图item>();
        if (地图item != null)
        {
            地图item.image = 按钮;
            地图item.标签 = 标签.gameObject;
        }

        // 点击遮罩的透明像素不响应
        遮罩图.alphaHitTestMinimumThreshold = 0.1f;
    }

    static Image 名签片(string 名, Transform 父, 切片 片, 关卡配置 配置)
    {
        // 名签切片是整页绝对坐标，减掉关卡左上角换算成节点内坐标
        var rt = 节点(名, 父, 0, 0, 片.w, 片.h);
        rt.anchoredPosition = new Vector2((片.x - 配置.x) * 比例, -(片.y - 配置.y) * 比例);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(片.图);
        img.color = 取色(片.色);
        img.type = Image.Type.Simple;
        img.preserveAspect = false;
        img.raycastTarget = false;
        return img;
    }

    #endregion
}
