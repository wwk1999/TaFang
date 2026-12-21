# 洪荒 · 储物袋主界面 V07

交接目标是 1920 × 1080 的全屏 UGUI 主界面。项目保留道具内容和游戏逻辑。图层、节点配置和导入器都在 Unity/Assets/HongHuangBagV07 内，可与旧版 HongHuangBag 并存。原始储物袋界面.prefab 由项目方保管。

## 先在 Unity 里看效果

1. 将 Unity/Assets/HongHuangBagV07 复制进项目的 Assets 下，保持目录名。使用带 UGUI 的工程。脚本按 Unity 2022.3.45f1c1 的程序集编译检查。
2. 打开 Tools → 洪荒 → 储物袋全屏 V07。布局框应为本目录 BagLayout.json。选“仅生成独立样稿”，生成的新 prefab 会在 Project 中选中。拖入空场景即可看稿，交互需要场景中有 EventSystem 和对应输入模块。
3. 原项目中，把 Project 里的储物袋界面.prefab 拖入“原预制体”，点“核对原预制体节点和外部依赖”。需要来稿引用的 17 种外部预制体及项目脚本。缺少依赖时先看独立样稿。
4. 点“基于原预制体生成视觉副本”可在副本中隐藏旧界面、停用根业务脚本并检查新界面。要联调业务则点“生成接入副本（保留业务脚本）”，在开发场景中单独测试该副本。每次生成均使用新文件名，导入器不保存到源 prefab。
5. 如果导入纹理尺寸异常，点“恢复本套图层的导入设置”后重新生成。贴图为直通 Alpha 的 RGBA PNG，按 sRGB、无压缩、无 mipmap、NPOT 不缩放、Clamp、Bilinear 处理。显示组件使用 RawImage。修改 JSON 或素材后重新生成副本。

## 与旧版本的关系

BagLayout.json 沿用 1.0 格式，revision 为 V07，使用配套的 V07 菜单。JsonUtility 读取 screens、parts、bindings 和 dependencies。主界面 ID 为 1，target 为 3。parts[].images 按从下到上的顺序排列，图片路径为 Layers/{tex}.png。x、y 相对所属组左上角，先加上 screens[0].layers 的组偏移。图片和热区锚点、轴心均在左上，UGUI 的 anchoredPosition 取 (x, -y)。controls、slots 和 dynamic 使用画布绝对像素。金边及角花在最顶层，装饰不拦截输入。

独立样稿用 CanvasScaler 的 Scale With Screen Size 与 Expand，画布基准为 1920 × 1080。原预制体副本沿用项目 Canvas。核对项目的基准分辨率、缩放模式及非 16 比 9 屏幕上的留边。一个场景只保留一个有效的背包实例，防止重复注册业务事件。

## 程序挂接

接入副本在 Canvas/主界面 下新增“储物袋视觉试装”。用 GetComponentInChildren<BagBindings>(true) 取得引用。旧人物、背包、标题和退出区只在副本中用 CanvasGroup 隐藏并关闭射线。其余弹窗沿用项目原节点。首轮接入请核对原脚本是否会重置这些 CanvasGroup 或依赖指针事件。

- 原装备容器有 6 个子项，原背包 Content 中有 35 个子项。新稿为 9 列 6 行共 54 格，按 slots 坐标放置，列间距存在 1 像素取整差异。请让项目分页和格子池支持 54 个，按数据刷新。原 35 个外部子项不会被复制、删除或自动改名。
- Cell(0) 到 Cell(53) 按从左到右、从上到下排列。content 下的 Icon、Name、Count 都是空 RectTransform。框为 94 × 94，Icon 为 82 × 82，Name 区为框下 110 × 23。把原项目的物品显示组件挂到对应位置。点击统一由 entry.hit 处理，展示内容的 raycastTarget 设为 false。没有物品时可隐藏 entry.strip 或交给项目空槽逻辑处理。
- Gear(0) 到 Gear(5) 顺序为头盔、衣服、鞋子、项链、护手、戒指。content 下为 Icon 和 Level。六个装备部位是独立 UI 字图。装备框为 89 × 89。程序按部位 ID 绑定，请勿根据旧预制体的兄弟序号推断装备类型。
- SetQuality(格位序号, 1 至 8) 切换黄、玄、地、天、宇、宙、洪、荒。Select(-1) 隐藏选中框。格子中预置的八色分布仅为验收样例。
- 切换标签用 SetTab(0 至 10)。接入副本默认 forwardClicks 为 true，已有按钮在激活且可用时转发 Unity Button.onClick。选择标签和格位会先更新视觉，再触发 Click(string)。菜单中的“秘宝”和“元神”分别为 tab10 和 tab11，原 prefab 没有对应按钮，需在 Click 回调内接业务。整理只在法器与仙石分类转发各自原按钮。其他分类的整理、格位内容、当前页和按钮显隐由程序驱动。原项目若已统一接管，设置 forwardClicks = false，避免二次触发。转发不模拟自定义指针事件。
- 用 UseField(id) 隐藏样例值并获得对应的空文字挂点。字段名见“动态文字位.csv”，包含用户名、境界、真灵、体质、跟脚、速度、修为、页码。用项目字体和现有 TMP 数据组件更新。SetProgress(0 到 1) 会改变填充宽度和菱形位置。portrait 可整体替换，原立绘和它后面的水墨山景来自同一张图。
- 业务回调示例可在面板初始化后使用。背包翻页、分类筛选、道具数量和数据源均由项目脚本负责。不得根据样例数据写回存档。

```csharp
using HongHuang.BagV07;

var ui = GetComponentInChildren<BagBindings>(true);
ui.SetTab(0);
ui.SetQuality(0, 7);
ui.Select(0);
var iconHost = ui.Cell(0).content.Find("Icon");
var nameHost = ui.Cell(0).content.Find("Name");
var pageHost = ui.UseField("pageCount");
ui.SetProgress(0.7265f);
```

## 本次范围

本包只更新主界面。未附物品或装备 Icon、道具名称、数量、强化数字、游戏字体、外部子预制体或二级弹窗美术。交接 CSV 提供热区、层级位置、原节点和依赖索引。复检记录区分离线检查和 Unity 实机验证。
