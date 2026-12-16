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

    private bool _isPressed = false;
    private bool _isHovered = false;

    public bool IsPressed => _isPressed;

    private void Start()
    {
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

        if (_isPressed)
        {
            标签按下.gameObject.SetActive(true);
            标签预选.gameObject.SetActive(false);
            标签常态.gameObject.SetActive(false);
        }else if (_isHovered)
        {
            标签按下.gameObject.SetActive(false);
            标签预选.gameObject.SetActive(true);
            标签常态.gameObject.SetActive(false);
        }
        else
        {
            标签按下.gameObject.SetActive(false);
            标签预选.gameObject.SetActive(false);
            标签常态.gameObject.SetActive(true);
        }
    }
}