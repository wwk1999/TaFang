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
/// 松手后的装备判定统一由 城墙界面.Update 处理，这里只负责"进入拖拽"和本地复位，避免多个 item 抢状态。
/// </summary>
public class 城墙法宝image : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public 城墙法宝item 城墙法宝item;
    private ScrollRect 列表;
    private Vector3 MousePos;
    private float 当前时间 = 0;
    private float 需要时间 = 0.2f;
    private bool IsSend = false;
    /// <summary>是否真的按在本件法宝上。之前只比鼠标位置，别的法宝会跟着一起累积长按。</summary>
    private bool 按下了 = false;

    private void Awake()
    {
        列表 = GetComponentInParent<ScrollRect>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        按下了 = true;
        MousePos = Input.mousePosition;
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

    private void Update()
    {
        // 未解锁的法宝：单击、长按都不响应
        if (!城墙法宝item.已解锁)
        {
            按下了 = false;
            IsSend = false;
            当前时间 = 0;
            return;
        }

        if (!Input.GetMouseButton(0))
        {
            按下了 = false;
        }

        // 界面层松手后会把全局拖拽状态清掉，这里跟着复位本地标记，下次长按才能再触发
        if (IsSend && !HeroWindowController.S.城墙IsDrag)
        {
            IsSend = false;
            当前时间 = 0;
            return;
        }

        if (按下了 && Input.GetMouseButton(0) && Input.mousePosition == MousePos)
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

            // 记录这次真正在拖的法宝，界面松手时按它来装，避免用可能被改写的全局 type
            var 界面 = UnityEngine.Object.FindObjectOfType<城墙界面>();
            if (界面 != null) 界面.拖拽中的法宝 = 城墙法宝item;
        }
    }
}
