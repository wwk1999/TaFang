using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Config
{
    /// <summary>游戏支持的语言。顺序与设置界面下拉框一致。</summary>
    public enum 语言Type
    {
        简体中文 = 0,
        繁体中文 = 1,
        英文 = 2,
        日文 = 3,
        韩文 = 4,
        泰文 = 5,
    }

   
    public static class 多语言Config
    {
        public static 语言Type 当前语言 { get; private set; }

        public static void 设置语言(语言Type 语言)
        {
            if (当前语言 == 语言) return;
            当前语言 = 语言;
        
        }
        /// <summary>下拉框显示用的语言名（各语言用自身文字显示）。</summary>
        public static readonly string[] 语言显示名 =
        {
            "简体中文", "繁體中文", "English", "日本語", "한국어", "ภาษาไทย",
        };
    }
}

