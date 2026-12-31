using UnityEngine;
using UnityEngine.EventSystems;

// 背包格子上悬浮显示信息弹窗的通用逻辑，子类只需提供弹窗路径和数据
public abstract class GridImageBase : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] private string popupPrefabPath;
    [SerializeField] private Vector2 popupOffset = Vector2.zero;

    private GameObject currentPopup;
    private Canvas targetCanvas;
    private bool isHovering;

    protected abstract string 默认弹窗路径 { get; }
    protected virtual bool 可显示 { get { return true; } }
    protected abstract void 设置弹窗(GameObject 弹窗对象);
    protected virtual void 右键点击() { }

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
        DestroyPopup();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (isHovering && currentPopup != null)
        {
            UpdatePopupPosition(eventData.position);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            右键点击();
        }
    }

    private void ShowPopup(Vector2 mousePosition)
    {
        DestroyPopup();
        if (!可显示) return;

        string path = string.IsNullOrEmpty(popupPrefabPath) ? 默认弹窗路径 : popupPrefabPath;
        GameObject popupPrefab = Resources.Load<GameObject>(path);
        if (popupPrefab == null) return;

        currentPopup = Instantiate(popupPrefab, targetCanvas.transform);
        设置弹窗(currentPopup);
        UpdatePopupPosition(mousePosition);
        currentPopup.transform.SetAsLastSibling();
    }

    private void DestroyPopup()
    {
        if (currentPopup != null)
        {
            Destroy(currentPopup);
            currentPopup = null;
        }
    }

    private void UpdatePopupPosition(Vector2 mousePosition)
    {
        if (currentPopup == null) return;

        RectTransform rectTransform = currentPopup.GetComponent<RectTransform>();
        if (rectTransform == null) return;

        Vector2 localPoint;
        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                mousePosition + popupOffset,
                targetCanvas.worldCamera,
                out localPoint))
        {
            rectTransform.localPosition = 限制在画布内(canvasRect, rectTransform, localPoint);
        }
        else
        {
            rectTransform.position = mousePosition + popupOffset;
        }
    }

    // 弹窗不允许超出界面边界：按轴心把弹窗矩形夹进画布内（留 10px 边距）
    private static Vector2 限制在画布内(RectTransform 画布, RectTransform 弹窗, Vector2 位置)
    {
        const float 边距 = 10f;
        Rect 区域 = 画布.rect;
        Vector2 尺寸 = 弹窗.rect.size;
        Vector2 轴心 = 弹窗.pivot;
        Vector2 锚点 = new Vector2(
            区域.xMin + 区域.width * 弹窗.anchorMin.x,
            区域.yMin + 区域.height * 弹窗.anchorMin.y);
        float 最小X = 区域.xMin + 边距 + 尺寸.x * 轴心.x - 锚点.x;
        float 最大X = 区域.xMax - 边距 - 尺寸.x * (1f - 轴心.x) - 锚点.x;
        float 最小Y = 区域.yMin + 边距 + 尺寸.y * 轴心.y - 锚点.y;
        float 最大Y = 区域.yMax - 边距 - 尺寸.y * (1f - 轴心.y) - 锚点.y;
        if (最大X < 最小X) 最大X = 最小X = 区域.center.x - 锚点.x;
        if (最大Y < 最小Y) 最大Y = 最小Y = 区域.center.y - 锚点.y;
        return new Vector2(Mathf.Clamp(位置.x, 最小X, 最大X), Mathf.Clamp(位置.y, 最小Y, 最大Y));
    }

    private void OnDisable()
    {
        DestroyPopup();
    }

    private void OnDestroy()
    {
        DestroyPopup();
    }
}
