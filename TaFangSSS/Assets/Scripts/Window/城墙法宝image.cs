using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 城墙法宝拖到装备槽。
/// 注意：本组件必须和热区的 Button 挂在同一个 GameObject 上，
/// 否则 Button 会先吃掉 IPointerDownHandler（ExecuteHierarchy 只调用层级上第一个 handler），
/// 长按计时永远进不去。
/// 未进入长按拖拽时，拖拽事件要转发给列表的 ScrollRect，否则列表也滑不动。
/// </summary>
public class 城墙法宝image : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public 城墙法宝item 城墙法宝item;
    private ScrollRect 列表;
    private Vector3 MousePos;
    private float 当前时间 = 0;
    private float 需要时间 = 0.2f;
    private bool IsSend = false;

    private void Awake()
    {
        列表 = GetComponentInParent<ScrollRect>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        MousePos = Input.mousePosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        清理拖拽();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!IsSend)
        {
            // 还没长按进入拖拽：把拖动交给列表
            转发开始拖动(eventData);
            转发拖动(eventData);
            return;
        }
        ObserverModuleManager.S.SendEvent("锁定列表");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!IsSend)
        {
            转发拖动(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        转发结束拖动(eventData);
        清理拖拽();
    }

    private void 转发开始拖动(PointerEventData eventData)
    {
        if (列表 != null) ExecuteEvents.Execute(列表.gameObject, eventData, ExecuteEvents.beginDragHandler);
    }

    private void 转发拖动(PointerEventData eventData)
    {
        if (列表 != null) ExecuteEvents.Execute(列表.gameObject, eventData, ExecuteEvents.dragHandler);
    }

    private void 转发结束拖动(PointerEventData eventData)
    {
        if (列表 != null) ExecuteEvents.Execute(列表.gameObject, eventData, ExecuteEvents.endDragHandler);
    }

    private void 清理拖拽()
    {
        ObserverModuleManager.S.SendEvent("解锁列表");
        IsSend = false;
        当前时间 = 0;
        HeroWindowController.S.城墙IsDrag = false;
        HeroWindowController.S.城墙道具Type = 城墙道具Type.None;
    }

    private void Update()
    {
        // 热区上有 Button，pointerUp 不一定能到本节点，松手这里延迟一帧收尾，
        // 保证 EventSystem 先派发完装备槽的 OnDrop（同帧）再清拖拽状态。
        if (Input.GetMouseButtonUp(0) && IsSend)
        {
            StartCoroutine(延迟清理());
        }

        if (Input.GetMouseButton(0) && Input.mousePosition == MousePos)
        {
            当前时间 += Time.deltaTime;
        }
        else
        {
            当前时间 = 0;
        }

        if (当前时间 >= 需要时间 && !IsSend)
        {
            ObserverModuleManager.S.SendEvent("锁定列表");
            HeroWindowController.S.城墙IsDrag = true;
            HeroWindowController.S.城墙道具Type = 城墙法宝item.type;
            IsSend = true;
        }
    }

    private IEnumerator 延迟清理()
    {
        yield return null;
        清理拖拽();
    }
}
