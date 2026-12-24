using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;

public class 城墙装备bg : MonoBehaviour
{
    public 城墙装备item 城墙装备item;

    /// <summary>
    /// 把某件法宝装到这个槽。
    /// 拖拽的法宝会离开原来的槽（原槽置空），目标槽无论原本有没有法宝都直接换成它。
    /// </summary>
    public void 装备(城墙道具Type type)
    {
        if (城墙装备item == null || type == 城墙道具Type.None) return;
        if (城墙装备item.suo.gameObject.activeSelf)
        {
            // 没解锁的槽放不进去，给个提示，不然看起来像拖拽失效
            Debug.Log("[城墙装备] " + 城墙装备item.城墙装备QualityType + " 槽未解锁，拒绝 " + type);
            ObserverModuleManager.S.SendEvent("SendUIToast", "该槽位" + 城墙装备item.SuoText.text);
            return;
        }

        var 装置表 = PlayerData.S.当前装备城墙道具Dic;
        QualityType 目标槽 = 城墙装备item.城墙装备QualityType;
        if (装置表[目标槽] == type) return; // 已经在这个槽里，不用动

        // 先找这件法宝原来在哪个槽（可能来自法宝列表，本来就没装备）
        QualityType 原槽 = QualityType.None;
        for (int i = 1; i <= 8; i++)
        {
            if (装置表[(QualityType)i] == type)
            {
                原槽 = (QualityType)i;
                break;
            }
        }

        城墙道具Type 被顶替 = 装置表[目标槽];
        // 原槽只置空，不把被顶替的法宝挪过去；被顶替的那件等于被卸下
        if (原槽 != QualityType.None)
        {
            装置表[原槽] = 城墙道具Type.None;
        }
        装置表[目标槽] = type;

        Debug.Log("[城墙装备] " + type + " → " + 目标槽 + " 槽" + (原槽 != QualityType.None ? "，原槽 " + 原槽 + " 置空" : "") + (被顶替 != 城墙道具Type.None ? "，顶替掉 " + 被顶替 : ""));
        ObserverModuleManager.S.SendEvent("刷新城墙界面");
    }
}
