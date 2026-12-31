using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 美术四态按钮：常态不挂底图，选中换成对应页签图；
/// 悬停与按下不使用提亮/热区变色，而是叠加美术 08_通用交互 里的状态图，避免出现多余的黄色实心底。
/// </summary>
public class 按钮状态层 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Image 底图;
    public Image 悬停层;
    public Image 按下层;

    public Sprite 选中图;

    private bool 选中;

    /// <summary>给按钮挂上四态层：选中图由外部传入（null 表示选中态另有底板），悬停/按下用叠加层。</summary>
    public static 按钮状态层 初始化(Button 按钮, Sprite 选中图, Sprite 悬停图, Sprite 按下图)
    {
        if (按钮 == null) return null;

        按钮状态层 状态 = 按钮.GetComponent<按钮状态层>();
        if (状态 == null) 状态 = 按钮.gameObject.AddComponent<按钮状态层>();
        状态.底图 = 按钮.image;
        状态.选中图 = 选中图;
        状态.悬停层 = 创建叠加层(按钮.transform, 悬停图);
        状态.按下层 = 创建叠加层(按钮.transform, 按下图);
        return 状态;
    }

    private static Image 创建叠加层(Transform 父节点, Sprite 图)
    {
        if (图 == null) return null;

        var 层节点 = new GameObject("交互层", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var 层矩形 = (RectTransform)层节点.transform;
        层矩形.SetParent(父节点, false);
        层矩形.SetAsFirstSibling();
        层矩形.anchorMin = Vector2.zero;
        层矩形.anchorMax = Vector2.one;
        层矩形.offsetMin = Vector2.zero;
        层矩形.offsetMax = Vector2.zero;

        var 层 = 层节点.GetComponent<Image>();
        层.sprite = 图;
        层.type = Image.Type.Sliced;
        层.raycastTarget = false;
        层.enabled = false;
        return 层;
    }

    public bool 已选中
    {
        get => 选中;
        set
        {
            选中 = value;
            刷新底图();
        }
    }

    private void OnEnable()
    {
        刷新底图();
        隐藏(悬停层);
        隐藏(按下层);
    }

    private void OnDisable()
    {
        隐藏(悬停层);
        隐藏(按下层);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        显示(悬停层);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        隐藏(悬停层);
        隐藏(按下层);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        显示(按下层);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        隐藏(按下层);
    }

    private void 刷新底图()
    {
        if (底图 == null) return;
        // Image 在 sprite 为空时会画成纯白块，未选中只能靠透明度隐藏，同时保留点击热区
        底图.sprite = 选中 ? 选中图 : null;
        Color 色 = 底图.color;
        色.a = 选中 ? 1f : 0f;
        底图.color = 色;
    }

    private static void 显示(Image 层)
    {
        if (层 != null) 层.enabled = true;
    }

    private static void 隐藏(Image 层)
    {
        if (层 != null) 层.enabled = false;
    }
}
