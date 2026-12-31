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

        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();
        Vector3 worldPoint;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvasRect,
                mousePosition + popupOffset,
                targetCanvas.worldCamera,
                out worldPoint))
        {
            // 轴心按鼠标所在半屏切换：鼠标在左半屏弹窗向右展开、在右半屏向左展开，
            // 下半屏向上展开、上半屏向下展开，保证弹窗既不挡指针也不出界面
            const float 间隙 = 8f;
            Rect 区域 = canvasRect.rect;
            Vector3 局部 = canvasRect.InverseTransformPoint(worldPoint);
            Vector2 轴心 = new Vector2(
                局部.x < 区域.center.x ? 0f : 1f,
                局部.y < 区域.center.y ? 0f : 1f);
            rectTransform.pivot = 轴心;
            局部.x += 轴心.x > 0f ? -间隙 : 间隙;
            局部.y += 轴心.y > 0f ? -间隙 : 间隙;
            rectTransform.position = 限制在画布内(canvasRect, rectTransform, canvasRect.TransformPoint(局部));
        }
        else
        {
            rectTransform.position = mousePosition + popupOffset;
        }
    }

    // 弹窗轴心跟随鼠标，且整体不超出界面边界；全部用世界坐标换算，不受锚点设置影响
    private static Vector3 限制在画布内(RectTransform 画布, RectTransform 弹窗, Vector3 世界点)
    {
        const float 边距 = 10f;
        Rect 区域 = 画布.rect;
        Vector2 尺寸 = 弹窗.rect.size;
        Vector2 轴心 = 弹窗.pivot;
        Vector3 局部 = 画布.InverseTransformPoint(世界点);
        float 最小X = 区域.xMin + 边距 + 尺寸.x * 轴心.x;
        float 最大X = 区域.xMax - 边距 - 尺寸.x * (1f - 轴心.x);
        float 最小Y = 区域.yMin + 边距 + 尺寸.y * 轴心.y;
        float 最大Y = 区域.yMax - 边距 - 尺寸.y * (1f - 轴心.y);
        if (最大X < 最小X) 最小X = 最大X = 区域.center.x;
        if (最大Y < 最小Y) 最小Y = 最大Y = 区域.center.y;

        局部.x = Mathf.Clamp(局部.x, 最小X, 最大X);
        局部.y = Mathf.Clamp(局部.y, 最小Y, 最大Y);
        return 画布.TransformPoint(局部);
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
