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
