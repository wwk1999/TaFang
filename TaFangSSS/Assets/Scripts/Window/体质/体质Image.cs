using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 体质Image : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
     [Header("弹窗设置")]
    [Tooltip("弹窗预制体路径（相对于Resources文件夹）")]
    [SerializeField] private string popupPrefabPath = "Prefabs/Window/体质/体质信息弹窗";
    
    [Tooltip("弹窗偏移量（相对于鼠标位置）")]
    [SerializeField] private Vector2 popupOffset = new Vector2(0, 0);
    
    [Tooltip("是否在鼠标移出时立即销毁")]
    [SerializeField] private bool destroyOnExit = true;

    [Tooltip("弹窗与画布边缘的最小间距")]
    [SerializeField] private float 边距 = 8f;
    // 当前显示的弹窗实例
    private GameObject currentPopup;
    // 弹窗所在的Canvas
    private Canvas targetCanvas;
    // 鼠标是否在当前Image内
    private bool isHovering = false;

    private void Start()
    {
        targetCanvas = GetComponentInParent<Canvas>();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        ShowPopup(eventData.position);
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        if (destroyOnExit)
        {
            DestroyPopup();
        }
    }
    
    public void OnPointerMove(PointerEventData eventData)
    {
        if (isHovering && currentPopup != null)
        {
            UpdatePopupPosition(eventData.position);
        }
    }
    
    private void DestroyPopup()
    {
        if (currentPopup != null)
        {
            Destroy(currentPopup);
            currentPopup = null;
        }
    }
    
    private void ShowPopup(Vector2 mousePosition)
    {
        // 如果已经有弹窗，先销毁
        if (currentPopup != null)
        {
            DestroyPopup();
        }
        
        // 加载弹窗预制体
        GameObject popupPrefab = Resources.Load<GameObject>(popupPrefabPath);
        // 在Canvas下创建弹窗
        currentPopup = Instantiate(popupPrefab, targetCanvas.transform);
        体质信息弹窗 弹窗 = currentPopup.GetComponent<体质信息弹窗>();
        弹窗.体质Type = PlayerData.S.当前体质;
        弹窗.SetItem();
        // 设置弹窗的位置
        UpdatePopupPosition(mousePosition);
        currentPopup.transform.SetAsLastSibling();
    }
    private void OnDisable()
    {
        DestroyPopup();
    }
    private void OnDestroy()
    {
        DestroyPopup();
    }
    
    /// <summary>弹窗以左上角为轴点跟随鼠标，需要夹在画布范围内，避免贴边时超出界面。</summary>
    private void UpdatePopupPosition(Vector2 mousePosition)
    {
        if (currentPopup == null) return;
        
        RectTransform rectTransform = currentPopup.GetComponent<RectTransform>();
        if (rectTransform == null) return;
        
        // 将鼠标位置转换为Canvas本地坐标
        Vector2 localPoint;
        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, 
                mousePosition + popupOffset, 
                targetCanvas.worldCamera, 
                out localPoint))
        {
            rectTransform.localPosition = 限制在画布内(localPoint, rectTransform, canvasRect);
        }
        else
        {
            // 如果转换失败，使用屏幕坐标直接设置
            rectTransform.position = mousePosition + popupOffset;
        }
    }

    private Vector2 限制在画布内(Vector2 目标位置, RectTransform 弹窗, RectTransform 画布)
    {
        // 弹窗高度由内容动态撑开，先重算布局再取尺寸
        LayoutRebuilder.ForceRebuildLayoutImmediate(弹窗);
        Vector2 尺寸 = 弹窗.rect.size;
        Rect 范围 = 画布.rect;

        float 左边 = 范围.xMin + 边距;
        float 右边 = 范围.xMax - 尺寸.x - 边距;
        float 上边 = 范围.yMax - 边距;
        float 下边 = 范围.yMin + 尺寸.y + 边距;

        目标位置.x = Mathf.Clamp(目标位置.x, 左边, Mathf.Max(左边, 右边));
        目标位置.y = Mathf.Clamp(目标位置.y, Mathf.Min(上边, 下边), 上边);
        return 目标位置;
    }
}
