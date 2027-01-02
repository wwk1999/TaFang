using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 关卡交互 : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler
{
    public GameObject 选中叠层;
    public GameObject 按下叠层;

    public GameObject 标签常态;
    public GameObject 标签预选;
    public GameObject 标签按下;
    public GameObject 标签选中;   // 当前所在关卡装饰态，没有该状态的节点留空

    private bool _isPressed = false;
    private bool _isHovered = false;
    private bool _选中;

    public bool IsPressed => _isPressed;

    private void Start()
    {
        // 选中态由场景初始激活状态决定，悬停/按下只是临时盖过它
        _选中 = 标签选中 != null && 标签选中.activeSelf;
        UpdateVisual();
    }

    public void 设选中(bool 选中)
    {
        _选中 = 选中;
        UpdateVisual();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        _isPressed = true;
        UpdateVisual();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPressed = false;
        UpdateVisual();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        UpdateVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        _isPressed = false; // 移出即视为松开
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (按下叠层) 按下叠层.SetActive(_isPressed);
        if (选中叠层) 选中叠层.SetActive(_isHovered && !_isPressed);

        Set(标签按下, _isPressed);
        Set(标签预选, _isHovered && !_isPressed);
        Set(标签选中, !_isPressed && !_isHovered && _选中);
        Set(标签常态, !_isPressed && !_isHovered && !_选中);
    }

    private static void Set(GameObject 节点, bool 激活)
    {
        if (节点) 节点.SetActive(激活);
    }
}
