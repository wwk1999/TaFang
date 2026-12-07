using System;
using System.Collections.Generic;
using Config;
using UnityEngine;

public enum 技能Type{
    None,
    
    //星级
    英雄伤害,
    技能冷却缩减,
    击退距离,
    效果范围,
    瑶池减速效果,
    瑶池持续时间,
    龟丞相减速,
    
    妲己效果,
    妲己持续时间,
    孙悟空挥棒次数,
    琼霄控制时长,
    
    
    女娲效果,
    女娲持续时间,
    
    元始火种个数,
    火种旋转速度,
    元始下场时间,
    玄冰风弹道速度减少,
    玄冰风每秒增长速度增加,
    无极天火数量,
    混沌开天拳出拳数量增加,
    
    
    //神通
    神通冷却时间,
    神通伤害1,
    神通伤害2,

    神通能量,
    
    //辅助
    被辅助英雄伤害,
    被辅助英雄暴击率,
    被辅助英雄暴击伤害,
    
    //新增
    技能伤害1,
    技能伤害2,
    射手分裂,
    射手穿透,
    
    物理伤害,
    雷电伤害,
    黑暗伤害,
    火焰伤害,
    冰霜伤害,
    
    火焰灼烧伤害,
    火焰灼烧时间,
    火焰灼烧最大层数,
    
    冰减速,
    冰概率冰冻,
    冰冻时间,
    冰冻增伤,
    
    易电状态概率,
    易电状态时间,
    易电状态伤害,
    
    
    黑暗印记储存伤害,
    黑暗印记减少引爆层数,
    黑暗印记增加引爆层数,

    物理碎甲怪物百分比,
    物理碎甲领主攻击百分比,
    物理无抗性加伤害,
    
    增加所有英雄伤害,
    
    寻宝速度,
    概率紫变橙,
    概率橙变粉,
    概率粉变红,
    概率红变彩,
    概率提升数量,  
    
    暴击率,
    暴击伤害,
    普通怪增伤,
    精英怪增伤,
    首领怪增伤,
    石敢当锤子速度,
    
    被辅助英雄普通怪伤害,
    被辅助英雄精英怪伤害,
    被辅助英雄首领怪伤害,
    被辅助元素伤害,
    
    哪吒神通数量,
    碧霄神通数量,
    羲和神通数量,
    
    被辅助英雄技能伤害,
    女娲神通效果,
}

public class 技能树属性
{
        public float 英雄伤害;
        public float 技能冷却缩减;
        public float 击退距离;
        public float 效果范围;
        public float 瑶池减速效果;
        public float 瑶池持续时间;
        public float 龟丞相减速;
    
        public float 妲己效果;
        public float 妲己持续时间;
        public float 孙悟空挥棒次数;
        public float 琼霄控制时长;
        public float 女娲效果;
        public float 女娲持续时间;
    
        public float 元始火种个数;
        public float 火种旋转速度;
        public float 元始下场时间;
        public float 玄冰风弹道速度减少;
        public float 玄冰风每秒增长速度增加;
        public float 无极天火数量;
        public float 混沌开天拳出拳数量增加;
    
    
        //神通
        public float 神通冷却时间;
        public float 神通伤害;
        public float 神通能量;
        public float 被辅助英雄伤害;
        public float 被辅助英雄暴击率;
        public float 被辅助英雄暴击伤害;
    
        public float 技能伤害;
        public float 射手分裂;
        public float 射手穿透;
        public float 物理伤害;
        public float 雷电伤害;
        public float 黑暗伤害;
        public float 火焰伤害;
        public float 冰霜伤害;
    
        public float 火焰灼烧伤害;//默认灼烧2s
        public float 火焰灼烧时间;
        public float 火焰灼烧最大层数;
        public float 冰减速;
        public float 冰概率冰冻;
        public float 冰冻时间;//冰冻时间默认1s
        public float 冰冻增伤;
    
        public float 易电状态概率;//易电状态默认加30%伤害
        public float 易电状态时间;
        public float 易电状态伤害;
        public float 黑暗印记储存伤害;//黑暗印记默认5层
        public float 黑暗印记减少引爆层数;
        public float 黑暗印记增加引爆层数;

        public float 物理碎甲怪物百分比;
        public float 物理碎甲领主攻击百分比;
        public float 物理无抗性加伤害;
        public float 增加所有英雄伤害;
    
        public float 寻宝速度;
        public float 概率紫变橙;
        public float 概率橙变粉;
        public float 概率粉变红;
        public float 概率红变彩;
        public float 概率提升数量;  
    
        public float 暴击率;
        public float 暴击伤害;
        public float 普通怪增伤;
        public float 精英怪增伤;
        public float 首领怪增伤;
        public float 石敢当锤子速度;
    
        public float 被辅助英雄普通怪伤害;
        public float 被辅助英雄精英怪伤害;
        public float 被辅助英雄首领怪伤害;
        public float 被辅助元素伤害;
    
        public float 哪吒神通数量;
        public float 碧霄神通数量;
        public float 羲和神通数量;
    
        public float 被辅助英雄技能伤害;
        public float 女娲神通效果;
}

public class 英雄技能item
{
    public 技能Type 技能Type;
    public bool 是否有前置=false;
    public float count;
    public int 最大等级;
}

public enum 英雄境界Type
{
    None,
    寻道,
    悟道,
    入道,
    证道,
}

public class 英雄技能树Config
{
    private static string 取多语言技能(语言Key key)
    {
        if (key == null) return "";
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }

