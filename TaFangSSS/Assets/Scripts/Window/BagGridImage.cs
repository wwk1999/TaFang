using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;
using UnityEngine.EventSystems;

public class BagGridImage : MonoBehaviour,IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [Header("弹窗设置")]
    [Tooltip("弹窗预制体路径（相对于Resources文件夹）")]
    [SerializeField] private string popupPrefabPath = "Prefabs/Window/背包Grid信息弹窗";
    
    [Tooltip("弹窗偏移量（相对于鼠标位置）")]
    [SerializeField] private Vector2 popupOffset = new Vector2(0, 0);
    
    [Tooltip("是否在鼠标移出时立即销毁")]
    [SerializeField] private bool destroyOnExit = true;
    // 当前显示的弹窗实例
    private GameObject currentPopup;
    // 弹窗所在的Canvas
    private Canvas targetCanvas;
    // 鼠标是否在当前Image内
    private bool isHovering = false;
    public BagGrid BagGrid;
    private bool 按下Shift=false;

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
        背包Grid信息弹窗 弹窗 = currentPopup.GetComponent<背包Grid信息弹窗>();
        弹窗.PropType = BagGrid.propType;
        弹窗.QualityType = PropConfig.GetProp品质(BagGrid.propType);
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
            rectTransform.localPosition = localPoint;
        }
        else
        {
            // 如果转换失败，使用屏幕坐标直接设置
            rectTransform.position = mousePosition + popupOffset;
        }
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            按下Shift = true;
        }
        else
        {
            按下Shift = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (PropConfig.Prop是否为法器材料(BagGrid.propType))
            {
                if (按下Shift)
                {
                    int 分解数量 = Mathf.FloorToInt(PlayerData.S.PropListDic[BagGrid.propType]);
                    float 获得粉尘 = 法器Config.Get法器材料分解粉尘(
                        PropConfig.GetProp阶数(BagGrid.propType)) * 分解数量
                        * (1f + 道场Config.供奉总属性.增加法器分解粉尘 / 100f)
                        * (1f + 属性config.仙子总属性.加分解粉尘 / 100f);
                    PlayerData.S.PropListDic[PropType.法器粉尘] += 获得粉尘;
                    PlayerData.S.PropListDic[BagGrid.propType] = 0;
                    ObserverModuleManager.S.SendEvent("SendUIToast", PropConfig.Get多语言PropName(PropType.法器粉尘)
                        , PropConfig.GetProp品质(PropType.法器粉尘), Mathf.Max(1, Mathf.RoundToInt(获得粉尘)));
                    ObserverModuleManager.S.SendEvent("刷新背包");
                }
                else
                {
                    ObserverModuleManager.S.SendEvent("显示法器材料分解弹窗", BagGrid.propType);
                }
            }
        }
    }
}
