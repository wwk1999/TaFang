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

    public class 语言Key
    {
        public int key;
        public string 简体中文;
        public string 繁体中文;
        public string 英文;
        public string 日文;
        public string 韩文;
        public string 泰文;
    }
   
    public static class 多语言Config
    {
        public static Dictionary<int, 语言Key> 多语言配置 = new Dictionary<int, 语言Key>()
        {
            {1, new 语言Key(){ key = 1, 简体中文 = "语言设置", 繁体中文 = "語言設定", 英文 = "Language", 日文 = "言語設定", 韩文 = "언어 설정", 泰文 = "การตั้งค่าภาษา" }},
            {2, new 语言Key(){ key = 2, 简体中文 = "分辨率设置", 繁体中文 = "解析度設定", 英文 = "Resolution", 日文 = "解像度設定", 韩文 = "해상도 설정", 泰文 = "การตั้งค่าความละเอียด" }},
            {3, new 语言Key(){ key = 3, 简体中文 = "背景乐", 繁体中文 = "背景音樂", 英文 = "BGM", 日文 = "BGM", 韩文 = "배경음악", 泰文 = "เพลงประกอบ" }},
            {4, new 语言Key(){ key = 4, 简体中文 = "音效", 繁体中文 = "音效", 英文 = "Sound Effects", 日文 = "効果音", 韩文 = "효과음", 泰文 = "เอฟเฟกต์เสียง" }},
            {5, new 语言Key(){ key = 5, 简体中文 = "天枢汇星图", 繁体中文 = "天樞匯星圖", 英文 = "Tianshu Star Chart", 日文 = "天枢星図", 韩文 = "천추 성도", 泰文 = "แผนที่ดาวเทียนซู" }},
            {6, new 语言Key(){ key = 6, 简体中文 = "噬灵珠", 繁体中文 = "噬靈珠", 英文 = "Spirit Devouring Orb", 日文 = "噬霊珠", 韩文 = "식령주", 泰文 = "ลูกแก้วกลืนวิญญาณ" }},
            {7, new 语言Key(){ key = 7, 简体中文 = "窗口模式", 繁体中文 = "視窗模式", 英文 = "Window Mode", 日文 = "ウィンドウモード", 韩文 = "창 모드", 泰文 = "โหมดหน้าต่าง" }},
            {8, new 语言Key(){ key = 8, 简体中文 = "结束游戏", 繁体中文 = "結束遊戲", 英文 = "Quit Game", 日文 = "ゲーム終了", 韩文 = "게임 종료", 泰文 = "ออกจากเกม" }},
            {9, new 语言Key(){ key = 9, 简体中文 = "游戏设置", 繁体中文 = "遊戲設定", 英文 = "Game Settings", 日文 = "ゲーム設定", 韩文 = "게임 설정", 泰文 = "การตั้งค่าเกม" }},
        };
        public static void 设置语言(语言Type 语言)
        {
            if (PlayerData.S.当前语言 == 语言) return;
            PlayerData.S.当前语言 = 语言;
            ObserverModuleManager.S.SendEvent("切换语言",语言);
        }
     
    }
}