    private static readonly Dictionary<技能Type, 语言Key> 技能名多语言原文 = new Dictionary<技能Type, 语言Key>()
    {
        { 技能Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 技能Type.英雄伤害, new 语言Key(){ 简体中文="仙威", 繁体中文="仙威", 英文="Immortal Might", 日文="仙威", 韩文="선위", 泰文="อำนาจเซียน" } },
        { 技能Type.技能冷却缩减, new 语言Key(){ 简体中文="道法", 繁体中文="道法", 英文="Dao Art", 日文="道法", 韩文="도법", 泰文="วิชาเต๋า" } },
        { 技能Type.击退距离, new 语言Key(){ 简体中文="镇军", 繁体中文="鎮軍", 英文="Rally", 日文="鎮軍", 韩文="진군", 泰文="ปลุกขวัญ" } },
        { 技能Type.效果范围, new 语言Key(){ 简体中文="法域", 繁体中文="法域", 英文="Domain", 日文="法域", 韩文="법역", 泰文="แดน법" } },
        { 技能Type.瑶池减速效果, new 语言Key(){ 简体中文="锁仙", 繁体中文="鎖仙", 英文="Immortal Lock", 日文="鎖仙", 韩文="쇄선", 泰文="ล็อกเซียน" } },
        { 技能Type.瑶池持续时间, new 语言Key(){ 简体中文="瑶驻", 繁体中文="瑤駐", 英文="Jade Abide", 日文="瑤駐", 韩文="요주", 泰文="หยกสถิต" } },
        { 技能Type.龟丞相减速, new 语言Key(){ 简体中文="龟息", 繁体中文="龜息", 英文="Turtle Breath", 日文="亀息", 韩文="귀식", 泰文="ลมหายใจเต่า" } },
        { 技能Type.妲己效果, new 语言Key(){ 简体中文="狐媚", 繁体中文="狐媚", 英文="Fox Charm", 日文="狐媚", 韩文="호미", 泰文="เสน่ห์จิ้งจอก" } },
        { 技能Type.妲己持续时间, new 语言Key(){ 简体中文="媚骨", 繁体中文="媚骨", 英文="Charm Bone", 日文="媚骨", 韩文="미골", 泰文="กระดูกเสน่ห์" } },
        { 技能Type.孙悟空挥棒次数, new 语言Key(){ 简体中文="擎天", 繁体中文="擎天", 英文="Sky Pillar", 日文="擎天", 韩文="경천", 泰文="ค้ำฟ้า" } },
        { 技能Type.琼霄控制时长, new 语言Key(){ 简体中文="锁魂", 繁体中文="鎖魂", 英文="Soul Lock", 日文="鎖魂", 韩文="쇄혼", 泰文="ล็อกวิญญาณ" } },
        { 技能Type.女娲效果, new 语言Key(){ 简体中文="补天", 繁体中文="補天", 英文="Mend Sky", 日文="補天", 韩文="보천", 泰文="ซ่อมฟ้า" } },
        { 技能Type.女娲持续时间, new 语言Key(){ 简体中文="余烬", 繁体中文="餘燼", 英文="Ember", 日文="残り火", 韩文="여진", 泰文="ถ่านไฟ" } },
        { 技能Type.元始火种个数, new 语言Key(){ 简体中文="火种", 繁体中文="火種", 英文="Seed of Fire", 日文="火種", 韩文="화종", 泰文="เมล็ดไฟ" } },
        { 技能Type.火种旋转速度, new 语言Key(){ 简体中文="旋天", 繁体中文="旋天", 英文="Heaven Spin", 日文="旋天", 韩文="선천", 泰文="หมุนฟ้า" } },
        { 技能Type.元始下场时间, new 语言Key(){ 简体中文="临尘", 繁体中文="臨塵", 英文="Descend", 日文="降臨", 韩文="임진", 泰文="ลงมา" } },
        { 技能Type.玄冰风弹道速度减少, new 语言Key(){ 简体中文="冰滞", 繁体中文="冰滯", 英文="Ice Slow", 日文="氷滞", 韩文="빙체", 泰文="น้ำแข็งหนืด" } },
        { 技能Type.玄冰风每秒增长速度增加, new 语言Key(){ 简体中文="冰凝", 繁体中文="冰凝", 英文="Ice Coag", 日文="氷凝", 韩文="빙응", 泰文="น้ำแข็งแข็งตัว" } },
        { 技能Type.无极天火数量, new 语言Key(){ 简体中文="天火", 繁体中文="天火", 英文="Heaven Fire", 日文="天火", 韩文="천화", 泰文="ไฟสวรรค์" } },
        { 技能Type.混沌开天拳出拳数量增加, new 语言Key(){ 简体中文="开天", 繁体中文="開天", 英文="Sky Split", 日文="開天", 韩文="개천", 泰文="แยกฟ้า" } },
        { 技能Type.神通冷却时间, new 语言Key(){ 简体中文="神冷", 繁体中文="神冷", 英文="CD Cut", 日文="神冷", 韩文="신랭", 泰文="ลดคูลดาวน์" } },
        { 技能Type.神通伤害1, new 语言Key(){ 简体中文="神伐", 繁体中文="神伐", 英文="Divine Strike", 日文="神伐", 韩文="신벌", 泰文="ลงทัณฑ์สวรรค์" } },
        { 技能Type.神通伤害2, new 语言Key(){ 简体中文="神伐", 繁体中文="神伐", 英文="Divine Strike", 日文="神伐", 韩文="신벌", 泰文="ลงทัณฑ์สวรรค์" } },
        { 技能Type.神通能量, new 语言Key(){ 简体中文="神力", 繁体中文="神力", 英文="Divine Energy", 日文="神力", 韩文="신력", 泰文="พลังสวรรค์" } },
        { 技能Type.被辅助英雄伤害, new 语言Key(){ 简体中文="辅威", 繁体中文="輔威", 英文="Ally Power", 日文="補威", 韩文="보위", 泰文="เสริมพลัง" } },
        { 技能Type.被辅助英雄暴击率, new 语言Key(){ 简体中文="辅暴", 繁体中文="輔暴", 英文="Ally Crit", 日文="補暴", 韩文="보폭", 泰文="เสริมคริติคอล" } },
        { 技能Type.被辅助英雄暴击伤害, new 语言Key(){ 简体中文="辅伤", 繁体中文="輔傷", 英文="Ally Crit DMG", 日文="補傷", 韩文="보상", 泰文="เสริมคริติคอลดาเมจ" } },
        { 技能Type.技能伤害1, new 语言Key(){ 简体中文="技伐", 繁体中文="技伐", 英文="Skill Strike", 日文="技伐", 韩文="기벌", 泰文="โจมตีสกิล" } },
        { 技能Type.技能伤害2, new 语言Key(){ 简体中文="技伐", 繁体中文="技伐", 英文="Skill Strike", 日文="技伐", 韩文="기벌", 泰文="โจมตีสกิล" } },
        { 技能Type.射手分裂, new 语言Key(){ 简体中文="分光", 繁体中文="分光", 英文="Split Light", 日文="分光", 韩文="분광", 泰文="แยกแสง" } },
        { 技能Type.射手穿透, new 语言Key(){ 简体中文="破霄", 繁体中文="破霄", 英文="Sky Pierce", 日文="破霄", 韩文="파소", 泰文="เจาะฟ้า" } },
        { 技能Type.物理伤害, new 语言Key(){ 简体中文="力破", 繁体中文="力破", 英文="Power Break", 日文="力破", 韩文="역파", 泰文="ทลาย" } },
        { 技能Type.雷电伤害, new 语言Key(){ 简体中文="雷诛", 繁体中文="雷誅", 英文="Thunder Punish", 日文="雷誅", 韩文="뇌주", 泰文="ลงทัณฑ์สายฟ้า" } },
        { 技能Type.黑暗伤害, new 语言Key(){ 简体中文="幽冥", 繁体中文="幽冥", 英文="Nether", 日文="幽冥", 韩文="유명", 泰文="ยมโลก" } },
        { 技能Type.火焰伤害, new 语言Key(){ 简体中文="焚天", 繁体中文="焚天", 英文="Sky Burn", 日文="焚天", 韩文="분천", 泰文="เผาฟ้า" } },
        { 技能Type.冰霜伤害, new 语言Key(){ 简体中文="寒魄", 繁体中文="寒魄", 英文="Frost Soul", 日文="寒魄", 韩文="한백", 泰文="วิญญาณหนาว" } },
        { 技能Type.火焰灼烧伤害, new 语言Key(){ 简体中文="灼身", 繁体中文="灼身", 英文="Scorch", 日文="灼身", 韩文="작신", 泰文="เผาร่าง" } },
        { 技能Type.火焰灼烧时间, new 语言Key(){ 简体中文="焚时", 繁体中文="焚時", 英文="Burn Time", 日文="焚時", 韩文="분시", 泰文="เวลาเผา" } },
        { 技能Type.火焰灼烧最大层数, new 语言Key(){ 简体中文="叠焰", 繁体中文="疊焰", 英文="Stack Flame", 日文="疊焰", 韩文="첩염", 泰文="ซ้อนเปลว" } },
        { 技能Type.冰减速, new 语言Key(){ 简体中文="冰滞", 繁体中文="冰滯", 英文="Ice Slow", 日文="氷滞", 韩文="빙체", 泰文="น้ำแข็งหนืด" } },
        { 技能Type.冰概率冰冻, new 语言Key(){ 简体中文="冰封", 繁体中文="冰封", 英文="Ice Seal", 日文="氷封", 韩文="빙봉", 泰文="ผนึกน้ำแข็ง" } },
        { 技能Type.冰冻时间, new 语言Key(){ 简体中文="冻时", 繁体中文="凍時", 英文="Freeze Time", 日文="凍時", 韩文="동시", 泰文="เวลาหยุด" } },
        { 技能Type.冰冻增伤, new 语言Key(){ 简体中文="永冻", 繁体中文="永凍", 英文="Everfrost", 日文="永凍", 韩文="영동", 泰文="น้ำแข็งนิรันดร์" } },
        { 技能Type.易电状态概率, new 语言Key(){ 简体中文="雷引", 繁体中文="雷引", 英文="Thunder Guide", 日文="雷引", 韩文="뇌인", 泰文="ชักนำสายฟ้า" } },
        { 技能Type.易电状态时间, new 语言Key(){ 简体中文="永雷", 繁体中文="永雷", 英文="Everthunder", 日文="永雷", 韩文="영뢰", 泰文="สายฟ้านิรันดร์" } },
        { 技能Type.易电状态伤害, new 语言Key(){ 简体中文="雷伤", 繁体中文="雷傷", 英文="Thunder DMG", 日文="雷傷", 韩文="뇌상", 泰文="ดาเมจสายฟ้า" } },
        { 技能Type.黑暗印记储存伤害, new 语言Key(){ 简体中文="暗印", 繁体中文="暗印", 英文="Dark Mark", 日文="闇印", 韩文="암인", 泰文="ตรามืด" } },
        { 技能Type.黑暗印记减少引爆层数, new 语言Key(){ 简体中文="阴印", 繁体中文="陰印", 英文="Yin Mark", 日文="陰印", 韩文="음인", 泰文="ตราหยิน" } },
        { 技能Type.黑暗印记增加引爆层数, new 语言Key(){ 简体中文="阳印", 繁体中文="陽印", 英文="Yang Mark", 日文="陽印", 韩文="양인", 泰文="ตราหยาง" } },
        { 技能Type.物理碎甲怪物百分比, new 语言Key(){ 简体中文="碎妖", 繁体中文="碎妖", 英文="Demon Break", 日文="碎妖", 韩文="쇄요", 泰文="ทลายปีศาจ" } },
        { 技能Type.物理碎甲领主攻击百分比, new 语言Key(){ 简体中文="碎尊", 繁体中文="碎尊", 英文="Lord Break", 日文="碎尊", 韩文="쇄존", 泰文="ทลายเจ้า" } },
        { 技能Type.物理无抗性加伤害, new 语言Key(){ 简体中文="破抗", 繁体中文="破抗", 英文="Break Resist", 日文="破抗", 韩文="파항", 泰文="เจาะต้านทาน" } },
        { 技能Type.增加所有英雄伤害, new 语言Key(){ 简体中文="众仙", 繁体中文="眾仙", 英文="All Immortals", 日文="衆仙", 韩文="중선", 泰文="เซียนทั้งมวล" } },
        { 技能Type.寻宝速度, new 语言Key(){ 简体中文="天机", 繁体中文="天機", 英文="Omnisight", 日文="天機", 韩文="천기", 泰文="ล่วงรู้ฟ้า" } },
        { 技能Type.概率紫变橙, new 语言Key(){ 简体中文="紫气化橙", 繁体中文="紫氣化橙", 英文="Purple to Orange", 日文="紫気化橙", 韩文="자기화충", 泰文="ม่วงเป็นส้ม" } },
        { 技能Type.概率橙变粉, new 语言Key(){ 简体中文="橙霞化粉", 繁体中文="橙霞化粉", 英文="Orange to Pink", 日文="橙霞化粉", 韩文="등하화분", 泰文="ส้มเป็นชมพู" } },
        { 技能Type.概率粉变红, new 语言Key(){ 简体中文="粉云化红", 繁体中文="粉雲化紅", 英文="Pink to Red", 日文="粉雲化紅", 韩文="분운화홍", 泰文="ชมพูเป็นแดง" } },
        { 技能Type.概率红变彩, new 语言Key(){ 简体中文="红莲化彩", 繁体中文="紅蓮化彩", 英文="Red to Prism", 日文="紅蓮化彩", 韩文="홍련화채", 泰文="แดงเป็นหลากสี" } },
        { 技能Type.概率提升数量, new 语言Key(){ 简体中文="多宝", 繁体中文="多寶", 英文="More Loot", 日文="多宝", 韩文="다보", 泰文="สมบัติมาก" } },
        { 技能Type.暴击率, new 语言Key(){ 简体中文="会心", 繁体中文="會心", 英文="Crit Rate", 日文="会心", 韩文="회심", 泰文="อัตราคริติคอล" } },
        { 技能Type.暴击伤害, new 语言Key(){ 简体中文="致命", 繁体中文="致命", 英文="Crit DMG", 日文="致命", 韩文="치명", 泰文="ดาเมจคริติคอล" } },
        { 技能Type.普通怪增伤, new 语言Key(){ 简体中文="屠妖", 繁体中文="屠妖", 英文="Slayer", 日文="屠妖", 韩文="도요", 泰文="สังหารปีศาจ" } },
        { 技能Type.精英怪增伤, new 语言Key(){ 简体中文="斩魔", 繁体中文="斬魔", 英文="Demon Slay", 日文="斬魔", 韩文="참마", 泰文="ฟันปีศาจ" } },
        { 技能Type.首领怪增伤, new 语言Key(){ 简体中文="弑尊", 繁体中文="弑尊", 英文="Lord Slay", 日文="弑尊", 韩文="시존", 泰文="สังหารเจ้า" } },
        { 技能Type.石敢当锤子速度, new 语言Key(){ 简体中文="石速", 繁体中文="石速", 英文="Hammer Speed", 日文="石速", 韩文="석속", 泰文="ความเร็วค้อน" } },
        { 技能Type.被辅助英雄普通怪伤害, new 语言Key(){ 简体中文="辅屠", 繁体中文="輔屠", 英文="Ally Slay", 日文="補屠", 韩文="보도", 泰文="เสริมสังหาร" } },
        { 技能Type.被辅助英雄精英怪伤害, new 语言Key(){ 简体中文="辅斩", 繁体中文="輔斬", 英文="Ally Demon", 日文="補斬", 韩文="보참", 泰文="เสริมฟัน" } },
        { 技能Type.被辅助英雄首领怪伤害, new 语言Key(){ 简体中文="辅弑", 繁体中文="輔弑", 英文="Ally Lord", 日文="補弑", 韩文="보시", 泰文="เสริมสังหารเจ้า" } },
        { 技能Type.被辅助元素伤害, new 语言Key(){ 简体中文="辅元", 繁体中文="輔元", 英文="Ally Element", 日文="補元", 韩文="보원", 泰文="เสริมธาตุ" } },
        { 技能Type.哪吒神通数量, new 语言Key(){ 简体中文="焚天", 繁体中文="焚天", 英文="Sky Burn", 日文="焚天", 韩文="분천", 泰文="เผาฟ้า" } },
        { 技能Type.碧霄神通数量, new 语言Key(){ 简体中文="碧落", 繁体中文="碧落", 英文="Azure Fall", 日文="碧落", 韩文="벽락", 泰文="นภาคราม" } },
        { 技能Type.羲和神通数量, new 语言Key(){ 简体中文="日轮", 繁体中文="日輪", 英文="Sun Wheel", 日文="日輪", 韩文="일륜", 泰文="วงสุริยะ" } },
        { 技能Type.被辅助英雄技能伤害, new 语言Key(){ 简体中文="辅技", 繁体中文="輔技", 英文="Ally Skill", 日文="補技", 韩文="보기", 泰文="เสริมสกิล" } },
        { 技能Type.女娲神通效果, new 语言Key(){ 简体中文="造化", 繁体中文="造化", 英文="Creation", 日文="造化", 韩文="조화", 泰文="สรรสร้าง" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<技能Type, string>> 多语言技能名缓存
        = new Dictionary<语言Type, Dictionary<技能Type, string>>();

    /// <summary>技能名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<技能Type, string> 多语言技能名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 技能名Dic;
            if (!多语言技能名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<技能Type, string>();
                foreach (var kv in 技能名Dic)
                    dict[kv.Key] = 技能名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言技能(key) : kv.Value;
                多语言技能名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<技能Type, string> 技能名Dic = new Dictionary<技能Type, string>()
{
    { 技能Type.None, "无" },

    //星级
    { 技能Type.英雄伤害, "仙威" },
    { 技能Type.技能冷却缩减, "道法" },
    { 技能Type.击退距离, "镇军" },
    { 技能Type.效果范围, "法域" },
    { 技能Type.瑶池减速效果, "锁仙" },
    { 技能Type.瑶池持续时间, "瑶驻" },
    { 技能Type.龟丞相减速, "龟息" },

    { 技能Type.妲己效果, "狐媚" },
    { 技能Type.妲己持续时间, "媚骨" },
    { 技能Type.孙悟空挥棒次数, "擎天" },
    { 技能Type.琼霄控制时长, "锁魂" },

    { 技能Type.女娲效果, "补天" },
    { 技能Type.女娲持续时间, "余烬" },

    { 技能Type.元始火种个数, "火种" },
    { 技能Type.火种旋转速度, "旋天" },
    { 技能Type.元始下场时间, "临尘" },
    { 技能Type.玄冰风弹道速度减少, "冰滞" },
    { 技能Type.玄冰风每秒增长速度增加, "冰凝" },
    { 技能Type.无极天火数量, "天火" },
    { 技能Type.混沌开天拳出拳数量增加, "开天" },

    //神通
    { 技能Type.神通冷却时间, "神冷" },
    { 技能Type.神通伤害1, "神伐" },
    { 技能Type.神通伤害2, "神伐" },
    { 技能Type.神通能量, "神力" },

    //辅助
    { 技能Type.被辅助英雄伤害, "辅威" },
    { 技能Type.被辅助英雄暴击率, "辅暴" },
    { 技能Type.被辅助英雄暴击伤害, "辅伤" },

    //新增
    { 技能Type.技能伤害1, "技伐" },
    { 技能Type.技能伤害2, "技伐" },
    { 技能Type.射手分裂, "分光" },
    { 技能Type.射手穿透, "破霄" },

    { 技能Type.物理伤害, "力破" },
    { 技能Type.雷电伤害, "雷诛" },
    { 技能Type.黑暗伤害, "幽冥" },
    { 技能Type.火焰伤害, "焚天" },
    { 技能Type.冰霜伤害, "寒魄" },

    { 技能Type.火焰灼烧伤害, "灼身" },
    { 技能Type.火焰灼烧时间, "焚时" },
    { 技能Type.火焰灼烧最大层数, "叠焰" },

    { 技能Type.冰减速, "冰滞" },
    { 技能Type.冰概率冰冻, "冰封" },
    { 技能Type.冰冻时间, "冻时" },
    { 技能Type.冰冻增伤, "永冻" },

    { 技能Type.易电状态概率, "雷引" },
    { 技能Type.易电状态时间, "永雷" },
    { 技能Type.易电状态伤害, "雷伤" },

    { 技能Type.黑暗印记储存伤害, "暗印" },
    { 技能Type.黑暗印记减少引爆层数, "阴印" },
    { 技能Type.黑暗印记增加引爆层数, "阳印" },

    { 技能Type.物理碎甲怪物百分比, "碎妖" },
    { 技能Type.物理碎甲领主攻击百分比, "碎尊" },
    { 技能Type.物理无抗性加伤害, "破抗" },

    { 技能Type.增加所有英雄伤害, "众仙" },

    { 技能Type.寻宝速度, "天机" },
    { 技能Type.概率紫变橙, "紫气化橙" },
    { 技能Type.概率橙变粉, "橙霞化粉" },
    { 技能Type.概率粉变红, "粉云化红" },
    { 技能Type.概率红变彩, "红莲化彩" },
    { 技能Type.概率提升数量, "多宝" },

    { 技能Type.暴击率, "会心" },
    { 技能Type.暴击伤害, "致命" },
    { 技能Type.普通怪增伤, "屠妖" },
    { 技能Type.精英怪增伤, "斩魔" },
    { 技能Type.首领怪增伤, "弑尊" },
    { 技能Type.石敢当锤子速度, "石速" },

    { 技能Type.被辅助英雄普通怪伤害, "辅屠" },
    { 技能Type.被辅助英雄精英怪伤害, "辅斩" },
    { 技能Type.被辅助英雄首领怪伤害, "辅弑" },
    { 技能Type.被辅助元素伤害, "辅元" },

    { 技能Type.哪吒神通数量, "焚天" },
    { 技能Type.碧霄神通数量, "碧落" },
    { 技能Type.羲和神通数量, "日轮" },

    { 技能Type.被辅助英雄技能伤害, "辅技" },
    { 技能Type.女娲神通效果, "造化" },
};
    private static readonly 语言Key 每级文本 = new 语言Key(){ 简体中文="每级", 繁体中文="每級", 英文="Per Level ", 日文="毎レベル", 韩文="레벨당 ", 泰文="ต่อระดับ " };

    public static string Get多语言技能info(HeroType heroType,技能Type 技能Type)
    {
        string desc = 多语言技能名Dic.TryGetValue(技能Type, out var d) ? d : string.Empty;
        string 每级 = 取多语言技能(每级文本);

        // 在该英雄的技能树配置中找到对应技能Type的节点，取其每级加成值count
        float 每级数值 = 0f;
        bool 找到 = false;
        if (技能Type != 技能Type.None &&
            英雄技能树Dic.TryGetValue(heroType, out var 配置表) && 配置表 != null)
        {
            foreach (var 行 in 配置表)
            {
                if (行 == null) continue;
                foreach (var item in 行)
                {
                    if (item != null && item.技能Type == 技能Type)
                    {
                        每级数值 = item.count;
                        找到 = true;
                        break;
                    }
                }
                if (找到) break;
            }
        }

        if (!找到) return 每级 + desc;

        // 后缀：0=带S（秒），1=不带，2=带%
        string 后缀 = 技能后缀(技能Type) switch
        {
            0 => "S",
            2 => "%",
            _ => string.Empty,
        };

        string 数值 = 每级数值 == Mathf.Floor(每级数值)
            ? ((int)每级数值).ToString()
            : 每级数值.ToString();

        return 每级 + desc + $"<color=#2B7C1C>+{数值}{后缀}</color>";
    }

    public static string Get技能info(HeroType heroType,技能Type 技能Type)
    {
        string desc = 技能infoDic.TryGetValue(技能Type, out var d) ? d : string.Empty;

        // 在该英雄的技能树配置中找到对应技能Type的节点，取其每级加成值count
        float 每级数值 = 0f;
        bool 找到 = false;
        if (技能Type != 技能Type.None &&
            英雄技能树Dic.TryGetValue(heroType, out var 配置表) && 配置表 != null)
        {
            foreach (var 行 in 配置表)
            {
                if (行 == null) continue;
                foreach (var item in 行)
                {
                    if (item != null && item.技能Type == 技能Type)
                    {
                        每级数值 = item.count;
                        找到 = true;
                        break;
                    }
                }
                if (找到) break;
            }
        }

        if (!找到) return "每级" + desc;

        // 后缀：0=带S（秒），1=不带，2=带%
        string 后缀 = 技能后缀(技能Type) switch
        {
            0 => "S",
            2 => "%",
            _ => string.Empty,
        };

        string 数值 = 每级数值 == Mathf.Floor(每级数值)
            ? ((int)每级数值).ToString()
            : 每级数值.ToString();

        return "每级" + desc + $"<color=#2B7C1C>+{数值}{后缀}</color>";
    }
    //0是带S,1是啥也不带,2是带%
    public static int 技能后缀(技能Type 技能Type)
    {
        if (技能Type == 技能Type.琼霄控制时长 || 技能Type == 技能Type.女娲持续时间 || 技能Type == 技能Type.元始下场时间 || 技能Type == 技能Type.冰冻时间
            || 技能Type == 技能Type.易电状态时间)
        {
            return 0;
        }
        if (技能Type == 技能Type.击退距离  || 技能Type == 技能Type.孙悟空挥棒次数  ||
            技能Type == 技能Type.元始火种个数  || 技能Type == 技能Type.无极天火数量 ||
            技能Type == 技能Type.混沌开天拳出拳数量增加 || 技能Type == 技能Type.射手分裂 ||
            技能Type == 技能Type.射手穿透 || 技能Type == 技能Type.火焰灼烧最大层数   ||
            技能Type == 技能Type.黑暗印记减少引爆层数 ||
            技能Type == 技能Type.黑暗印记增加引爆层数 || 技能Type == 技能Type.哪吒神通数量 || 技能Type == 技能Type.碧霄神通数量 ||
            技能Type == 技能Type.羲和神通数量)
        {
            return 1;
        }
        return 2;
    }
    
     public static Dictionary<技能Type, string> 技能infoDic = new Dictionary<技能Type, string>()
{
    { 技能Type.None, "无" },

    //星级
    { 技能Type.英雄伤害, "英雄伤害" },
    { 技能Type.技能冷却缩减, "技能冷却缩减" },
    { 技能Type.击退距离, "龟丞相击退距离" },
    { 技能Type.效果范围, "效果范围" },
    { 技能Type.瑶池减速效果, "瑶池仙女技能减速效果" },
    { 技能Type.瑶池持续时间, "瑶池仙女技能持续时间" },
    { 技能Type.龟丞相减速, "龟丞相减速效果" },

    { 技能Type.妲己效果, "妲己效果" },
    { 技能Type.妲己持续时间, "妲己持续时间" },
    { 技能Type.孙悟空挥棒次数, "孙悟空挥棒次数" },
    { 技能Type.琼霄控制时长, "琼霄控制时长" },

    { 技能Type.女娲效果, "女娲技能效果" },
    { 技能Type.女娲持续时间, "女娲技能持续时间" },

    { 技能Type.元始火种个数, "元始火种个数" },
    { 技能Type.火种旋转速度, "原始火种旋转速度" },
    { 技能Type.元始下场时间, "元始下场时间" },
    { 技能Type.玄冰风弹道速度减少, "玄冰风弹道速度减少" },
    { 技能Type.玄冰风每秒增长速度增加, "玄冰风每秒增长速度增加" },
    { 技能Type.无极天火数量, "无极天火数量" },
    { 技能Type.混沌开天拳出拳数量增加, "混沌开天拳出拳数量增加" },

    //神通
    { 技能Type.神通冷却时间, "神通冷却时间" },
    { 技能Type.神通伤害1, "神通伤害" },
    { 技能Type.神通伤害2, "神通伤害" },
    { 技能Type.神通能量, "神通能量消耗减少" },

    //辅助
    { 技能Type.被辅助英雄伤害, "被辅助英雄伤害" },
    { 技能Type.被辅助英雄暴击率, "被辅助英雄暴击率" },
    { 技能Type.被辅助英雄暴击伤害, "被辅助英雄暴击伤害" },

    //新增
    { 技能Type.技能伤害1, "技能伤害" },
    { 技能Type.技能伤害2, "技能伤害" },
    { 技能Type.射手分裂, "射手分裂个数" },
    { 技能Type.射手穿透, "射手穿透个数" },

    { 技能Type.物理伤害, "物理伤害" },
    { 技能Type.雷电伤害, "雷电伤害" },
    { 技能Type.黑暗伤害, "黑暗伤害" },
    { 技能Type.火焰伤害, "火焰伤害" },
    { 技能Type.冰霜伤害, "冰霜伤害" },

    { 技能Type.火焰灼烧伤害, "火焰灼烧伤害" },
    { 技能Type.火焰灼烧时间, "火焰灼烧时间" },
    { 技能Type.火焰灼烧最大层数, "火焰灼烧最大层数" },

    { 技能Type.冰减速, "冰元素减速" },
    { 技能Type.冰概率冰冻, "冰元素冰冻概率" },
    { 技能Type.冰冻时间, "冰元素冰冻时间" },
    { 技能Type.冰冻增伤, "冰冻伤害" },

    { 技能Type.易电状态概率, "易电状态概率" },
    { 技能Type.易电状态时间, "易电状态时间" },
    { 技能Type.易电状态伤害, "易电状态伤害" },

    { 技能Type.黑暗印记储存伤害, "黑暗印记储存伤害" },
    { 技能Type.黑暗印记减少引爆层数, "黑暗印记引爆层数减少" },
    { 技能Type.黑暗印记增加引爆层数, "黑暗印记引爆层数增加" },

    { 技能Type.物理碎甲怪物百分比, "物理伤害粉碎怪物百分比护甲" },
    { 技能Type.物理碎甲领主攻击百分比, "物理伤害碎甲领主攻击力护甲" },
    { 技能Type.物理无抗性加伤害, "对无护甲怪物伤害增加" },

    { 技能Type.增加所有英雄伤害, "对所有英雄伤害" },

    { 技能Type.寻宝速度, "寻宝速度增加" },
    { 技能Type.概率紫变橙, "天品转化为宇品概率" },
    { 技能Type.概率橙变粉, "宇品转化为宙品概率" },
    { 技能Type.概率粉变红, "宙品转化为洪品概率" },
    { 技能Type.概率红变彩, "洪品转化为荒品概率" },
    { 技能Type.概率提升数量, "寻宝数量增加概率" },

    { 技能Type.暴击率, "英雄暴击率" },
    { 技能Type.暴击伤害, "英雄暴击伤害" },
    { 技能Type.普通怪增伤, "英雄普通怪增伤" },
    { 技能Type.精英怪增伤, "英雄精英怪增伤" },
    { 技能Type.首领怪增伤, "英雄首领怪增伤" },
    { 技能Type.石敢当锤子速度, "石敢当技能速度" },

    { 技能Type.被辅助英雄普通怪伤害, "被辅助英雄普通怪伤害" },
    { 技能Type.被辅助英雄精英怪伤害, "被辅助英雄精英怪伤害" },
    { 技能Type.被辅助英雄首领怪伤害, "被辅助英雄首领怪伤害" },
    { 技能Type.被辅助元素伤害, "被辅助元素伤害" },

    { 技能Type.哪吒神通数量, "八荒炎灭数量" },
    { 技能Type.碧霄神通数量, "太阴冰轮阵数量" },
    { 技能Type.羲和神通数量, "九天炎符阵数量" },

    { 技能Type.被辅助英雄技能伤害, "被辅助英雄技能伤害" },
    { 技能Type.女娲神通效果, "诸天净世阵效果" },
};
    public static Dictionary<QualityType, float> 英雄最高境界Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,5},
        { QualityType.玄品 ,10},
        { QualityType.地品 ,15},
        { QualityType.天品 ,20},
        { QualityType.宇品 ,25},
        { QualityType.宙品 ,30},
        { QualityType.洪品 ,35},
        { QualityType.荒品 ,40},
    };
    public static Dictionary<QualityType, float> 增加所有英雄伤害Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,1},
        { QualityType.玄品 ,2},
        { QualityType.地品 ,3},
        { QualityType.天品 ,5},
        { QualityType.宇品 ,8},
        { QualityType.宙品 ,12},
        { QualityType.洪品 ,18},
        { QualityType.荒品 ,30},
    };
    public static 技能Type Get英雄技能Type(HeroType heroType, int 行, int 列)
    {
        // 1. 判断英雄是否存在
        if (!英雄技能树Dic.TryGetValue(heroType, out var 技能树))
        {
            return 技能Type.None;
        }

        // 2. 判断列是否越界
        if (列 < 0 || 列 > 8)
        {
            return 技能Type.None;
        }

        var 当前行 = 技能树[行-1];
        

        // 4. 返回对应技能节点的技能Type
        return 当前行[列-1].技能Type;
    }
    public static Dictionary<HeroType, List<List<英雄技能item>>> 英雄技能树Dic = new Dictionary<HeroType, List<List<英雄技能item>>>()
    {
        {
            HeroType.丹童,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.黄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        {
            HeroType.河伯,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        {
            HeroType.土地,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.击退距离, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.黑暗伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.黄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        {
            HeroType.瑶池仙女,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.瑶池减速效果, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.瑶池持续时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.黄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
        
        {
            HeroType.石敢当,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.石敢当锤子速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.物理伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲怪物百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
        
        {
            HeroType.龟丞相,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.龟丞相减速, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰减速, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
        {
            HeroType.玄女,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.雷电伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态概率, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
        
        {
            HeroType.太白金星,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.雷电伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态概率, 是否有前置 = true, 最大等级 = 10, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.玄品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
        
        {
            HeroType.多闻天王,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 2, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.黑暗伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记减少引爆层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
         {
            HeroType.广目天王,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.黑暗伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记减少引爆层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
         
         
          {
            HeroType.雷震子,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 2, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.雷电伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态概率, 是否有前置 = true, 最大等级 = 10, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
          
          
          
           {
            HeroType.月老,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 2, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.地品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 2, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
           
           
           {
            HeroType.嫦娥,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.雷电伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态概率, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           {
            HeroType.杨戬,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.雷电伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态概率, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.易电状态伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.妲己,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄暴击率, 是否有前置 = true, 最大等级 = 3, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄普通怪伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.妲己效果, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.妲己持续时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = false, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.牛魔王,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.物理伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲怪物百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲领主攻击百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.天品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           {
            HeroType.孙悟空,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.孙悟空挥棒次数, 是否有前置 = false, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.物理伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲怪物百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲领主攻击百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           {
            HeroType.哪吒,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.哪吒神通数量, 是否有前置 = false, 最大等级 = 3, count = 1 },

                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 4 },                   
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           
           {
            HeroType.碧霄,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.碧霄神通数量, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰减速, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰概率冰冻, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻时间, 是否有前置 = true, 最大等级 = 3, count = 0.3f },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.琼霄,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.琼霄控制时长, 是否有前置 = false, 最大等级 = 3, count = 0.3f },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.黑暗伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记减少引爆层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记增加引爆层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宇品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           {
            HeroType.羲和,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.羲和神通数量, 是否有前置 = true, 最大等级 = 2, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.常羲,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰减速, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰概率冰冻, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻时间, 是否有前置 = true, 最大等级 = 3, count = 0.3f },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           
           {
            HeroType.后羿,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 4, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.射手分裂, 是否有前置 = false, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.物理伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲怪物百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲领主攻击百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           
           
           {
            HeroType.云霄,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.效果范围, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰减速, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰概率冰冻, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻时间, 是否有前置 = true, 最大等级 = 3, count = 0.3f },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.宙品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           {
            HeroType.女娲,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄暴击率, 是否有前置 = true, 最大等级 = 3, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄普通怪伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄精英怪伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄首领怪伤害, 是否有前置 = true, 最大等级 = 3, count = 6 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助英雄技能伤害, 是否有前置 = true, 最大等级 = 3, count = 8 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.女娲持续时间, 是否有前置 = false, 最大等级 = 3, count = 0.5f },
                    new 英雄技能item() { 技能Type = 技能Type.女娲效果, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.女娲神通效果, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.被辅助元素伤害, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
        
           
           
           
           {
            HeroType.元始,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害1, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.元始火种个数, 是否有前置 = false, 最大等级 = 3, count = 1f },
                    new 英雄技能item() { 技能Type = 技能Type.火种旋转速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.元始下场时间, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.通天,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害1, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.射手穿透, 是否有前置 = false, 最大等级 = 5, count = 1f },
                    new 英雄技能item() { 技能Type = 技能Type.射手分裂, 是否有前置 = true, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.黑暗伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记减少引爆层数, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记增加引爆层数, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记储存伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记减少引爆层数, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.黑暗印记增加引爆层数, 是否有前置 = false, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           
           {
            HeroType.老子,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害1, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.玄冰风弹道速度减少, 是否有前置 = true, 最大等级 = 3, count = 5f },
                    new 英雄技能item() { 技能Type = 技能Type.玄冰风每秒增长速度增加, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.冰霜伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰减速, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰概率冰冻, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻时间, 是否有前置 = true, 最大等级 = 3, count = 0.3f },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.冰冻增伤, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.洪品] },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.None, 是否有前置 = true, 最大等级 = 1, count = 8 },
                },
            }
        },
           
           
           
           
           {
            HeroType.鸿钧,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害1, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害1, 是否有前置 = true, 最大等级 = 5, count = 5 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.无极天火数量, 是否有前置 = true, 最大等级 = 1, count = 1f },
                    new 英雄技能item() { 技能Type = 技能Type.无极天火数量, 是否有前置 = true, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.无极天火数量, 是否有前置 = true, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.火焰伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧时间, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧伤害, 是否有前置 = true, 最大等级 = 5, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.火焰灼烧最大层数, 是否有前置 = true, 最大等级 = 3, count = 1 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率红变彩, 是否有前置 = true, 最大等级 = 5, count = 1 },
                },
            }
        },
           
           
           
           
           {
            HeroType.盘古,
            new List<List<英雄技能item>>()
            {
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击率, 是否有前置 = true, 最大等级 = 3, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.暴击伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.普通怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.精英怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.首领怪增伤, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.技能伤害1, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害1, 是否有前置 = true, 最大等级 = 5, count = 5 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.技能冷却缩减, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.混沌开天拳出拳数量增加, 是否有前置 = true, 最大等级 = 1, count = 1f },
                    new 英雄技能item() { 技能Type = 技能Type.混沌开天拳出拳数量增加, 是否有前置 = true, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.混沌开天拳出拳数量增加, 是否有前置 = true, 最大等级 = 1, count = 1 },
                    new 英雄技能item() { 技能Type = 技能Type.神通冷却时间, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通能量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.神通伤害2, 是否有前置 = true, 最大等级 = 5, count = 5 },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.物理伤害, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲怪物百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理碎甲领主攻击百分比, 是否有前置 = true, 最大等级 = 3, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                    new 英雄技能item() { 技能Type = 技能Type.物理无抗性加伤害, 是否有前置 = true, 最大等级 = 3, count = 10 },
                },
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = false, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                    new 英雄技能item() { 技能Type = 技能Type.增加所有英雄伤害, 是否有前置 = true, 最大等级 = 5, count = 增加所有英雄伤害Dic[QualityType.荒品] },
                },
                
                new List<英雄技能item>()
                {
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = false, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率紫变橙, 是否有前置 = true, 最大等级 = 5, count = 4 },
                    new 英雄技能item() { 技能Type = 技能Type.概率橙变粉, 是否有前置 = true, 最大等级 = 5, count = 3 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率粉变红, 是否有前置 = true, 最大等级 = 5, count = 2 },
                    new 英雄技能item() { 技能Type = 技能Type.寻宝速度, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率提升数量, 是否有前置 = true, 最大等级 = 5, count = 5 },
                    new 英雄技能item() { 技能Type = 技能Type.概率红变彩, 是否有前置 = true, 最大等级 = 5, count = 1 },
                },
            }
        },
    };
    private static readonly Dictionary<英雄境界Type, 语言Key> 英雄境界名多语言原文 = new Dictionary<英雄境界Type, 语言Key>()
    {
        { 英雄境界Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 英雄境界Type.寻道, new 语言Key(){ 简体中文="寻道", 繁体中文="尋道", 英文="Seeking Dao", 日文="求道", 韩文="도 탐구", 泰文="แสวงหาเต๋า" } },
        { 英雄境界Type.悟道, new 语言Key(){ 简体中文="悟道", 繁体中文="悟道", 英文="Enlightened", 日文="悟道", 韩文="오도", 泰文="ตรัสรู้เต๋า" } },
        { 英雄境界Type.入道, new 语言Key(){ 简体中文="入道", 繁体中文="入道", 英文="Entering Dao", 日文="入道", 韩文="입도", 泰文="ก้าวสู่เต๋า" } },
        { 英雄境界Type.证道, new 语言Key(){ 简体中文="证道", 繁体中文="證道", 英文="Proving Dao", 日文="証道", 韩文="증도", 泰文="ยืนยันเต๋า" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<英雄境界Type, string>> 多语言英雄境界名缓存
        = new Dictionary<语言Type, Dictionary<英雄境界Type, string>>();

    /// <summary>英雄境界名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<英雄境界Type, string> 多语言英雄境界名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 英雄境界名Dic;
            if (!多语言英雄境界名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<英雄境界Type, string>();
                foreach (var kv in 英雄境界名Dic)
                    dict[kv.Key] = 英雄境界名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言技能(key) : kv.Value;
                多语言英雄境界名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<英雄境界Type, string> 英雄境界名Dic = new Dictionary<英雄境界Type, string>()
    {
        { 英雄境界Type.None, "" },
        { 英雄境界Type.寻道, "寻道" },
        { 英雄境界Type.悟道, "悟道" },
        { 英雄境界Type.入道, "入道" },
        { 英雄境界Type.证道, "证道" },
    };

    public static string Get多语言英雄境界String(英雄境界Type type)
    {
        return 多语言英雄境界名Dic.TryGetValue(type, out var name) ? name : "";
    }

    public static string Get英雄境界String(英雄境界Type type)
    {
        switch (type)
        {
            case 英雄境界Type.入道:
                return "入道";
            case 英雄境界Type.悟道:
                return "悟道";
            case 英雄境界Type.证道:
                return "证道";
            case 英雄境界Type.寻道:
                return "寻道";
        }

        return "";
    }
    
    public static 英雄境界Type Get英雄境界Type(int count)
    {
        if (count <= 10)
        {
            return 英雄境界Type.寻道;
        }else if (count <= 20)
        {
            return 英雄境界Type.悟道;
        }else if (count <= 30)
        {
            return 英雄境界Type.入道;
        }else if (count <= 40)
        {
            return 英雄境界Type.证道;
        }
        return 英雄境界Type.None;
    }
    
    
    public static 技能树属性 Get英雄技能树属性(HeroType heroType)
{
    技能树属性 属性 = new 技能树属性();
    // 老存档或未配置的英雄直接返回全 0 属性
    if (!PlayerData.S.英雄技能树Dic.TryGetValue(heroType, out var 等级表) || 等级表 == null) return 属性;
    if (!英雄技能树Config.英雄技能树Dic.TryGetValue(heroType, out var 配置表) || 配置表 == null) return 属性;

    // 遍历 5 行 × 8 列，按 技能Type 把 count×当前等级 累加到对应字段
    // 注意：技能伤害1/2、神通伤害1/2 都累加到 技能伤害/神通伤害（按需求"1和2的总和"）
    int 行数 = Math.Min(等级表.Count, 配置表.Count);
    for (int i = 0; i < 行数; i++)
    {
        if (等级表[i] == null || 配置表[i] == null) continue;
        int 列数 = Math.Min(等级表[i].Count, 配置表[i].Count);
        for (int j = 0; j < 列数; j++)
        {
            int 当前等级 = 等级表[i][j];
            if (当前等级 <= 0) continue;
            var item = 配置表[i][j];
            if (item == null || item.技能Type == 技能Type.None) continue;
            float 加成 = item.count * 当前等级;
            switch (item.技能Type)
            {
                case 技能Type.英雄伤害: 属性.英雄伤害 += 加成; break;
                case 技能Type.技能冷却缩减: 属性.技能冷却缩减 += 加成; break;
                case 技能Type.击退距离: 属性.击退距离 += 加成; break;
                case 技能Type.效果范围: 属性.效果范围 += 加成; break;
                case 技能Type.瑶池减速效果: 属性.瑶池减速效果 += 加成; break;
                case 技能Type.瑶池持续时间: 属性.瑶池持续时间 += 加成; break;
                case 技能Type.龟丞相减速: 属性.龟丞相减速 += 加成; break;
                case 技能Type.妲己效果: 属性.妲己效果 += 加成; break;
                case 技能Type.妲己持续时间: 属性.妲己持续时间 += 加成; break;
                case 技能Type.孙悟空挥棒次数: 属性.孙悟空挥棒次数 += 加成; break;
                case 技能Type.琼霄控制时长: 属性.琼霄控制时长 += 加成; break;
                case 技能Type.女娲效果: 属性.女娲效果 += 加成; break;
                case 技能Type.女娲持续时间: 属性.女娲持续时间 += 加成; break;
                case 技能Type.元始火种个数: 属性.元始火种个数 += 加成; break;
                case 技能Type.火种旋转速度: 属性.火种旋转速度 += 加成; break;
                case 技能Type.元始下场时间: 属性.元始下场时间 += 加成; break;
                case 技能Type.玄冰风弹道速度减少: 属性.玄冰风弹道速度减少 += 加成; break;
                case 技能Type.玄冰风每秒增长速度增加: 属性.玄冰风每秒增长速度增加 += 加成; break;
                case 技能Type.无极天火数量: 属性.无极天火数量 += 加成; break;
                case 技能Type.混沌开天拳出拳数量增加: 属性.混沌开天拳出拳数量增加 += 加成; break;
                case 技能Type.神通冷却时间: 属性.神通冷却时间 += 加成; break;
                case 技能Type.神通伤害1: 属性.神通伤害 += 加成; break;
                case 技能Type.神通伤害2: 属性.神通伤害 += 加成; break;
                case 技能Type.神通能量: 属性.神通能量 += 加成; break;
                case 技能Type.被辅助英雄伤害: 属性.被辅助英雄伤害 += 加成; break;
                case 技能Type.被辅助英雄暴击率: 属性.被辅助英雄暴击率 += 加成; break;
                case 技能Type.被辅助英雄暴击伤害: 属性.被辅助英雄暴击伤害 += 加成; break;
                case 技能Type.技能伤害1: 属性.技能伤害 += 加成; break;
                case 技能Type.技能伤害2: 属性.技能伤害 += 加成; break;
                case 技能Type.射手分裂: 属性.射手分裂 += 加成; break;
                case 技能Type.射手穿透: 属性.射手穿透 += 加成; break;
                case 技能Type.物理伤害: 属性.物理伤害 += 加成; break;
                case 技能Type.雷电伤害: 属性.雷电伤害 += 加成; break;
                case 技能Type.黑暗伤害: 属性.黑暗伤害 += 加成; break;
                case 技能Type.火焰伤害: 属性.火焰伤害 += 加成; break;
                case 技能Type.冰霜伤害: 属性.冰霜伤害 += 加成; break;
                case 技能Type.火焰灼烧伤害: 属性.火焰灼烧伤害 += 加成; break;
                case 技能Type.火焰灼烧时间: 属性.火焰灼烧时间 += 加成; break;
                case 技能Type.火焰灼烧最大层数: 属性.火焰灼烧最大层数 += 加成; break;
                case 技能Type.冰减速: 属性.冰减速 += 加成; break;
                case 技能Type.冰概率冰冻: 属性.冰概率冰冻 += 加成; break;
                case 技能Type.冰冻时间: 属性.冰冻时间 += 加成; break;
                case 技能Type.冰冻增伤: 属性.冰冻增伤 += 加成; break;
                case 技能Type.易电状态概率: 属性.易电状态概率 += 加成; break;
                case 技能Type.易电状态时间: 属性.易电状态时间 += 加成; break;
                case 技能Type.易电状态伤害: 属性.易电状态伤害 += 加成; break;
                case 技能Type.黑暗印记储存伤害: 属性.黑暗印记储存伤害 += 加成; break;
                case 技能Type.黑暗印记减少引爆层数: 属性.黑暗印记减少引爆层数 += 加成; break;
                case 技能Type.黑暗印记增加引爆层数: 属性.黑暗印记增加引爆层数 += 加成; break;
                case 技能Type.物理碎甲怪物百分比: 属性.物理碎甲怪物百分比 += 加成; break;
                case 技能Type.物理碎甲领主攻击百分比: 属性.物理碎甲领主攻击百分比 += 加成; break;
                case 技能Type.物理无抗性加伤害: 属性.物理无抗性加伤害 += 加成; break;
                case 技能Type.增加所有英雄伤害: 属性.增加所有英雄伤害 += 加成; break;
                case 技能Type.寻宝速度: 属性.寻宝速度 += 加成; break;
                case 技能Type.概率紫变橙: 属性.概率紫变橙 += 加成; break;
                case 技能Type.概率橙变粉: 属性.概率橙变粉 += 加成; break;
                case 技能Type.概率粉变红: 属性.概率粉变红 += 加成; break;
                case 技能Type.概率红变彩: 属性.概率红变彩 += 加成; break;
                case 技能Type.概率提升数量: 属性.概率提升数量 += 加成; break;
                case 技能Type.暴击率: 属性.暴击率 += 加成; break;
                case 技能Type.暴击伤害: 属性.暴击伤害 += 加成; break;
                case 技能Type.普通怪增伤: 属性.普通怪增伤 += 加成; break;
                case 技能Type.精英怪增伤: 属性.精英怪增伤 += 加成; break;
                case 技能Type.首领怪增伤: 属性.首领怪增伤 += 加成; break;
                case 技能Type.石敢当锤子速度: 属性.石敢当锤子速度 += 加成; break;
                case 技能Type.被辅助英雄普通怪伤害: 属性.被辅助英雄普通怪伤害 += 加成; break;
                case 技能Type.被辅助英雄精英怪伤害: 属性.被辅助英雄精英怪伤害 += 加成; break;
                case 技能Type.被辅助英雄首领怪伤害: 属性.被辅助英雄首领怪伤害 += 加成; break;
                case 技能Type.被辅助元素伤害: 属性.被辅助元素伤害 += 加成; break;
                case 技能Type.哪吒神通数量: 属性.哪吒神通数量 += 加成; break;
                case 技能Type.碧霄神通数量: 属性.碧霄神通数量 += 加成; break;
                case 技能Type.羲和神通数量: 属性.羲和神通数量 += 加成; break;
                case 技能Type.被辅助英雄技能伤害: 属性.被辅助英雄技能伤害 += 加成; break;
                case 技能Type.女娲神通效果: 属性.女娲神通效果 += 加成; break;
            }
        }
    }
    return 属性;
}
}
