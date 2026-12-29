using Config;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 土地item 的叠层状态框，规则取自美术交互稿：
/// 无模式时悬停=悬停框；选了种子/肥料/铲除且地块有效=预选框，无效=不可操作框；
/// 库存不足=禁用框；刚操作过的地块=选中框；未解锁不加框（锁定底色 + 锁标）。
/// </summary>
public class 土地item交互 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public 土地item 土地;
    public Image 状态框;

    private bool 悬停;
    private bool 按下;

    private void OnEnable()
    {
        悬停 = false;
        按下 = false;
        刷新();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        悬停 = true;
        刷新();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        悬停 = false;
        按下 = false;
        刷新();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        按下 = true;
        刷新();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        按下 = false;
        刷新();
    }

    public void 刷新()
    {
        if (土地 == null || 状态框 == null) return;

        土地 数据 = PlayerData.S.灵植土地列表[土地.index];
        if (数据.土地Type == 土地Type.未解锁)
        {
            显示(null);
            return;
        }

        灵植Type 灵植 = HeroWindowController.S.当前选择灵植;
        肥料Type 肥料 = HeroWindowController.S.当前选择肥料;
        bool 铲除 = HeroWindowController.S.是否铲除;
        bool 有模式 = 灵植 != 灵植Type.None || 肥料 != 肥料Type.None || 铲除;

        // 选中的种子/肥料库存为 0 时，整块地都是禁用态
        bool 库存不足 = (灵植 != 灵植Type.None && PlayerData.S.种子Dic[灵植] <= 0)
                        || (肥料 != 肥料Type.None
                            && PlayerData.S.Get肥料数量(肥料, HeroWindowController.S.当前选择肥料品质) <= 0);
        if (库存不足)
        {
            显示(灵植园新图.土地禁用);
            return;
        }

        if (土地.已选中)
        {
            显示(灵植园新图.土地选中);
            return;
        }

        bool 有效;
        if (铲除) 有效 = 数据.灵植Type != 灵植Type.None;
        else if (灵植 != 灵植Type.None) 有效 = 数据.灵植Type == 灵植Type.None;
        else if (肥料 != 肥料Type.None)
            有效 = 数据.灵植Type != 灵植Type.None && 数据.植物成长阶段Type == 植物成长阶段Type.播种;
        else 有效 = true;

        if (!悬停)
        {
            显示(null);
            return;
        }
        if (按下 && 有效)
        {
            显示(灵植园新图.土地按下);
            return;
        }
        if (!有模式) 显示(灵植园新图.土地悬停);
        else 显示(有效 ? 灵植园新图.土地预选 : 灵植园新图.土地不可操作);
    }

    private void 显示(Sprite 图)
    {
        if (图 == null)
        {
            状态框.gameObject.SetActive(false);
            return;
        }
        状态框.sprite = 图;
        状态框.gameObject.SetActive(true);
    }
}
