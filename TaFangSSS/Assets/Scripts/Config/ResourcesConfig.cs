using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class ResourcesConfig : MonoBehaviour
{
	public static Sprite 词条标签白;
	public static Sprite 词条标签绿;
	public static Sprite 词条标签蓝;
	public static Sprite 词条标签紫;
	public static Sprite 词条标签橙;
	public static Sprite 词条标签粉;
	public static Sprite 词条标签红;
	public static Sprite 词条标签彩;

	
	public static Sprite 主线任务;
	public static Sprite 支线任务;
	
	public static Sprite 灵矿场锁;
	public static Sprite 灵矿场解锁;


	public static Sprite 破限按钮亮;
	public static Sprite 破限按钮暗;

	// 储物袋 V12 新美术：突破卡底 / 灵果品质框 / 破限境界条（下标为 QualityType）
	public static Sprite[] 突破卡底列表 = new Sprite[9];
	public static Sprite[] 灵果品质框列表 = new Sprite[9];
	public static Sprite[] 突破按钮底列表 = new Sprite[9];
	public static Sprite 破限境界条亮;
	public static Sprite 破限境界条暗;

	
	public static Sprite 灵矿场招募卡片白;
	public static Sprite 灵矿场招募卡片蓝;
	public static Sprite 灵矿场招募卡片橙;
	public static Sprite 灵矿场招募卡片红;
	public static Sprite 灵矿场招募卡片彩;
	public static Sprite 灵矿场名册条目白;
	public static Sprite 灵矿场名册条目蓝;
	public static Sprite 灵矿场名册条目橙;
	public static Sprite 灵矿场名册条目红;
	public static Sprite 灵矿场名册条目彩;
	public static Sprite 灵矿场装备格白;
	public static Sprite 灵矿场装备格蓝;
	public static Sprite 灵矿场装备格橙;
	public static Sprite 灵矿场装备格红;
	public static Sprite 灵矿场装备格彩;
	public static Sprite 灵矿场装备格空;
	public static Sprite 灵矿场物品底框白;
	public static Sprite 灵矿场物品底框蓝;
	public static Sprite 灵矿场物品底框橙;
	public static Sprite 灵矿场物品底框红;
	public static Sprite 灵矿场物品底框彩;
	public static Sprite 灵矿场物品品质图框白;
	public static Sprite 灵矿场物品品质图框蓝;
	public static Sprite 灵矿场物品品质图框橙;
	public static Sprite 灵矿场物品品质图框红;
	public static Sprite 灵矿场物品品质图框彩;
	public static Sprite 灵矿场物品名称条白;
	public static Sprite 灵矿场物品名称条蓝;
	public static Sprite 灵矿场物品名称条橙;
	public static Sprite 灵矿场物品名称条红;
	public static Sprite 灵矿场物品名称条彩;
	public static Sprite 灵矿场宝物品质底白;
	public static Sprite 灵矿场宝物品质底蓝;
	public static Sprite 灵矿场宝物品质底橙;
	public static Sprite 灵矿场宝物品质底红;
	public static Sprite 灵矿场宝物品质底彩;
	public static Sprite 灵矿场宝物品质角标白;
	public static Sprite 灵矿场宝物品质角标蓝;
	public static Sprite 灵矿场宝物品质角标橙;
	public static Sprite 灵矿场宝物品质角标红;
	public static Sprite 灵矿场宝物品质角标彩;
	public static Sprite 灵矿场宝物佩戴圆托白;
	public static Sprite 灵矿场宝物佩戴圆托蓝;
	public static Sprite 灵矿场宝物佩戴圆托橙;
	public static Sprite 灵矿场宝物佩戴圆托红;
	public static Sprite 灵矿场宝物佩戴圆托彩;
	public static Sprite 灵矿场宝物等级牌白;
	public static Sprite 灵矿场宝物等级牌蓝;
	public static Sprite 灵矿场宝物等级牌橙;
	public static Sprite 灵矿场宝物等级牌红;
	public static Sprite 灵矿场宝物等级牌彩;
	public static Sprite 灵矿场宝物品质底选中白;
	public static Sprite 灵矿场宝物品质底选中蓝;
	public static Sprite 灵矿场宝物品质底选中橙;
	public static Sprite 灵矿场宝物品质底选中红;
	public static Sprite 灵矿场宝物品质底选中彩;
	public static Sprite 灵矿场宝物详情圆托白;
	public static Sprite 灵矿场宝物详情圆托蓝;
	public static Sprite 灵矿场宝物详情圆托橙;
	public static Sprite 灵矿场宝物详情圆托红;
	public static Sprite 灵矿场宝物详情圆托彩;
	public static Sprite 灵矿场宝物详情品级签白;
	public static Sprite 灵矿场宝物详情品级签蓝;
	public static Sprite 灵矿场宝物详情品级签橙;
	public static Sprite 灵矿场宝物详情品级签红;
	public static Sprite 灵矿场宝物详情品级签彩;

	// 英雄详情 V06 英雄列表八品框：下标为 QualityType（1=黄品 … 8=荒品）
	public static Sprite[] 英雄列表行框常态 = new Sprite[9];
	public static Sprite[] 英雄列表行框选中 = new Sprite[9];

	public static Sprite[] 矿工装备稿子;
	public static Sprite[] 矿工装备衣服;
	public static Sprite[] 矿工装备护手;
	public static Sprite[] 矿工装备罗盘;

	public static Sprite 灵矿场页签灵矿;
	public static Sprite 灵矿场页签装备;
	public static Sprite 灵矿场页签宝箱;
	public static Sprite 灵矿场页签宝物;
	public static Sprite 灵矿场悬停;
	public static Sprite 灵矿场按下;
	public static Sprite 灵矿场勾选框亮;
	public static Sprite 灵矿场勾选框暗;
	public static Sprite 灵矿场分解复选行亮;
	public static Sprite 灵矿场分解复选行暗;
	public static Sprite 灵矿场分解勾选框亮;
	public static Sprite 灵矿场分解勾选框暗;
	public static Sprite 灵矿场洗炼锁定底;
	public static Sprite 灵矿场洗炼未锁定底;
	public static Sprite 灵矿场开关亮;
	public static Sprite 灵矿场开关暗;
	public static Sprite 灵矿场阶位亮;
	public static Sprite 灵矿场阶位暗;
	public static Sprite 灵矿场词条签;
	public static Sprite 灵矿场删除亮;
	public static Sprite 灵矿场删除暗;

	public static Dictionary<矿工类型, Sprite[,]> 矿工头像SpriteCache = new Dictionary<矿工类型, Sprite[,]>();
	public static Dictionary<矿工类型, Sprite[,]> 矿工立绘SpriteCache = new Dictionary<矿工类型, Sprite[,]>();
	private static readonly QualityType[] 矿工品质Types = { QualityType.黄品, QualityType.地品, QualityType.宇品, QualityType.洪品, QualityType.荒品 };
	private static readonly string[] 矿工品质后缀 = { "白", "蓝", "橙", "红", "彩" };

	public static Sprite 锻造石;
	public static Sprite 职业经验;
	public static Sprite 法器精华;
	public static Sprite 矿工精华;
	public static Sprite 矿工精魄;

	
	public static Sprite 通用法器材料1;
	public static Sprite 通用法器材料2;
	public static Sprite 通用法器材料3;
	public static Sprite 通用法器材料4;
	public static Sprite 通用法器材料5;
	public static Sprite 通用法器材料6;
	public static Sprite 通用法器材料7;
	public static Sprite 通用法器材料8;
	public static Sprite 通用法器材料9;
	public static Sprite 通用法器材料10;
	public static Sprite 通用法器材料11;
	public static Sprite 通用法器材料12;
	public static Sprite 通用法器材料13;
	public static Sprite 通用法器材料14;
	public static Sprite 通用法器材料15;
	public static Sprite 通用法器材料16;
	
	public static Sprite 通用仙石1;
	public static Sprite 通用仙石2;
	public static Sprite 通用仙石3;
	public static Sprite 通用仙石4;
	public static Sprite 通用仙石5;
	public static Sprite 通用仙石6;
	public static Sprite 通用仙石7;
	public static Sprite 通用仙石8;
	public static Sprite 通用仙石9;
	public static Sprite 通用仙石10;
	public static Sprite 通用仙石11;
	public static Sprite 通用仙石12;
	public static Sprite 通用仙石13;
	public static Sprite 通用仙石14;
	public static Sprite 通用仙石15;
	public static Sprite 通用仙石16;


	public static Sprite 须弥气运;
	public static Sprite 娲皇气运;
	public static Sprite 八景气运;
	public static Sprite 玉虚气运;
	public static Sprite 碧游气运;
	
	public static Sprite 须弥陨圣晶;
	public static Sprite 娲皇陨圣晶;
	public static Sprite 八景陨圣晶;
	public static Sprite 玉虚陨圣晶;
	public static Sprite 碧游陨圣晶;


	
	public static Sprite 须弥通神玉1;
	public static Sprite 须弥通神玉2;
	public static Sprite 须弥通神玉3;
	public static Sprite 须弥通神玉4;
	
	public static Sprite 娲皇通神玉1;
	public static Sprite 娲皇通神玉2;
	public static Sprite 娲皇通神玉3;
	public static Sprite 娲皇通神玉4;
	
	public static Sprite 八景通神玉1;
	public static Sprite 八景通神玉2;
	public static Sprite 八景通神玉3;
	public static Sprite 八景通神玉4;
	    
	public static Sprite 玉虚通神玉1;
	public static Sprite 玉虚通神玉2;
	public static Sprite 玉虚通神玉3;
	public static Sprite 玉虚通神玉4;
	    
	public static Sprite 碧游通神玉1;
	public static Sprite 碧游通神玉2;
	public static Sprite 碧游通神玉3;
	public static Sprite 碧游通神玉4;
	
	public static Sprite 须弥五色石1;
	public static Sprite 须弥五色石2;
	public static Sprite 须弥五色石3;
	public static Sprite 须弥五色石4;
	
	public static Sprite 娲皇五色石1;
	public static Sprite 娲皇五色石2;
	public static Sprite 娲皇五色石3;
	public static Sprite 娲皇五色石4;
	
	public static Sprite 八景五色石1;
	public static Sprite 八景五色石2;
	public static Sprite 八景五色石3;
	public static Sprite 八景五色石4;
	
	public static Sprite 玉虚五色石1;
	public static Sprite 玉虚五色石2;
	public static Sprite 玉虚五色石3;
	public static Sprite 玉虚五色石4;
	
	public static Sprite 碧游五色石1;
	public static Sprite 碧游五色石2;
	public static Sprite 碧游五色石3;
	public static Sprite 碧游五色石4;
	
	public static Sprite 须弥洞玄石1;
	public static Sprite 须弥洞玄石2;
	public static Sprite 须弥洞玄石3;
	public static Sprite 须弥洞玄石4;
	
	public static Sprite 娲皇洞玄石1;
	public static Sprite 娲皇洞玄石2;
	public static Sprite 娲皇洞玄石3;
	public static Sprite 娲皇洞玄石4;
	
	public static Sprite 八景洞玄石1;
	public static Sprite 八景洞玄石2;
	public static Sprite 八景洞玄石3;
	public static Sprite 八景洞玄石4;
	
	public static Sprite 玉虚洞玄石1;
	public static Sprite 玉虚洞玄石2;
	public static Sprite 玉虚洞玄石3;
	public static Sprite 玉虚洞玄石4;
	
	public static Sprite 碧游洞玄石1;
	public static Sprite 碧游洞玄石2;
	public static Sprite 碧游洞玄石3;
	public static Sprite 碧游洞玄石4;
	
	public static Sprite 须弥崩天印1;
	public static Sprite 须弥崩天印2;
	public static Sprite 须弥崩天印3;
	public static Sprite 须弥崩天印4;
	
	public static Sprite 娲皇崩天印1;
	public static Sprite 娲皇崩天印2;
	public static Sprite 娲皇崩天印3;
	public static Sprite 娲皇崩天印4;
	
	public static Sprite 八景崩天印1;
	public static Sprite 八景崩天印2;
	public static Sprite 八景崩天印3;
	public static Sprite 八景崩天印4;
	
	public static Sprite 玉虚崩天印1;
	public static Sprite 玉虚崩天印2;
	public static Sprite 玉虚崩天印3;
	public static Sprite 玉虚崩天印4;
	
	public static Sprite 碧游崩天印1;
	public static Sprite 碧游崩天印2;
	public static Sprite 碧游崩天印3;
	public static Sprite 碧游崩天印4;
	
	public static Sprite 须弥寂灭轮1;
	public static Sprite 须弥寂灭轮2;
	public static Sprite 须弥寂灭轮3;
	public static Sprite 须弥寂灭轮4;
	
	public static Sprite 娲皇寂灭轮1;
	public static Sprite 娲皇寂灭轮2;
	public static Sprite 娲皇寂灭轮3;
	public static Sprite 娲皇寂灭轮4;
	
	public static Sprite 八景寂灭轮1;
	public static Sprite 八景寂灭轮2;
	public static Sprite 八景寂灭轮3;
	public static Sprite 八景寂灭轮4;
	
	public static Sprite 玉虚寂灭轮1;
	public static Sprite 玉虚寂灭轮2;
	public static Sprite 玉虚寂灭轮3;
	public static Sprite 玉虚寂灭轮4;
	
	public static Sprite 碧游寂灭轮1;
	public static Sprite 碧游寂灭轮2;
	public static Sprite 碧游寂灭轮3;
	public static Sprite 碧游寂灭轮4;
	
	public static Sprite 须弥福缘石1;
	public static Sprite 须弥福缘石2;
	public static Sprite 须弥福缘石3;
	public static Sprite 须弥福缘石4;
	
	public static Sprite 娲皇福缘石1;
	public static Sprite 娲皇福缘石2;
	public static Sprite 娲皇福缘石3;
	public static Sprite 娲皇福缘石4;
	
	public static Sprite 八景福缘石1;
	public static Sprite 八景福缘石2;
	public static Sprite 八景福缘石3;
	public static Sprite 八景福缘石4;
	
	public static Sprite 玉虚福缘石1;
	public static Sprite 玉虚福缘石2;
	public static Sprite 玉虚福缘石3;
	public static Sprite 玉虚福缘石4;
	
	public static Sprite 碧游福缘石1;
	public static Sprite 碧游福缘石2;
	public static Sprite 碧游福缘石3;
	public static Sprite 碧游福缘石4;
	
	public static Sprite 须弥造化根1;
	public static Sprite 须弥造化根2;
	public static Sprite 须弥造化根3;
	public static Sprite 须弥造化根4;
	
	public static Sprite 娲皇造化根1;
	public static Sprite 娲皇造化根2;
	public static Sprite 娲皇造化根3;
	public static Sprite 娲皇造化根4;
	
	public static Sprite 八景造化根1;
	public static Sprite 八景造化根2;
	public static Sprite 八景造化根3;
	public static Sprite 八景造化根4;
	
	public static Sprite 玉虚造化根1;
	public static Sprite 玉虚造化根2;
	public static Sprite 玉虚造化根3;
	public static Sprite 玉虚造化根4;
	
	public static Sprite 碧游造化根1;
	public static Sprite 碧游造化根2;
	public static Sprite 碧游造化根3;
	public static Sprite 碧游造化根4;
	
	public static Sprite 须弥真灵种1;
	public static Sprite 须弥真灵种2;
	public static Sprite 须弥真灵种3;
	public static Sprite 须弥真灵种4;
	
	public static Sprite 娲皇真灵种1;
	public static Sprite 娲皇真灵种2;
	public static Sprite 娲皇真灵种3;
	public static Sprite 娲皇真灵种4;
	
	public static Sprite 八景真灵种1;
	public static Sprite 八景真灵种2;
	public static Sprite 八景真灵种3;
	public static Sprite 八景真灵种4;
	
	public static Sprite 玉虚真灵种1;
	public static Sprite 玉虚真灵种2;
	public static Sprite 玉虚真灵种3;
	public static Sprite 玉虚真灵种4;
	
	public static Sprite 碧游真灵种1;
	public static Sprite 碧游真灵种2;
	public static Sprite 碧游真灵种3;
	public static Sprite 碧游真灵种4;
	
	public static Sprite 须弥转生珠1;
	public static Sprite 须弥转生珠2;
	public static Sprite 须弥转生珠3;
	public static Sprite 须弥转生珠4;
	
	public static Sprite 娲皇转生珠1;
	public static Sprite 娲皇转生珠2;
	public static Sprite 娲皇转生珠3;
	public static Sprite 娲皇转生珠4;
	
	public static Sprite 八景转生珠1;
	public static Sprite 八景转生珠2;
	public static Sprite 八景转生珠3;
	public static Sprite 八景转生珠4;
	
	public static Sprite 玉虚转生珠1;
	public static Sprite 玉虚转生珠2;
	public static Sprite 玉虚转生珠3;
	public static Sprite 玉虚转生珠4;
	
	public static Sprite 碧游转生珠1;
	public static Sprite 碧游转生珠2;
	public static Sprite 碧游转生珠3;
	public static Sprite 碧游转生珠4;
	
	
	
	
	
	public static Sprite 大道背景框蓝;
	public static Sprite 大道背景框橙;
	public static Sprite 大道背景框红;
	public static Sprite 大道背景框彩;
	
	public static Sprite 铜钱巷;
	public static Sprite 骰子坊;
	public static Sprite 聚宝斋;
	public static Sprite 千金楼;
	public static Sprite 灵石台;
	public static Sprite 风云阁;
	public static Sprite 万象庄;
	public static Sprite 天机局;
	public static Sprite 玲珑幻境;
	public static Sprite 九幽赌窟;
	public static Sprite 星河赌坊;
	public static Sprite 轮回台;
	
	public static Sprite 铜钱巷亮;
	public static Sprite 骰子坊亮;
	public static Sprite 聚宝斋亮;
	public static Sprite 千金楼亮;
	public static Sprite 灵石台亮;
	public static Sprite 风云阁亮;
	public static Sprite 万象庄亮;
	public static Sprite 天机局亮;
	public static Sprite 玲珑幻境亮;
	public static Sprite 九幽赌窟亮;
	public static Sprite 星河赌坊亮;
	public static Sprite 轮回台亮;
	
public static Sprite 青竹短匕藏品;
public static Sprite 凡铁箭簇藏品;
public static Sprite 苦竹笛藏品;
public static Sprite 桐木简册藏品;
public static Sprite 山涧石钵藏品;
public static Sprite 粗麻灵袋藏品;
public static Sprite 老藤酒瓢藏品;
public static Sprite 寒溪卵石藏品;
public static Sprite 土陶丹瓶藏品;
public static Sprite 兽皮手札藏品;
public static Sprite 凝露草藏品;
public static Sprite 青纹石佩藏品;
public static Sprite 松风笛藏品;
public static Sprite 赤铜灵镜藏品;
public static Sprite 云纹木簪藏品;
public static Sprite 灵狐尾羽藏品;
public static Sprite 清泉玉珠藏品;
public static Sprite 月华草根藏品;
public static Sprite 流霞石灯藏品;
public static Sprite 幽泉玉佩藏品;
public static Sprite 灵犀角藏品;
public static Sprite 幽溟珠藏品;
public static Sprite 九幽罗幡藏品;
public static Sprite 定风珠藏品;
public static Sprite 二十四颗定海神珠藏品;
public static Sprite 鸿蒙珠藏品;
public static Sprite 灵鹿角屑藏品;
public static Sprite 引风幡残片藏品;
public static Sprite 玄铁短戈藏品;
public static Sprite 聚灵瓦炉藏品;
public static Sprite 沧澜舟桨藏品;
public static Sprite 落霞琉璃瓶藏品;
public static Sprite 玉荷盏藏品;
public static Sprite 裂风枪藏品;
public static Sprite 碧游简册藏品;
public static Sprite 千丝缚仙索藏品;
public static Sprite 镇水神碑藏品;
public static Sprite 幽冥轮回简藏品;
public static Sprite 玄水玉璧藏品;
public static Sprite 引星盘残片藏品;
public static Sprite 青岚幡藏品;
public static Sprite 吞灵玉蝉藏品;
public static Sprite 玄岳印藏品;
public static Sprite 惊雷钺藏品;
public static Sprite 玄黄玉圭藏品;
public static Sprite 素色云界旗藏品;
public static Sprite 离地焰光旗藏品;
public static Sprite 业火红莲藏品;
public static Sprite 九叶凝芝藏品;
public static Sprite 撼山钺藏品;
public static Sprite 逐日离弓藏品;
public static Sprite 镇岳神印藏品;
public static Sprite 落宝金钱藏品;
public static Sprite 青莲宝色旗藏品;
public static Sprite 河图洛书藏品;
public static Sprite 万道之源藏品;
public static Sprite 焚天蒲团藏品;
public static Sprite 伏羲琴藏品;
public static Sprite 灭世黑莲藏品;
public static Sprite 诸天庆云藏品;
public static Sprite 六道轮回盘藏品;
public static Sprite 轮回核心藏品;
public static Sprite 无始灵枢藏品;
public static Sprite 太虚本源藏品;
public static Sprite 碧霞丹炉藏品;
public static Sprite 紫纹鼎藏品;
public static Sprite 聚灵青葫藏品;
public static Sprite 万载灵根藏品;
public static Sprite 云荒罗盘藏品;
public static Sprite 赤霞鼎藏品;
public static Sprite 焚天玄鼎藏品;
public static Sprite 碧霞仙钟藏品;
public static Sprite 混元金斗藏品;
public static Sprite 天衍盘藏品;
public static Sprite 玄天宝鉴藏品;
public static Sprite 太极图藏品;
public static Sprite 混沌钟藏品;
public static Sprite 盘古幡藏品;
public static Sprite 乾坤鼎藏品;
public static Sprite 天外混沌鼎藏品;
public static Sprite 山海图残卷藏品;
public static Sprite 流虹仙槎藏品;
public static Sprite 苍澜战鼓藏品;
public static Sprite 山河社稷图藏品;
public static Sprite 诛仙四剑藏品;
public static Sprite 七宝琉璃塔藏品;
public static Sprite 落星琉璃盏藏品;
public static Sprite 霜河玉璜藏品;
public static Sprite 金蛟剪藏品;
public static Sprite 混沌青莲藏品;
public static Sprite 开天斧藏品;
public static Sprite 墨灵古琴藏品;
public static Sprite 万灵归墟盏藏品;
public static Sprite 崆峒印藏品;
public static Sprite 量天尺藏品;
public static Sprite 灵龟玄甲藏品;
public static Sprite 逐月弓藏品;
public static Sprite 灵犀玉藏品;
public static Sprite 造化玉牒藏品;
// 新增藏品
public static Sprite 赤霞珠藏品;
public static Sprite 翠玉拂尘藏品;
public static Sprite 幽夜灯藏品;
public static Sprite 竹编鱼篓藏品;
public static Sprite 灰陶酒坛藏品;
public static Sprite 藤编提篮藏品;
public static Sprite 镇魔石碑藏品;
public static Sprite 山海玉简藏品;
public static Sprite 白石镇纸藏品;
public static Sprite 青玉卦签藏品;
public static Sprite 碧水砚台藏品;
public static Sprite 紫纹符牌藏品;
public static Sprite 老布背包藏品;
public static Sprite 玄龟小盾藏品;
public static Sprite 霜月寒镜藏品;
public static Sprite 苍龙鳞甲藏品;
public static Sprite 焚天罗盘藏品;
public static Sprite 玄冥玉壶藏品;
public static Sprite 星陨铁藏品;
public static Sprite 紫云蒲扇藏品;
public static Sprite 白玉蒲团藏品;
public static Sprite 素纱灯罩藏品;
public static Sprite 青木棋盘藏品;
public static Sprite 碧水瑶琴藏品;
public static Sprite 苍澜神鼎藏品;
public static Sprite 赤霄玉磬藏品;
public static Sprite 麻布长卷藏品;
public static Sprite 竹节令牌藏品;
public static Sprite 青藤长鞭藏品;
public static Sprite 寒潭玉尺藏品;
public static Sprite 玄天战鼓藏品;
public static Sprite 粗木长案藏品;
public static Sprite 石纹屏风藏品;
public static Sprite 素麻挂毯藏品;
public static Sprite 青竹长箫藏品;
public static Sprite 藤纹盾藏品;
public static Sprite 碧波长绫藏品;
public static Sprite 白木长匣藏品;
public static Sprite 素绢画卷藏品;
public static Sprite 青藤长索藏品;
public static Sprite 翠竹令旗藏品;
public static Sprite 木灵符牌藏品;
public static Sprite 紫檀长匣藏品;
public static Sprite 白麻长幡藏品;
public static Sprite 青木长戟藏品;
public static Sprite 藤甲披风藏品;
public static Sprite 碧海长绸藏品;
public static Sprite 寒玉长笛藏品;
public static Sprite 青墟灯藏品;
public static Sprite 紫电长鞭藏品;
public static Sprite 霞光长绫藏品;
public static Sprite 旧麻囊藏品;
public static Sprite 粗陶小盏藏品;
public static Sprite 旧木药臼杵藏品;
public static Sprite 石纹牌藏品;
public static Sprite 草编蚱笼藏品;
public static Sprite 素麻拭尘巾藏品;
public static Sprite 苔心石藏品;
public static Sprite 凝露灵芽藏品;
public static Sprite 青藤缠脉腕藏品;
public static Sprite 青木种藏品;
public static Sprite 篁风短笛藏品;
public static Sprite 山花酿蜜囊藏品;
public static Sprite 青鳞片藏品;
public static Sprite 盘根灵须藏品;
public static Sprite 寒渊听潮螺藏品;
public static Sprite 清溟珠藏品;
public static Sprite 漱月寒石藏品;
public static Sprite 玄水引灵印藏品;
public static Sprite 冰魄粒藏品;
public static Sprite 幽潭青苔藏品;
public static Sprite 碧落涵波粒藏品;
public static Sprite 凝霜珠藏品;
public static Sprite 玉髓碎屑藏品;
public static Sprite 冥纹镇魂牌藏品;
public static Sprite 幽篆囊藏品;
public static Sprite 蚀月萤粉藏品;
public static Sprite 雷髓蕴电节藏品;
public static Sprite 紫微芯藏品;
public static Sprite 玄昙幽花藏品;
public static Sprite 劫灰锁魂壶藏品;
public static Sprite 夜灯芯藏品;
public static Sprite 熔星小铃藏品;
public static Sprite 熔星焚云石藏品;
public static Sprite 烈阳烬藏品;
public static Sprite 曜金碎屑藏品;
public static Sprite 金乌焚天羽藏品;
public static Sprite 焚霄珠藏品;
public static Sprite 赤霄朱砂藏品;
public static Sprite 坠日玄金羽藏品;
public static Sprite 霞绮贝藏品;
public static Sprite 幻月流尘藏品;
public static Sprite 烟霞映月贝藏品;
public static Sprite 星墟砂藏品;
public static Sprite 混沌灵石藏品;
public static Sprite 归墟渡虚尘藏品;
public static Sprite 青竹竿藏品;
public static Sprite 木柄药铲藏品;
public static Sprite 粗布束灵带藏品;
public static Sprite 石纹棍藏品;
public static Sprite 麻布短绳藏品;
public static Sprite 木纹量灵尺藏品;
public static Sprite 石短砚藏品;
public static Sprite 陶制小瓶藏品;
public static Sprite 粗陶纳露盏藏品;
public static Sprite 藤心盾藏品;
public static Sprite 青叶短笛藏品;
public static Sprite 灵草安神囊藏品;
public static Sprite 草云席藏品;
public static Sprite 水纹短匕藏品;
public static Sprite 碧玉锁灵簪藏品;
public static Sprite 寒铁剑藏品;
public static Sprite 清心碧笛藏品;
public static Sprite 紫藤缚灵鞭藏品;
public static Sprite 幽光杖藏品;
public static Sprite 藏雷檀匣藏品;
public static Sprite 震岳破云锤藏品;
public static Sprite 流火矛藏品;
public static Sprite 拂月霞扇藏品;
public static Sprite 拭心霞光帕藏品;
public static Sprite 麻长巾藏品;
public static Sprite 木纹短案藏品;
public static Sprite 石臼碾药槽藏品;
public static Sprite 陶长瓶藏品;
public static Sprite 草云长席藏品;
public static Sprite 青藤采霞篮藏品;
public static Sprite 蕴春匣藏品;
public static Sprite 镇脉灵牌藏品;
public static Sprite 青藤负山筐藏品;
public static Sprite 收露袋藏品;
public static Sprite 养魂木匣藏品;
public static Sprite 碧水藏潮匣藏品;
public static Sprite 镇心牌藏品;
public static Sprite 封雷檀盒藏品;
public static Sprite 雷纹引劫牌藏品;
public static Sprite 锁幽牌藏品;
public static Sprite 熔阳小匣藏品;
public static Sprite 召焰焚霄幡藏品;
public static Sprite 织梦帕藏品;
public static Sprite 绕月霞带藏品;
public static Sprite 焚天血魂枪藏品;
public static Sprite 敕令印藏品;
public static Sprite 镇魄血牌藏品;
public static Sprite 白木牌藏品;
public static Sprite 麻布小幡_1x3藏品;
public static Sprite 粗麻遮天幡藏品;
public static Sprite 白石牌藏品;
public static Sprite 素麻小卷_1x3藏品;
public static Sprite 唤鹤青竹笛藏品;
public static Sprite 缚妖鞭藏品;
public static Sprite 绕月青笛藏品;
public static Sprite 裂云翠竹笛藏品;
public static Sprite 引潮箫藏品;
public static Sprite 量渊寒尺藏品;
public static Sprite 断流碧水尺藏品;
public static Sprite 藏海卷藏品;
public static Sprite 破罡紫戟藏品;
public static Sprite 镇岳紫雷戟藏品;
public static Sprite 斩日戈藏品;
public static Sprite 裂空金戈藏品;
public static Sprite 缚仙霞光绫藏品;
public static Sprite 掩月帕藏品;
public static Sprite 渡虚混沌梭藏品;
public static Sprite 粗木案藏品;
public static Sprite 素麻小巾藏品;
public static Sprite 白石映心屏藏品;
public static Sprite 麻布案藏品;
public static Sprite 青竹云席藏品;
public static Sprite 青玉养灵案藏品;
public static Sprite 青藤席藏品;
public static Sprite 碧波小卷藏品;
public static Sprite 碧水凝寒席藏品;
public static Sprite 听潮案藏品;
public static Sprite 锁雷紫屏藏品;
public static Sprite 遮月紫云帕藏品;
public static Sprite 裂空屏藏品;
public static Sprite 藏火小匣藏品;
public static Sprite 穿云火金梭藏品;
public static Sprite 渡焰梭藏品;
public static Sprite 笼月霞帕藏品;
public static Sprite 招鹤霞光旗藏品;
public static Sprite 粗布巾藏品;
public static Sprite 木纹方匣藏品;
public static Sprite 石纹镇基砖藏品;
public static Sprite 陶方瓶藏品;
public static Sprite 青石小砚藏品;
public static Sprite 麻布收灵袋藏品;
public static Sprite 木方盘藏品;
public static Sprite 粗陶小罐藏品;
public static Sprite 素麻眠云垫藏品;
public static Sprite 采月篮藏品;
public static Sprite 养元草囊藏品;
public static Sprite 木灵护道牌藏品;
public static Sprite 藤编席藏品;
public static Sprite 听风青席藏品;
public static Sprite 蕴春灵木匣藏品;
public static Sprite 凝露盒藏品;
public static Sprite 锁灵青匣藏品;
public static Sprite 研灵碧水砚藏品;
public static Sprite 镇海印藏品;
public static Sprite 照魂水镜藏品;
public static Sprite 映月碧波镜藏品;
public static Sprite 纳潮壶藏品;
public static Sprite 封幽檀盒藏品;
public static Sprite 敕令雷纹牌藏品;
public static Sprite 炼阳鼎藏品;
public static Sprite 焚虚火炉藏品;
public static Sprite 麻布帐藏品;
public static Sprite 白石小屏藏品;
public static Sprite 素麻隐月帐藏品;
public static Sprite 白玉案藏品;
public static Sprite 素纱小帐藏品;
public static Sprite 白木听风屏藏品;
public static Sprite 铺云席藏品;
public static Sprite 聚灵青案藏品;
public static Sprite 养神翠竹案藏品;
public static Sprite 听泉席藏品;
public static Sprite 藏月藤帐藏品;
public static Sprite 潮生碧海屏藏品;
public static Sprite 镇渊鼎藏品;
public static Sprite 映天碧屏藏品;
public static Sprite 纳灵寒水案藏品;
public static Sprite 熔霞鼎藏品;
public static Sprite 烬空火炉藏品;
public static Sprite 照界焚天镜藏品;
public static Sprite 粗木匣藏品;
public static Sprite 素绢小卷藏品;
public static Sprite 白石听泉案藏品;
public static Sprite 麻布匣藏品;
public static Sprite 白木小卷藏品;
public static Sprite 素麻静心案藏品;
public static Sprite 引凤箫藏品;
public static Sprite 缠春藤卷藏品;
public static Sprite 写云翠竹卷藏品;
public static Sprite 承露案藏品;
public static Sprite 刻月竹卷藏品;
public static Sprite 织雨碧波绫藏品;
public static Sprite 漱玉琴藏品;
public static Sprite 鸣潮碧琴藏品;
public static Sprite 照心寒潭琴藏品;
public static Sprite 镇雷琴藏品;
public static Sprite 召魂紫旗藏品;
public static Sprite 裂云焚空号藏品;
public static Sprite 坠星烬天旗藏品;
public static Sprite 白木匣藏品;
public static Sprite 麻布小幡_4x2藏品;
public static Sprite 白石镇海屏藏品;
public static Sprite 素麻屏藏品;
public static Sprite 粗木小屏藏品;
public static Sprite 白麻养灵案藏品;
public static Sprite 缚仙索藏品;
public static Sprite 聚霞青案藏品;
public static Sprite 缠云翠竹案藏品;
public static Sprite 听月案藏品;
public static Sprite 渡厄青索藏品;
public static Sprite 织潮碧海绸藏品;
public static Sprite 凝月绸藏品;
public static Sprite 流云碧绸藏品;
public static Sprite 锁魂寒玉绸藏品;
public static Sprite 封雷屏藏品;
public static Sprite 射月紫弓藏品;
public static Sprite 破阵焚金戟藏品;
public static Sprite 坠星焚天弓藏品;
public static Sprite 白石案藏品;
public static Sprite 麻布小卷藏品;
public static Sprite 素绢记尘卷藏品;
public static Sprite 白木卷藏品;
public static Sprite 素麻小卷_2x5藏品;
public static Sprite 白麻含露案藏品;
public static Sprite 写风卷藏品;
public static Sprite 引鹤青琴藏品;
public static Sprite 招云翠竹旗藏品;
public static Sprite 缠月卷藏品;
public static Sprite 养心青琴藏品;
public static Sprite 清心碧水琴藏品;
public static Sprite 潮生琴藏品;
public static Sprite 藏月碧卷藏品;
public static Sprite 锁魂寒玉琴藏品;
public static Sprite 录劫卷藏品;
public static Sprite 镇幽紫印藏品;
public static Sprite 敕雷紫云印藏品;
public static Sprite 烬天印藏品;
public static Sprite 耀日火旗藏品;
public static Sprite 白石碑藏品;
public static Sprite 素麻小幡藏品;
public static Sprite 聚魂白石幡藏品;
public static Sprite 白麻碑藏品;
public static Sprite 养灵青碑藏品;
public static Sprite 缚龙青藤戟藏品;
public static Sprite 打神鞭藏品;
public static Sprite 破云竹戟藏品;
public static Sprite 断流碧水戟藏品;
public static Sprite 镇海戟藏品;
public static Sprite 缚潮寒鞭藏品;
public static Sprite 驭雷紫云鞭藏品;
public static Sprite 镇幽幡藏品;
public static Sprite 裂日金戟藏品;
public static Sprite 烬空焚天幡藏品;
public static Sprite 破军戟藏品;
public static Sprite 震岳火鞭藏品;
public static Sprite 缚霞流光绫藏品;
	// ===== new2 赌坊icon/新2/ =====
	// 粉11
	public static Sprite 南离火枣藏品;
	public static Sprite 戊土玄精藏品;
	public static Sprite 太阳金翎藏品;
	public static Sprite 共工玄珠藏品;
	public static Sprite 厚坤晶藏品;
	public static Sprite 玄冥晶藏品;
	public static Sprite 共工珀藏品;
	public static Sprite 九凤衔珠簪藏品;
	public static Sprite 雷祖震岳令藏品;
	// 粉12
	public static Sprite 玄穹星晷藏品;
	public static Sprite 金阙云箓藏品;
	public static Sprite 青华月佩藏品;
	public static Sprite 杳冥晷藏品;
	public static Sprite 青琳佩藏品;
	public static Sprite 璇玑霞帔藏品;
	public static Sprite 天孙云锦藏品;
	public static Sprite 东华紫敕藏品;
	// 粉21
	public static Sprite 紫霄雷泽印藏品;
	public static Sprite 玉清紫霞灯藏品;
	public static Sprite 斗枢盏藏品;
	public static Sprite 青华月露瓶藏品;
	public static Sprite 西昆玉髓藏品;
	public static Sprite 北冥玄鳍藏品;
	public static Sprite 东华紫府符藏品;
	public static Sprite 西昆玄玉壶藏品;
	// 粉13
	public static Sprite 北冥鲲鳍甲藏品;
	public static Sprite 雷祖金锤藏品;
	public static Sprite 斗母星灯藏品;
	public static Sprite 太阴霜绡藏品;
	public static Sprite 紫虚牒藏品;
	public static Sprite 玉晨诰藏品;
	public static Sprite 戊土厚德塔藏品;
	public static Sprite 螭吻砚藏品;
	public static Sprite 斗母璇光盏藏品;
	public static Sprite 太阴广寒帕藏品;
	public static Sprite 太阳扶桑扇藏品;
	public static Sprite 勾陈玄甲胄藏品;
	// 粉31
	public static Sprite 囚牛瑟藏品;
	public static Sprite 睚眦锋藏品;
	public static Sprite 白泽册藏品;
	public static Sprite 重明鉴藏品;
	public static Sprite 毕方翮藏品;
	public static Sprite 九凤簪藏品;
	public static Sprite 囚牛听琴藏品;
	public static Sprite 重明照镜藏品;
	public static Sprite 狻猊烟炉藏品;
	public static Sprite 椒图衔环藏品;
	public static Sprite 勾陈镇甲藏品;
	public static Sprite 毕方焚羽藏品;
	// 粉22
	public static Sprite 太乙璋藏品;
	public static Sprite 九凤鸣钗藏品;
	public static Sprite 陆吾守印藏品;
	public static Sprite 英招巡符藏品;
	public static Sprite 帝江空鼓藏品;
	public static Sprite 烛龙衔烛藏品;
	public static Sprite 蓐收金戈藏品;
	public static Sprite 句芒青令藏品;
	public static Sprite 玄冥寒髓藏品;
	// 粉33
	public static Sprite 后土息盏藏品;
	public static Sprite 天吴水纹袍藏品;
	public static Sprite 九婴焚天瓶藏品;
	public static Sprite 帝江囊藏品;
	public static Sprite 陆吾镇山玺藏品;
	public static Sprite 英招巡天节藏品;
	public static Sprite 帝江混元鼓藏品;
	public static Sprite 祝融火旗藏品;
	public static Sprite 璇光帔藏品;
	// 粉24
	public static Sprite 紫垣星珪藏品;
	public static Sprite 玉衡月璜藏品;
	public static Sprite 丹枢霞璧藏品;
	public static Sprite 碧落云玦藏品;
	public static Sprite 角木剑藏品;
	public static Sprite 亢金塔藏品;
	public static Sprite 氐土印藏品;
	public static Sprite 房日镜藏品;
	// 粉42
	public static Sprite 昆仑玉虚钟藏品;
	public static Sprite 蓬莱碧游鼎藏品;
	public static Sprite 方丈瀛洲印藏品;
	public static Sprite 心月琴藏品;
	public static Sprite 尾火旗藏品;
	public static Sprite 七杀金戈藏品;
	public static Sprite 紫微天钟藏品;
	public static Sprite 天梁玉鼎藏品;
	// 粉25
	public static Sprite 破军雷鼓藏品;
	public static Sprite 贪狼火铃藏品;
	public static Sprite 文昌玉简藏品;
	public static Sprite 武曲金印藏品;
	public static Sprite 巨门玄镜藏品;
	public static Sprite 虚日珠藏品;
	public static Sprite 危月佩藏品;
	public static Sprite 牛金锁藏品;
	public static Sprite 十洲三岛图藏品;
	public static Sprite 弱水三千舟藏品;
	// 粉52
	public static Sprite 若木扶桑灯藏品;
	public static Sprite 蟠桃瑶池盏藏品;
	public static Sprite 广寒桂魄琴藏品;
	public static Sprite 扶桑金乌杖藏品;
	public static Sprite 太阴玄兔杵藏品;
	public static Sprite 星河鹊桥绫藏品;
	public static Sprite 雷泽华胥鼓藏品;
	public static Sprite 解神玉钥藏品;
	public static Sprite 天马星鞍藏品;
	public static Sprite 天寿玄杖藏品;
	// 洪11
	public static Sprite 血煞魂珠藏品;
	public static Sprite 蚀运魔晶藏品;
	public static Sprite 劫灰灵珠藏品;
	public static Sprite 煞魂血晶藏品;
	public static Sprite 冥血魂珠藏品;
	public static Sprite 戮魂煞晶藏品;
	public static Sprite 孽煞劫珠藏品;
	public static Sprite 葬魂冥晶藏品;
	public static Sprite 焚劫血晶藏品;
	// 洪12
	public static Sprite 血魂骨幡藏品;
	public static Sprite 煞骨阴旗藏品;
	public static Sprite 劫运血锁藏品;
	public static Sprite 镇魂鬼铃藏品;
	public static Sprite 裂命血钉藏品;
	public static Sprite 吞灵袋藏品;
	public static Sprite 断运刀藏品;
	public static Sprite 蚀魂照骨镜藏品;
	// 洪21
	public static Sprite 焚城火罐藏品;
	public static Sprite 裂海骨叉藏品;
	public static Sprite 镇魂血印藏品;
	public static Sprite 削运金刀藏品;
	public static Sprite 斩劫魔剑藏品;
	public static Sprite 殛劫锤藏品;
	public static Sprite 囚道锁藏品;
	public static Sprite 吞灵血纹袋藏品;
	// 洪13
	public static Sprite 尸山骨塔藏品;
	public static Sprite 照魂血镜藏品;
	public static Sprite 血莲宝座藏品;
	public static Sprite 枯骨阴幡藏品;
	public static Sprite 噬魂血瓮藏品;
	public static Sprite 镇魄阴玺藏品;
	public static Sprite 断头血斧藏品;
	public static Sprite 裂魂钩藏品;
	public static Sprite 饮血钵藏品;
	public static Sprite 焚尸鉴藏品;
	public static Sprite 锁魂寒铁匣藏品;
	public static Sprite 葬骨灰纹坛藏品;
	// 洪31
	public static Sprite 灭运血尺藏品;
	public static Sprite 吞劫雷囊藏品;
	public static Sprite 斩运骨刀藏品;
	public static Sprite 蚀魂黑镜藏品;
	public static Sprite 镇煞血碑藏品;
	public static Sprite 囚魂铁笼藏品;
	public static Sprite 屠仙骨戟藏品;
	public static Sprite 戮神枪藏品;
	public static Sprite 焚道炉藏品;
	public static Sprite 裂天锥藏品;
	public static Sprite 吞月魔纹壶藏品;
	public static Sprite 镇劫血纹鼎藏品;
	// 洪22
	public static Sprite 血煞魂棺藏品;
	public static Sprite 蚀运魔冕藏品;
	public static Sprite 雷罚血台藏品;
	public static Sprite 吞星血瓮藏品;
	public static Sprite 镇狱血令藏品;
	public static Sprite 裂命匣藏品;
	public static Sprite 焚魂杯藏品;
	public static Sprite 锁星玄铁匣藏品;
	public static Sprite 血煞镇魂棺藏品;
	// 洪33
	public static Sprite 饮血魔镰藏品;
	public static Sprite 破煞黑伞藏品;
	public static Sprite 断运血幡藏品;
	public static Sprite 囚天铁笼藏品;
	public static Sprite 葬星塔藏品;
	public static Sprite 摄魄笛藏品;
	public static Sprite 断岳魔纹戟藏品;
	public static Sprite 焚城赤火罐藏品;
	public static Sprite 裂海白骨叉藏品;
	// 洪24
	public static Sprite 镇魄幽印藏品;
	public static Sprite 吞灵血瓶藏品;
	public static Sprite 斩劫雷刃藏品;
	public static Sprite 殛劫裂锥藏品;
	public static Sprite 囚道天枷藏品;
	public static Sprite 血魂舟藏品;
	public static Sprite 照心鉴藏品;
	public static Sprite 血河噬魂舟藏品;
	// 洪42
	public static Sprite 孽镜照魂藏品;
	public static Sprite 血莲法台藏品;
	public static Sprite 万骨枯幡藏品;
	public static Sprite 噬魂血罐藏品;
	public static Sprite 镇魄冥玺藏品;
	public static Sprite 断头斧藏品;
	public static Sprite 裂魂钉藏品;
	public static Sprite 饮血魔纹盏藏品;
	// 洪25
	public static Sprite 饮煞血镰藏品;
	public static Sprite 破煞黑盖藏品;
	public static Sprite 囚天血笼藏品;
	public static Sprite 葬星骨塔藏品;
	public static Sprite 断岳魔戟藏品;
	public static Sprite 蚀魂铃藏品;
	public static Sprite 镇魄幽河印藏品;
	public static Sprite 削运金纹刀藏品;
	public static Sprite 斩劫雷文剑藏品;
	public static Sprite 殛劫裂岳锤藏品;
	// 洪52
	public static Sprite 吞星骨瓮藏品;
	public static Sprite 镇狱血牌藏品;
	public static Sprite 裂命血匣藏品;
	public static Sprite 焚魂血杯藏品;
	public static Sprite 锁星寒匣藏品;
	public static Sprite 屠厄旗藏品;
	public static Sprite 血煞葬魂棺藏品;
	public static Sprite 蚀运夺星冕藏品;
	public static Sprite 斩劫焚天台藏品;
	public static Sprite 吞星蚀月瓮藏品;
	// 荒11
	public static Sprite 鸿蒙晶藏品;
	public static Sprite 混沌珠藏品;
	public static Sprite 开天髓藏品;
	public static Sprite 造化玉核藏品;
	public static Sprite 轮回命晶藏品;
	public static Sprite 因果线珠藏品;
	public static Sprite 鸿蒙未判珠藏品;
	public static Sprite 混沌未开匣藏品;
	public static Sprite 万界源核晶藏品;
	// 荒12
	public static Sprite 终焉锁藏品;
	public static Sprite 起源钥藏品;
	public static Sprite 虚空之眼藏品;
	public static Sprite 寂灭之瞳藏品;
	public static Sprite 永恒之灯藏品;
	public static Sprite 万道归源盘藏品;
	public static Sprite 诸天寂灭轮藏品;
	public static Sprite 纪元葬地碑藏品;
	// 荒21
	public static Sprite 大道眼藏品;
	public static Sprite 虚无门藏品;
	public static Sprite 不朽座藏品;
	public static Sprite 时空尽头藏品;
	public static Sprite 因果裂痕藏品;
	public static Sprite 命运星轨藏品;
	public static Sprite 永寂沉眠棺藏品;
	public static Sprite 万劫不复塔藏品;
	// 荒13
	public static Sprite 魔祖心藏品;
	public static Sprite 神皇血藏品;
	public static Sprite 仙帝骨藏品;
	public static Sprite 圣人泪藏品;
	public static Sprite 天道之轮藏品;
	public static Sprite 大道之碑藏品;
	public static Sprite 鸿蒙之树藏品;
	public static Sprite 混沌之卵藏品;
	public static Sprite 开天第一痕藏品;
	public static Sprite 辟地第一痕藏品;
	public static Sprite 补天五彩石藏品;
	public static Sprite 镇天不朽柱藏品;
	// 荒31
	public static Sprite 道祖影藏品;
	public static Sprite 圣人心藏品;
	public static Sprite 天道锁藏品;
	public static Sprite 寂灭海藏品;
	public static Sprite 诸天葬歌藏品;
	public static Sprite 万界坟场藏品;
	public static Sprite 永恒神座藏品;
	public static Sprite 不朽王座藏品;
	public static Sprite 万界起源井藏品;
	public static Sprite 诸天终焉渊藏品;
	public static Sprite 因果轮回剪藏品;
	public static Sprite 命运葬星笔藏品;
	// 荒22
	public static Sprite 九幽心藏品;
	public static Sprite 黄泉眼藏品;
	public static Sprite 忘川源藏品;
	public static Sprite 彼岸之舟藏品;
	public static Sprite 尸山骨王藏品;
	public static Sprite 魔渊之主藏品;
	public static Sprite 血海噬魂源藏品;
	public static Sprite 幽冥不闭门藏品;
	public static Sprite 万劫不朽母藏品;
	// 荒33
	public static Sprite 葬星井藏品;
	public static Sprite 渡厄舟藏品;
	public static Sprite 噬道剑藏品;
	public static Sprite 万灵归墟藏品;
	public static Sprite 星墟葬道藏品;
	public static Sprite 混沌魔莲藏品;
	public static Sprite 诸天葬星塔藏品;
	public static Sprite 万界归墟图藏品;
	public static Sprite 永恒寂灭灯藏品;
	// 荒24
	public static Sprite 时之沙藏品;
	public static Sprite 空之尺藏品;
	public static Sprite 星穹罗盘藏品;
	public static Sprite 月魄银镜藏品;
	public static Sprite 日精金轮藏品;
	public static Sprite 雷池灭世壶藏品;
	public static Sprite 风眼吞天囊藏品;
	public static Sprite 雨师泣血瓶藏品;
	// 荒42
	public static Sprite 三生石藏品;
	public static Sprite 彼岸花藏品;
	public static Sprite 孟婆汤藏品;
	public static Sprite 忘川水盂藏品;
	public static Sprite 黄泉引灯藏品;
	public static Sprite 奈何桥石藏品;
	public static Sprite 轮回生死簿藏品;
	public static Sprite 因果命运线藏品;
	// 荒25
	public static Sprite 阴阳轮藏品;
	public static Sprite 五行轮藏品;
	public static Sprite 六道盘藏品;
	public static Sprite 八卦玄图藏品;
	public static Sprite 九宫星盘藏品;
	public static Sprite 周天星盘藏品;
	public static Sprite 河洛玉书藏品;
	public static Sprite 七星命灯盏藏品;
	public static Sprite 混元一气珠藏品;
	public static Sprite 鸿蒙紫气瓶藏品;
	// 荒52
	public static Sprite 望乡台藏品;
	public static Sprite 黄泉路藏品;
	public static Sprite 三途灯藏品;
	public static Sprite 血海沉舟藏品;
	public static Sprite 尸山白骨藏品;
	public static Sprite 幽冥渡口藏品;
	public static Sprite 忘川渡口藏品;
	public static Sprite 冥河渡魂舟藏品;
	public static Sprite 白骨葬星塔藏品;
	public static Sprite 九幽引魂灯藏品;
	
	public static Sprite 灰标签;
	public static Sprite 红标签;

		public static Sprite 仙子列表背景框;
		public static Sprite 仙子列表背景框亮;

	// 仙女殿 V03 好感度加成行底（达成/未达成）
	public static Sprite 好感加成达成;
	public static Sprite 好感加成未达成;

	// 仙女殿赠送弹窗翻页按钮（常态/禁用）
	public static Sprite 上一页常态;
	public static Sprite 上一页禁用;
	public static Sprite 下一页常态;
	public static Sprite 下一页禁用;

	private static Dictionary<QualityType, Sprite> 喜好灵植框缓存;
	private static Dictionary<QualityType, Sprite> 赠礼灵植框缓存;

	
	public static Sprite 铲除;

	public static Sprite 灵植背包格子空;

	public static Sprite 灵植背包格子白;

	public static Sprite 灵植背包格子绿;

	public static Sprite 灵植背包格子蓝;

	public static Sprite 灵植背包格子紫;

	public static Sprite 灵植背包格子橙;

	public static Sprite 灵植背包格子粉;

	public static Sprite 灵植背包格子红;

	public static Sprite 灵植背包格子彩;

	public static Sprite 提速肥料白;

	public static Sprite 提速肥料绿;

	public static Sprite 提速肥料蓝;

	public static Sprite 提速肥料紫;

	public static Sprite 提速肥料橙;

	public static Sprite 提速肥料粉;

	public static Sprite 提速肥料红;

	public static Sprite 提速肥料彩;

	public static Sprite 增产肥料白;

	public static Sprite 增产肥料绿;

	public static Sprite 增产肥料蓝;

	public static Sprite 增产肥料紫;

	public static Sprite 增产肥料橙;

	public static Sprite 增产肥料粉;

	public static Sprite 增产肥料红;

	public static Sprite 增产肥料彩;

	public static Sprite 延时肥料白;

	public static Sprite 延时肥料绿;

	public static Sprite 延时肥料蓝;

	public static Sprite 延时肥料紫;

	public static Sprite 延时肥料橙;

	public static Sprite 延时肥料粉;

	public static Sprite 延时肥料红;

	public static Sprite 延时肥料彩;

	public static Sprite 异化肥料白;

	public static Sprite 异化肥料绿;

	public static Sprite 异化肥料蓝;

	public static Sprite 异化肥料紫;

	public static Sprite 异化肥料橙;

	public static Sprite 异化肥料粉;

	public static Sprite 异化肥料红;

	public static Sprite 异化肥料彩;

	public static Sprite 作物品质背景框白;

	public static Sprite 作物品质背景框绿;

	public static Sprite 作物品质背景框蓝;

	public static Sprite 作物品质背景框紫;

	public static Sprite 作物品质背景框橙;

	public static Sprite 作物品质背景框粉;

	public static Sprite 作物品质背景框红;

	public static Sprite 作物品质背景框彩;

	public static Sprite 播种;

	public static Sprite 成熟icon;

	public static Sprite 土地默认;

	public static Sprite 黑土地;

	public static Sprite 紫土地;

	public static Sprite 金土地;

	public static Sprite 红土地;

	public static Sprite 土地默认亮;

	public static Sprite 黑土地亮;

	public static Sprite 紫土地亮;

	public static Sprite 金土地亮;

	public static Sprite 红土地亮;

	public static Sprite 土地禁用;

	public static Sprite 紫云英幼苗;

	public static Sprite 紫云英成长;

	public static Sprite 紫云英成熟;

	public static Sprite 紫云英变异;

	public static Sprite 紫云英种子;

	public static Sprite 紫云英收获;

	public static Sprite 紫云英变异收获;

	public static Sprite 曜日葵幼苗;

	public static Sprite 曜日葵成长;

	public static Sprite 曜日葵成熟;

	public static Sprite 曜日葵变异;

	public static Sprite 曜日葵种子;

	public static Sprite 曜日葵收获;

	public static Sprite 曜日葵变异收获;

	public static Sprite 幻音铃幼苗;

	public static Sprite 幻音铃成长;

	public static Sprite 幻音铃成熟;

	public static Sprite 幻音铃变异;

	public static Sprite 幻音铃种子;

	public static Sprite 幻音铃收获;

	public static Sprite 幻音铃变异收获;

	public static Sprite 幻紫玫幼苗;

	public static Sprite 幻紫玫成长;

	public static Sprite 幻紫玫成熟;

	public static Sprite 幻紫玫变异;

	public static Sprite 幻紫玫种子;

	public static Sprite 幻紫玫收获;

	public static Sprite 幻紫玫变异收获;

	public static Sprite 九幽紫幼苗;

	public static Sprite 九幽紫成长;

	public static Sprite 九幽紫成熟;

	public static Sprite 九幽紫变异;

	public static Sprite 九幽紫种子;

	public static Sprite 九幽紫收获;

	public static Sprite 九幽紫变异收获;

	public static Sprite 赤焰百合幼苗;

	public static Sprite 赤焰百合成长;

	public static Sprite 赤焰百合成熟;

	public static Sprite 赤焰百合变异;

	public static Sprite 赤焰百合种子;

	public static Sprite 赤焰百合收获;

	public static Sprite 赤焰百合变异收获;

	public static Sprite 碧海螺幼苗;

	public static Sprite 碧海螺成长;

	public static Sprite 碧海螺成熟;

	public static Sprite 碧海螺变异;

	public static Sprite 碧海螺种子;

	public static Sprite 碧海螺收获;

	public static Sprite 碧海螺变异收获;

	public static Sprite 粉面佛莲幼苗;

	public static Sprite 粉面佛莲成长;

	public static Sprite 粉面佛莲成熟;

	public static Sprite 粉面佛莲变异;

	public static Sprite 粉面佛莲种子;

	public static Sprite 粉面佛莲收获;

	public static Sprite 粉面佛莲变异收获;

	public static Sprite 紫幽草幼苗;

	public static Sprite 紫幽草成长;

	public static Sprite 紫幽草成熟;

	public static Sprite 紫幽草变异;

	public static Sprite 紫幽草种子;

	public static Sprite 紫幽草收获;

	public static Sprite 紫幽草变异收获;

	public static Sprite 三生花幼苗;

	public static Sprite 三生花成长;

	public static Sprite 三生花成熟;

	public static Sprite 三生花变异;

	public static Sprite 三生花种子;

	public static Sprite 三生花收获;

	public static Sprite 三生花变异收获;

	public static Sprite 向阳花幼苗;

	public static Sprite 向阳花成长;

	public static Sprite 向阳花成熟;

	public static Sprite 向阳花变异;

	public static Sprite 向阳花种子;

	public static Sprite 向阳花收获;

	public static Sprite 向阳花变异收获;

	public static Sprite 白玉玲幼苗;

	public static Sprite 白玉玲成长;

	public static Sprite 白玉玲成熟;

	public static Sprite 白玉玲变异;

	public static Sprite 白玉玲种子;

	public static Sprite 白玉玲收获;

	public static Sprite 白玉玲变异收获;

	public static Sprite 赤阳花幼苗;

	public static Sprite 赤阳花成长;

	public static Sprite 赤阳花成熟;

	public static Sprite 赤阳花变异;

	public static Sprite 赤阳花种子;

	public static Sprite 赤阳花收获;

	public static Sprite 赤阳花变异收获;

	public static Sprite 寒星兰幼苗;

	public static Sprite 寒星兰成长;

	public static Sprite 寒星兰成熟;

	public static Sprite 寒星兰变异;

	public static Sprite 寒星兰种子;

	public static Sprite 寒星兰收获;

	public static Sprite 寒星兰变异收获;

	public static Sprite 赤霞花幼苗;

	public static Sprite 赤霞花成长;

	public static Sprite 赤霞花成熟;

	public static Sprite 赤霞花变异;

	public static Sprite 赤霞花种子;

	public static Sprite 赤霞花收获;

	public static Sprite 赤霞花变异收获;

	public static Sprite 惊雷子幼苗;

	public static Sprite 惊雷子成长;

	public static Sprite 惊雷子成熟;

	public static Sprite 惊雷子变异;

	public static Sprite 惊雷子种子;

	public static Sprite 惊雷子收获;

	public static Sprite 惊雷子变异收获;

	public static Sprite 幽兰铃幼苗;

	public static Sprite 幽兰铃成长;

	public static Sprite 幽兰铃成熟;

	public static Sprite 幽兰铃变异;

	public static Sprite 幽兰铃种子;

	public static Sprite 幽兰铃收获;

	public static Sprite 幽兰铃变异收获;

	public static Sprite 空谷幽兰幼苗;

	public static Sprite 空谷幽兰成长;

	public static Sprite 空谷幽兰成熟;

	public static Sprite 空谷幽兰变异;

	public static Sprite 空谷幽兰种子;

	public static Sprite 空谷幽兰收获;

	public static Sprite 空谷幽兰变异收获;

	public static Sprite 醉仙球幼苗;

	public static Sprite 醉仙球成长;

	public static Sprite 醉仙球成熟;

	public static Sprite 醉仙球变异;

	public static Sprite 醉仙球种子;

	public static Sprite 醉仙球收获;

	public static Sprite 醉仙球变异收获;

	public static Sprite 醉仙菌幼苗;

	public static Sprite 醉仙菌成长;

	public static Sprite 醉仙菌成熟;

	public static Sprite 醉仙菌变异;

	public static Sprite 醉仙菌种子;

	public static Sprite 醉仙菌收获;

	public static Sprite 醉仙菌变异收获;

	public static Sprite 太素花幼苗;

	public static Sprite 太素花成长;

	public static Sprite 太素花成熟;

	public static Sprite 太素花变异;

	public static Sprite 太素花种子;

	public static Sprite 太素花收获;

	public static Sprite 太素花变异收获;

	public static Sprite 灵犀铃幼苗;

	public static Sprite 灵犀铃成长;

	public static Sprite 灵犀铃成熟;

	public static Sprite 灵犀铃变异;

	public static Sprite 灵犀铃种子;

	public static Sprite 灵犀铃收获;

	public static Sprite 灵犀铃变异收获;

	public static Sprite 血菩提幼苗;

	public static Sprite 血菩提成长;

	public static Sprite 血菩提成熟;

	public static Sprite 血菩提变异;

	public static Sprite 血菩提种子;

	public static Sprite 血菩提收获;

	public static Sprite 血菩提变异收获;

	public static Sprite 紫晶铃幼苗;

	public static Sprite 紫晶铃成长;

	public static Sprite 紫晶铃成熟;

	public static Sprite 紫晶铃变异;

	public static Sprite 紫晶铃种子;

	public static Sprite 紫晶铃收获;

	public static Sprite 紫晶铃变异收获;

	public static Sprite 招财草幼苗;

	public static Sprite 招财草成长;

	public static Sprite 招财草成熟;

	public static Sprite 招财草变异;

	public static Sprite 招财草种子;

	public static Sprite 招财草收获;

	public static Sprite 招财草变异收获;

	public static Sprite 粉霞仙幼苗;

	public static Sprite 粉霞仙成长;

	public static Sprite 粉霞仙成熟;

	public static Sprite 粉霞仙变异;

	public static Sprite 粉霞仙种子;

	public static Sprite 粉霞仙收获;

	public static Sprite 粉霞仙变异收获;

	public static Sprite 黄龙掌幼苗;

	public static Sprite 黄龙掌成长;

	public static Sprite 黄龙掌成熟;

	public static Sprite 黄龙掌变异;

	public static Sprite 黄龙掌种子;

	public static Sprite 黄龙掌收获;

	public static Sprite 黄龙掌变异收获;

	public static Sprite 玄冰魄幼苗;

	public static Sprite 玄冰魄成长;

	public static Sprite 玄冰魄成熟;

	public static Sprite 玄冰魄变异;

	public static Sprite 玄冰魄种子;

	public static Sprite 玄冰魄收获;

	public static Sprite 玄冰魄变异收获;

	public static Sprite 修罗花幼苗;

	public static Sprite 修罗花成长;

	public static Sprite 修罗花成熟;

	public static Sprite 修罗花变异;

	public static Sprite 修罗花种子;

	public static Sprite 修罗花收获;

	public static Sprite 修罗花变异收获;

	public static Sprite 金乌葵幼苗;

	public static Sprite 金乌葵成长;

	public static Sprite 金乌葵成熟;

	public static Sprite 金乌葵变异;

	public static Sprite 金乌葵种子;

	public static Sprite 金乌葵收获;

	public static Sprite 金乌葵变异收获;

	public static Sprite 幻樱木幼苗;

	public static Sprite 幻樱木成长;

	public static Sprite 幻樱木成熟;

	public static Sprite 幻樱木变异;

	public static Sprite 幻樱木种子;

	public static Sprite 幻樱木收获;

	public static Sprite 幻樱木变异收获;

	public static Sprite 白玉莲幼苗;

	public static Sprite 白玉莲成长;

	public static Sprite 白玉莲成熟;

	public static Sprite 白玉莲变异;

	public static Sprite 白玉莲种子;

	public static Sprite 白玉莲收获;

	public static Sprite 白玉莲变异收获;

	public static Sprite 仙子icon1;

	public static Sprite 仙子icon2;

	public static Sprite 仙子icon3;

	public static Sprite 仙子icon4;

	public static Sprite 仙子icon5;

	public static Sprite 仙子icon6;

	public static Sprite 仙子icon7;

	public static Sprite 仙子icon8;

	public static Sprite 仙子icon9;

	public static Sprite 仙子icon10;

	public static Sprite 仙子icon11;

	public static Sprite 仙子icon12;

	public static Sprite 仙子icon13;

	public static Sprite 仙子icon14;

	public static Sprite 仙子头像1;

	public static Sprite 仙子头像2;

	public static Sprite 仙子头像3;

	public static Sprite 仙子头像4;

	public static Sprite 仙子头像5;

	public static Sprite 仙子头像6;

	public static Sprite 仙子头像7;

	public static Sprite 仙子头像8;

	public static Sprite 仙子头像9;

	public static Sprite 仙子头像10;

	public static Sprite 仙子头像11;

	public static Sprite 仙子头像12;

	public static Sprite 仙子头像13;

	public static Sprite 仙子头像14;

	public static Sprite 火1;

	public static Sprite 火2;

	public static Sprite 火3;

	public static Sprite 火4;

	public static Sprite 火5;

	public static Sprite 火6;

	public static Sprite 火7;

	public static Sprite 火8;

	public static Sprite 电1;

	public static Sprite 电2;

	public static Sprite 电3;

	public static Sprite 电4;

	public static Sprite 电5;

	public static Sprite 电6;

	public static Sprite 电7;

	public static Sprite 电8;

	public static Sprite 物1;

	public static Sprite 物2;

	public static Sprite 物3;

	public static Sprite 物4;

	public static Sprite 物5;

	public static Sprite 物6;

	public static Sprite 物7;

	public static Sprite 物8;

	public static Sprite 冰1;

	public static Sprite 冰2;

	public static Sprite 冰3;

	public static Sprite 冰4;

	public static Sprite 冰5;

	public static Sprite 冰6;

	public static Sprite 冰7;

	public static Sprite 冰8;

	public static Sprite 暗1;

	public static Sprite 暗2;

	public static Sprite 暗3;

	public static Sprite 暗4;

	public static Sprite 暗5;

	public static Sprite 暗6;

	public static Sprite 暗7;

	public static Sprite 暗8;

	public static Sprite 公;

	public static Sprite 母;

	public static Sprite 星星;

	public static Sprite 月亮;

	public static Sprite 太阳;

	public static Sprite 钻石;

	public static Sprite 轮回石;

	public static Sprite 血晶;

	public static Sprite 玄铁;

	public static Sprite 矿石;

	public static Sprite 玉髓;

	public static Sprite 建筑item暗;

	public static Sprite 建筑item亮;

	public static Sprite 领主府建筑item暗;

	public static Sprite 领主府建筑item亮;

	// 领主府建筑panel V06 新美术
	public static Sprite 领主府建筑底图;

	public static Sprite 领主府建筑选项常态;

	public static Sprite 领主府建筑选项选中;

	public static Sprite 领主府升级表聚贤阁;

	public static Sprite 领主府升级表领主府;

	public static Sprite 领主府升级表灵植园;

	/// <summary>灵植园表裁掉下面两行的单行版，矿场/玄铁洞/地脉/功德碑/仙女殿共用。</summary>
	public static Sprite 领主府升级表单行产出;

	/// <summary>灵植园表裁掉最下面一行的双行版，炼丹室/炼器室/灵兽坊共用。</summary>
	public static Sprite 领主府升级表双行;

	public static Sprite 领主府按钮金色224;

	public static Sprite 领主府按钮金色199;

	public static Sprite 领主府材料矿石;

	public static Sprite 领主府材料玄铁;

	public static Sprite 领主府材料玉髓;

	public static Sprite 领主府材料灵石;

	public static Sprite 领主府等级印底;

	static readonly Dictionary<建筑Type, Sprite> 领主府建筑缩略图 = new Dictionary<建筑Type, Sprite>();

	static readonly Dictionary<建筑Type, Sprite> 领主府建筑大图 = new Dictionary<建筑Type, Sprite>();

	public static Sprite 坊市按钮底金色;

	public static Sprite 坊市按钮底禁用;

	public static Sprite 道场矿场;

	public static Sprite 道场玄铁洞;

	public static Sprite 道场地脉;

	public static Sprite 道场功德碑;

	public static Sprite 道场坊市;

	public static Sprite 道场炼丹室;

	public static Sprite 道场炼器室;

	public static Sprite 道场领主府;

	public static Sprite 道场聚贤阁;

	public static Sprite 道场仙女阁;

	public static Sprite 道场灵兽坊;

	public static Sprite 道场灵植园;

	public static Sprite 红按钮;

	public static Sprite 黑按钮;

	public static Sprite toggle亮;

	public static Sprite toggle暗;

	public static Sprite 供奉品质标签白;

	public static Sprite 供奉品质标签绿;

	public static Sprite 供奉品质标签蓝;

	public static Sprite 供奉品质标签紫;

	public static Sprite 供奉品质标签橙;

	public static Sprite 供奉品质标签粉;

	public static Sprite 供奉品质标签红;

	public static Sprite 供奉品质标签彩;

	public static Sprite 供奉特性标签白;

	public static Sprite 供奉特性标签绿;

	public static Sprite 供奉特性标签蓝;

	public static Sprite 供奉特性标签紫;

	public static Sprite 供奉特性标签橙;

	public static Sprite 供奉特性标签粉;

	public static Sprite 供奉特性标签红;

	public static Sprite 供奉特性标签彩;

	public static Sprite 矿;

	public static Sprite 丹;

	public static Sprite 器;

	public static Sprite 贤;

	public static Sprite 铁;

	public static Sprite 玉;

	public static Sprite 德;

	public static Sprite 坊;

	public static Sprite 兽;

	public static Sprite 仙;

	public static Sprite 女供奉1;

	public static Sprite 女供奉2;

	public static Sprite 女供奉3;

	public static Sprite 女供奉4;

	public static Sprite 女供奉5;

	public static Sprite 女供奉6;

	public static Sprite 女供奉7;

	public static Sprite 女供奉8;

	public static Sprite 女供奉9;

	public static Sprite 女供奉10;

	public static Sprite 女供奉11;

	public static Sprite 女供奉12;

	public static Sprite 女供奉13;

	public static Sprite 女供奉14;

	public static Sprite 女供奉15;

	public static Sprite 女供奉16;

	public static Sprite 女供奉17;

	public static Sprite 女供奉18;

	public static Sprite 女供奉19;

	public static Sprite 女供奉20;

	public static Sprite 女供奉21;

	public static Sprite 女供奉22;

	public static Sprite 女供奉23;

	public static Sprite 女供奉24;

	public static Sprite 女供奉25;

	public static Sprite 女供奉26;

	public static Sprite 女供奉27;

	public static Sprite 女供奉28;

	public static Sprite 女供奉29;

	public static Sprite 女供奉30;

	public static Dictionary<符文Type, Sprite[]> 符文SpriteCache = new Dictionary<符文Type, Sprite[]>();

	// 符文图集：每张PNG按4行4列切成16张子图，_0~_7是第一个符文的黄~荒8品质，_8~_15是第二个符文的8品质
	// 值依次为图集文件名、品质子图起始索引（0=第一个符文，8=第二个符文）
	private static readonly Dictionary<符文Type, (string 图名, int 起点)> 符文图集索引 = new Dictionary<符文Type, (string, int)>()
	{
		{ 符文Type.元素每有一个不同增伤, ("万象白道", 0) },
		{ 符文Type.职业每有一个不同增伤, ("万象白道", 8) },
		{ 符文Type.物理同气连枝, ("体脉战魂", 0) },
		{ 符文Type.战士同气连枝, ("体脉战魂", 8) },
		{ 符文Type.击杀怪物获得神通能量, ("噬魂斩业", 0) },
		{ 符文Type.击杀怪物减少神通冷却, ("噬魂斩业", 8) },
		{ 符文Type.辅助印记增伤, ("圣灵燃身", 0) },
		{ 符文Type.献祭自身加强相邻英雄, ("圣灵燃身", 8) },
		{ 符文Type.冰减速效果, ("寒滞万厄", 0) },
		{ 符文Type.每有一个异常状态增伤, ("寒滞万厄", 8) },
		{ 符文Type.射手同气连枝, ("射星禁锁", 0) },
		{ 符文Type.控制同气连枝, ("射星禁锁", 8) },
		{ 符文Type.黑暗同气连枝, ("幽暗紫雷", 0) },
		{ 符文Type.雷电同气连枝, ("幽暗紫雷", 8) },
		{ 符文Type.增强易电效果, ("引雷碎霜", 0) },
		{ 符文Type.取消冰冻每冰冻概率增伤, ("引雷碎霜", 8) },
		{ 符文Type.没有异常状态增伤, ("无垢清道", 0) },
		{ 符文Type.清除异常状态增伤, ("无垢清道", 8) },
		{ 符文Type.法师同气连枝, ("灵法辅道", 0) },
		{ 符文Type.辅助同气连枝, ("灵法辅道", 8) },
		{ 符文Type.每层火焰灼烧加伤, ("焚身暗印", 0) },
		{ 符文Type.每层黑暗印记加伤, ("焚身暗印", 8) },
		{ 符文Type.引爆时造成范围爆炸, ("爆印雷引", 0) },
		{ 符文Type.雷属性打易电状态加伤害, ("爆印雷引", 8) },
		{ 符文Type.对怪物的第一次伤害增加, ("破煞重诛", 0) },
		{ 符文Type.对怪物攻击次数越多越加伤害, ("破煞重诛", 8) },
		{ 符文Type.技能伤害减少神通伤害增加, ("舍末禁法", 0) },
		{ 符文Type.技能伤害增加不能释放神通, ("舍末禁法", 8) },
		{ 符文Type.加强碎甲效果, ("裂甲碎魂", 0) },
		{ 符文Type.碎甲为0时加伤害, ("裂甲碎魂", 8) },
		{ 符文Type.火同气连枝, ("赤炎玄冰", 0) },
		{ 符文Type.冰同气连枝, ("赤炎玄冰", 8) },
	};

	// 道具图标：Sprite/DaoJu/道具 切图，索引 0~15 依次为 道具_0~道具_15
	public static Sprite[] 道具Sprites;

	// 道具2图标：Sprite/DaoJu/道具2 切图，索引 0~15 依次为 道具2_0~道具2_15
	public static Sprite[] 道具2Sprites;

	// 属性图标：Sprite/DaoJu/属性icon 切图，索引 0~15 依次为 属性icon_0~属性icon_15
	public static Sprite[] 属性iconSprites;

	// 赌坊道具图标：Sprite/赌坊icon/道具 切图，索引 0~15 依次为 道具_0~道具_15
	public static Sprite[] 赌坊道具Sprites;

	// 大道图标：Sprite/悟道崖/大道icon1（类型0~15）、大道icon2（类型16~28，切图0~12）
	public static Sprite[] 大道icon1Sprites;
	public static Sprite[] 大道icon2Sprites;

	// 果位图标：Sprite/悟道崖/果位icon（一张图集，按大道Type顺序排列）
	public static Sprite[] 果位iconSprites;

	public static Sprite 丹童平台;

	public static Sprite 土地平台;

	public static Sprite 河伯平台;

	public static Sprite 瑶池仙女平台;

	public static Sprite 石敢当平台;

	public static Sprite 玄女平台;

	public static Sprite 龟丞相平台;

	public static Sprite 太白金星平台;

	public static Sprite 多闻天王平台;

	public static Sprite 广目天王平台;

	public static Sprite 雷震子平台;

	public static Sprite 月老平台;

	public static Sprite 嫦娥平台;

	public static Sprite 杨戬平台;

	public static Sprite 妲己平台;

	public static Sprite 牛魔王平台;

	public static Sprite 哪吒平台;

	public static Sprite 孙悟空平台;

	public static Sprite 碧霄平台;

	public static Sprite 琼霄平台;

	public static Sprite 羲和平台;

	public static Sprite 常羲平台;

	public static Sprite 后羿平台;

	public static Sprite 云霄平台;

	public static Sprite 女娲平台;

	public static Sprite 老子平台;

	public static Sprite 通天平台;

	public static Sprite 元始平台;

	public static Sprite 鸿钧平台;

	public static Sprite 盘古平台;

	public static Sprite 丹童头像;

	public static Sprite 土地头像;

	public static Sprite 河伯头像;

	public static Sprite 瑶池仙女头像;

	public static Sprite 石敢当头像;

	public static Sprite 玄女头像;

	public static Sprite 龟丞相头像;

	public static Sprite 太白金星头像;

	public static Sprite 多闻天王头像;

	public static Sprite 广目天王头像;

	public static Sprite 雷震子头像;

	public static Sprite 月老头像;

	public static Sprite 嫦娥头像;

	public static Sprite 杨戬头像;

	public static Sprite 妲己头像;

	public static Sprite 牛魔王头像;

	public static Sprite 哪吒头像;

	public static Sprite 孙悟空头像;

	public static Sprite 碧霄头像;

	public static Sprite 琼霄头像;

	public static Sprite 羲和头像;

	public static Sprite 常羲头像;

	public static Sprite 后羿头像;

	public static Sprite 云霄头像;

	public static Sprite 女娲头像;

	public static Sprite 老子头像;

	public static Sprite 通天头像;

	public static Sprite 元始头像;

	public static Sprite 鸿钧头像;

	public static Sprite 盘古头像;

	public static Sprite 编队界面英雄背景框白;

	public static Sprite 编队界面英雄背景框绿;

	public static Sprite 编队界面英雄背景框蓝;

	public static Sprite 编队界面英雄背景框紫;

	public static Sprite 编队界面英雄背景框橙;

	public static Sprite 编队界面英雄背景框粉;

	public static Sprite 编队界面英雄背景框红;

	public static Sprite 编队界面英雄背景框彩;

	public static Sprite 装备背景框;

	public static Sprite 标签亮;

	public static Sprite 标签暗;

	public static Sprite 英雄背景框白;

	public static Sprite 英雄背景框绿;

	public static Sprite 英雄背景框蓝;

	public static Sprite 英雄背景框紫;

	public static Sprite 英雄背景框粉;

	public static Sprite 英雄背景框橙;

	public static Sprite 英雄背景框红;

	public static Sprite 英雄背景框彩;

	public static Sprite 圆环暗;

	public static Sprite 圆环亮;

	public static Sprite 英雄伤害;

	public static Sprite 技能冷却缩减;

	public static Sprite 击退距离;

	public static Sprite 效果范围;

	public static Sprite 瑶池减速效果;

	public static Sprite 瑶池持续时间;

	public static Sprite 龟丞相减速;

	public static Sprite 妲己效果;

	public static Sprite 妲己持续时间;

	public static Sprite 孙悟空挥棒次数;

	public static Sprite 琼霄控制时长;

	public static Sprite 女娲效果;

	public static Sprite 女娲持续时间;

	public static Sprite 元始火种个数;

	public static Sprite 火种旋转速度;

	public static Sprite 元始下场时间;

	public static Sprite 玄冰风弹道速度减少;

	public static Sprite 玄冰风每秒增长速度增加;

	public static Sprite 无极天火数量;

	public static Sprite 混沌开天拳出拳数量增加;

	public static Sprite 神通冷却时间;

	public static Sprite 神通伤害1;

	public static Sprite 神通伤害2;

	public static Sprite 神通能量;

	public static Sprite 被辅助英雄伤害;

	public static Sprite 被辅助英雄暴击率;

	public static Sprite 被辅助英雄暴击伤害;

	public static Sprite 技能伤害1;

	public static Sprite 技能伤害2;

	public static Sprite 射手分裂;

	public static Sprite 射手穿透;

	public static Sprite 物理伤害;

	public static Sprite 雷电伤害;

	public static Sprite 黑暗伤害;

	public static Sprite 火焰伤害;

	public static Sprite 冰霜伤害;

	public static Sprite 火焰灼烧伤害;

	public static Sprite 火焰灼烧时间;

	public static Sprite 火焰灼烧最大层数;

	public static Sprite 冰减速;

	public static Sprite 冰概率冰冻;

	public static Sprite 冰冻时间;

	public static Sprite 冰冻增伤;

	public static Sprite 易电状态概率;

	public static Sprite 易电状态时间;

	public static Sprite 易电状态伤害;

	public static Sprite 黑暗印记储存伤害;

	public static Sprite 黑暗印记减少引爆层数;

	public static Sprite 黑暗印记增加引爆层数;

	public static Sprite 物理碎甲怪物百分比;

	public static Sprite 物理碎甲领主攻击百分比;

	public static Sprite 物理无抗性加伤害;

	public static Sprite 增加所有英雄伤害;

	public static Sprite 寻宝速度;

	public static Sprite 概率紫变橙;

	public static Sprite 概率橙变粉;

	public static Sprite 概率粉变红;

	public static Sprite 概率红变彩;

	public static Sprite 概率提升数量;

	public static Sprite 暴击率;

	public static Sprite 暴击伤害;

	public static Sprite 普通怪增伤;

	public static Sprite 精英怪增伤;

	public static Sprite 首领怪增伤;

	public static Sprite 石敢当锤子速度;

	public static Sprite 被辅助英雄普通怪伤害;

	public static Sprite 被辅助英雄精英怪伤害;

	public static Sprite 被辅助英雄首领怪伤害;

	public static Sprite 被辅助元素伤害;

	public static Sprite 哪吒神通数量;

	public static Sprite 碧霄神通数量;

	public static Sprite 羲和神通数量;

	public static Sprite 被辅助英雄技能伤害;

	public static Sprite 女娲神通效果;

	public static AudioClip 丹童神通配音;

	public static Sprite 丹童神通icon;

	public static Sprite 土地神通icon;

	public static Sprite 河伯神通icon;

	public static Sprite 瑶池仙女神通icon;

	public static Sprite 石敢当神通icon;

	public static Sprite 玄女神通icon;

	public static Sprite 龟丞相神通icon;

	public static Sprite 太白金星神通icon;

	public static Sprite 多闻天王神通icon;

	public static Sprite 广目天王神通icon;

	public static Sprite 雷震子神通icon;

	public static Sprite 月老神通icon;

	public static Sprite 嫦娥神通icon;

	public static Sprite 杨戬神通icon;

	public static Sprite 妲己神通icon;

	public static Sprite 牛魔王神通icon;

	public static Sprite 哪吒神通icon;

	public static Sprite 孙悟空神通icon;

	public static Sprite 碧霄神通icon;

	public static Sprite 琼霄神通icon;

	public static Sprite 羲和神通icon;

	public static Sprite 常羲神通icon;

	public static Sprite 后羿神通icon;

	public static Sprite 云霄神通icon;

	public static Sprite 女娲神通icon;

	public static Sprite 老子神通icon;

	public static Sprite 通天神通icon;

	public static Sprite 元始神通icon;

	public static Sprite 鸿钧神通icon;

	public static Sprite 盘古神通icon;

	public static Sprite 丹童神通横幅;

	public static Sprite 土地神通横幅;

	public static Sprite 河伯神通横幅;

	public static Sprite 瑶池仙女神通横幅;

	public static Sprite 石敢当神通横幅;

	public static Sprite 玄女神通横幅;

	public static Sprite 龟丞相神通横幅;

	public static Sprite 太白金星神通横幅;

	public static Sprite 多闻天王神通横幅;

	public static Sprite 广目天王神通横幅;

	public static Sprite 雷震子神通横幅;

	public static Sprite 月老神通横幅;

	public static Sprite 嫦娥神通横幅;

	public static Sprite 杨戬神通横幅;

	public static Sprite 妲己神通横幅;

	public static Sprite 牛魔王神通横幅;

	public static Sprite 哪吒神通横幅;

	public static Sprite 孙悟空神通横幅;

	public static Sprite 碧霄神通横幅;

	public static Sprite 琼霄神通横幅;

	public static Sprite 羲和神通横幅;

	public static Sprite 常羲神通横幅;

	public static Sprite 后羿神通横幅;

	public static Sprite 云霄神通横幅;

	public static Sprite 女娲神通横幅;

	public static Sprite 老子神通横幅;

	public static Sprite 通天神通横幅;

	public static Sprite 元始神通横幅;

	public static Sprite 鸿钧神通横幅;

	public static Sprite 盘古神通横幅;

	public static Sprite Buff修炼速度白;

	public static Sprite Buff修炼速度绿;

	public static Sprite Buff修炼速度蓝;

	public static Sprite Buff修炼速度紫;

	public static Sprite Buff修炼速度橙;

	public static Sprite Buff修炼速度粉;

	public static Sprite Buff修炼速度红;

	public static Sprite Buff修炼速度彩;

	public static Sprite Buff掉宝率白;

	public static Sprite Buff掉宝率绿;

	public static Sprite Buff掉宝率蓝;

	public static Sprite Buff掉宝率紫;

	public static Sprite Buff掉宝率橙;

	public static Sprite Buff掉宝率粉;

	public static Sprite Buff掉宝率红;

	public static Sprite Buff掉宝率彩;

	public static Sprite 加号背景框1;

	public static Sprite 丹方火焰伤害白;

	public static Sprite 丹方火焰伤害绿;

	public static Sprite 丹方火焰伤害蓝;

	public static Sprite 丹方火焰伤害紫;

	public static Sprite 丹方火焰伤害橙;

	public static Sprite 丹方火焰伤害粉;

	public static Sprite 丹方火焰伤害红;

	public static Sprite 丹方火焰伤害彩;

	public static Sprite 丹方冰霜伤害白;

	public static Sprite 丹方冰霜伤害绿;

	public static Sprite 丹方冰霜伤害蓝;

	public static Sprite 丹方冰霜伤害紫;

	public static Sprite 丹方冰霜伤害橙;

	public static Sprite 丹方冰霜伤害粉;

	public static Sprite 丹方冰霜伤害红;

	public static Sprite 丹方冰霜伤害彩;

	public static Sprite 丹方雷电伤害白;

	public static Sprite 丹方雷电伤害绿;

	public static Sprite 丹方雷电伤害蓝;

	public static Sprite 丹方雷电伤害紫;

	public static Sprite 丹方雷电伤害橙;

	public static Sprite 丹方雷电伤害粉;

	public static Sprite 丹方雷电伤害红;

	public static Sprite 丹方雷电伤害彩;

	public static Sprite 丹方黑暗伤害白;

	public static Sprite 丹方黑暗伤害绿;

	public static Sprite 丹方黑暗伤害蓝;

	public static Sprite 丹方黑暗伤害紫;

	public static Sprite 丹方黑暗伤害橙;

	public static Sprite 丹方黑暗伤害粉;

	public static Sprite 丹方黑暗伤害红;

	public static Sprite 丹方黑暗伤害彩;

	public static Sprite 丹方物理伤害白;

	public static Sprite 丹方物理伤害绿;

	public static Sprite 丹方物理伤害蓝;

	public static Sprite 丹方物理伤害紫;

	public static Sprite 丹方物理伤害橙;

	public static Sprite 丹方物理伤害粉;

	public static Sprite 丹方物理伤害红;

	public static Sprite 丹方物理伤害彩;

	public static Sprite 丹方战士伤害白;

	public static Sprite 丹方战士伤害绿;

	public static Sprite 丹方战士伤害蓝;

	public static Sprite 丹方战士伤害紫;

	public static Sprite 丹方战士伤害橙;

	public static Sprite 丹方战士伤害粉;

	public static Sprite 丹方战士伤害红;

	public static Sprite 丹方战士伤害彩;

	public static Sprite 丹方法师伤害白;

	public static Sprite 丹方法师伤害绿;

	public static Sprite 丹方法师伤害蓝;

	public static Sprite 丹方法师伤害紫;

	public static Sprite 丹方法师伤害橙;

	public static Sprite 丹方法师伤害粉;

	public static Sprite 丹方法师伤害红;

	public static Sprite 丹方法师伤害彩;

	public static Sprite 丹方射手伤害白;

	public static Sprite 丹方射手伤害绿;

	public static Sprite 丹方射手伤害蓝;

	public static Sprite 丹方射手伤害紫;

	public static Sprite 丹方射手伤害橙;

	public static Sprite 丹方射手伤害粉;

	public static Sprite 丹方射手伤害红;

	public static Sprite 丹方射手伤害彩;

	public static Sprite 丹方控制伤害白;

	public static Sprite 丹方控制伤害绿;

	public static Sprite 丹方控制伤害蓝;

	public static Sprite 丹方控制伤害紫;

	public static Sprite 丹方控制伤害橙;

	public static Sprite 丹方控制伤害粉;

	public static Sprite 丹方控制伤害红;

	public static Sprite 丹方控制伤害彩;

	public static Sprite 丹方辅助伤害白;

	public static Sprite 丹方辅助伤害绿;

	public static Sprite 丹方辅助伤害蓝;

	public static Sprite 丹方辅助伤害紫;

	public static Sprite 丹方辅助伤害橙;

	public static Sprite 丹方辅助伤害粉;

	public static Sprite 丹方辅助伤害红;

	public static Sprite 丹方辅助伤害彩;

	public static Sprite 丹方最终伤害白;

	public static Sprite 丹方最终伤害绿;

	public static Sprite 丹方最终伤害蓝;

	public static Sprite 丹方最终伤害紫;

	public static Sprite 丹方最终伤害橙;

	public static Sprite 丹方最终伤害粉;

	public static Sprite 丹方最终伤害红;

	public static Sprite 丹方最终伤害彩;

	public static Sprite 丹方修炼速度白;

	public static Sprite 丹方修炼速度绿;

	public static Sprite 丹方修炼速度蓝;

	public static Sprite 丹方修炼速度紫;

	public static Sprite 丹方修炼速度橙;

	public static Sprite 丹方修炼速度粉;

	public static Sprite 丹方修炼速度红;

	public static Sprite 丹方修炼速度彩;

	public static Sprite 丹方掉宝率白;

	public static Sprite 丹方掉宝率绿;

	public static Sprite 丹方掉宝率蓝;

	public static Sprite 丹方掉宝率紫;

	public static Sprite 丹方掉宝率橙;

	public static Sprite 丹方掉宝率粉;

	public static Sprite 丹方掉宝率红;

	public static Sprite 丹方掉宝率彩;

	public static Sprite 丹方英雄暴击伤害白;

	public static Sprite 丹方英雄暴击伤害绿;

	public static Sprite 丹方英雄暴击伤害蓝;

	public static Sprite 丹方英雄暴击伤害紫;

	public static Sprite 丹方英雄暴击伤害橙;

	public static Sprite 丹方英雄暴击伤害粉;

	public static Sprite 丹方英雄暴击伤害红;

	public static Sprite 丹方英雄暴击伤害彩;

	public static Sprite 丹方加跟脚白;

	public static Sprite 丹方加跟脚绿;

	public static Sprite 丹方加跟脚蓝;

	public static Sprite 丹方加跟脚紫;

	public static Sprite 丹方加跟脚橙;

	public static Sprite 丹方加跟脚粉;

	public static Sprite 丹方加跟脚红;

	public static Sprite 丹方加跟脚彩;

	public static Sprite 丹方英雄火焰伤害白;

	public static Sprite 丹方英雄火焰伤害绿;

	public static Sprite 丹方英雄火焰伤害蓝;

	public static Sprite 丹方英雄火焰伤害紫;

	public static Sprite 丹方英雄火焰伤害橙;

	public static Sprite 丹方英雄火焰伤害粉;

	public static Sprite 丹方英雄火焰伤害红;

	public static Sprite 丹方英雄火焰伤害彩;

	public static Sprite 丹方英雄冰霜伤害白;

	public static Sprite 丹方英雄冰霜伤害绿;

	public static Sprite 丹方英雄冰霜伤害蓝;

	public static Sprite 丹方英雄冰霜伤害紫;

	public static Sprite 丹方英雄冰霜伤害橙;

	public static Sprite 丹方英雄冰霜伤害粉;

	public static Sprite 丹方英雄冰霜伤害红;

	public static Sprite 丹方英雄冰霜伤害彩;

	public static Sprite 丹方英雄雷电伤害白;

	public static Sprite 丹方英雄雷电伤害绿;

	public static Sprite 丹方英雄雷电伤害蓝;

	public static Sprite 丹方英雄雷电伤害紫;

	public static Sprite 丹方英雄雷电伤害橙;

	public static Sprite 丹方英雄雷电伤害粉;

	public static Sprite 丹方英雄雷电伤害红;

	public static Sprite 丹方英雄雷电伤害彩;

	public static Sprite 丹方英雄黑暗伤害白;

	public static Sprite 丹方英雄黑暗伤害绿;

	public static Sprite 丹方英雄黑暗伤害蓝;

	public static Sprite 丹方英雄黑暗伤害紫;

	public static Sprite 丹方英雄黑暗伤害橙;

	public static Sprite 丹方英雄黑暗伤害粉;

	public static Sprite 丹方英雄黑暗伤害红;

	public static Sprite 丹方英雄黑暗伤害彩;

	public static Sprite 丹方英雄物理伤害白;

	public static Sprite 丹方英雄物理伤害绿;

	public static Sprite 丹方英雄物理伤害蓝;

	public static Sprite 丹方英雄物理伤害紫;

	public static Sprite 丹方英雄物理伤害橙;

	public static Sprite 丹方英雄物理伤害粉;

	public static Sprite 丹方英雄物理伤害红;

	public static Sprite 丹方英雄物理伤害彩;

	public static Sprite 丹方英雄战士伤害白;

	public static Sprite 丹方英雄战士伤害绿;

	public static Sprite 丹方英雄战士伤害蓝;

	public static Sprite 丹方英雄战士伤害紫;

	public static Sprite 丹方英雄战士伤害橙;

	public static Sprite 丹方英雄战士伤害粉;

	public static Sprite 丹方英雄战士伤害红;

	public static Sprite 丹方英雄战士伤害彩;

	public static Sprite 丹方英雄法师伤害白;

	public static Sprite 丹方英雄法师伤害绿;

	public static Sprite 丹方英雄法师伤害蓝;

	public static Sprite 丹方英雄法师伤害紫;

	public static Sprite 丹方英雄法师伤害橙;

	public static Sprite 丹方英雄法师伤害粉;

	public static Sprite 丹方英雄法师伤害红;

	public static Sprite 丹方英雄法师伤害彩;

	public static Sprite 丹方英雄射手伤害白;

	public static Sprite 丹方英雄射手伤害绿;

	public static Sprite 丹方英雄射手伤害蓝;

	public static Sprite 丹方英雄射手伤害紫;

	public static Sprite 丹方英雄射手伤害橙;

	public static Sprite 丹方英雄射手伤害粉;

	public static Sprite 丹方英雄射手伤害红;

	public static Sprite 丹方英雄射手伤害彩;

	public static Sprite 丹方英雄控制伤害白;

	public static Sprite 丹方英雄控制伤害绿;

	public static Sprite 丹方英雄控制伤害蓝;

	public static Sprite 丹方英雄控制伤害紫;

	public static Sprite 丹方英雄控制伤害橙;

	public static Sprite 丹方英雄控制伤害粉;

	public static Sprite 丹方英雄控制伤害红;

	public static Sprite 丹方英雄控制伤害彩;

	public static Sprite 丹方英雄辅助伤害白;

	public static Sprite 丹方英雄辅助伤害绿;

	public static Sprite 丹方英雄辅助伤害蓝;

	public static Sprite 丹方英雄辅助伤害紫;

	public static Sprite 丹方英雄辅助伤害橙;

	public static Sprite 丹方英雄辅助伤害粉;

	public static Sprite 丹方英雄辅助伤害红;

	public static Sprite 丹方英雄辅助伤害彩;

	public static Sprite 丹方英雄最终伤害白;

	public static Sprite 丹方英雄最终伤害绿;

	public static Sprite 丹方英雄最终伤害蓝;

	public static Sprite 丹方英雄最终伤害紫;

	public static Sprite 丹方英雄最终伤害橙;

	public static Sprite 丹方英雄最终伤害粉;

	public static Sprite 丹方英雄最终伤害红;

	public static Sprite 丹方英雄最终伤害彩;

	public static Sprite 火焰伤害白;

	public static Sprite 火焰伤害绿;

	public static Sprite 火焰伤害蓝;

	public static Sprite 火焰伤害紫;

	public static Sprite 火焰伤害橙;

	public static Sprite 火焰伤害粉;

	public static Sprite 火焰伤害红;

	public static Sprite 火焰伤害彩;

	public static Sprite 冰霜伤害白;

	public static Sprite 冰霜伤害绿;

	public static Sprite 冰霜伤害蓝;

	public static Sprite 冰霜伤害紫;

	public static Sprite 冰霜伤害橙;

	public static Sprite 冰霜伤害粉;

	public static Sprite 冰霜伤害红;

	public static Sprite 冰霜伤害彩;

	public static Sprite 雷电伤害白;

	public static Sprite 雷电伤害绿;

	public static Sprite 雷电伤害蓝;

	public static Sprite 雷电伤害紫;

	public static Sprite 雷电伤害橙;

	public static Sprite 雷电伤害粉;

	public static Sprite 雷电伤害红;

	public static Sprite 雷电伤害彩;

	public static Sprite 黑暗伤害白;

	public static Sprite 黑暗伤害绿;

	public static Sprite 黑暗伤害蓝;

	public static Sprite 黑暗伤害紫;

	public static Sprite 黑暗伤害橙;

	public static Sprite 黑暗伤害粉;

	public static Sprite 黑暗伤害红;

	public static Sprite 黑暗伤害彩;

	public static Sprite 物理伤害白;

	public static Sprite 物理伤害绿;

	public static Sprite 物理伤害蓝;

	public static Sprite 物理伤害紫;

	public static Sprite 物理伤害橙;

	public static Sprite 物理伤害粉;

	public static Sprite 物理伤害红;

	public static Sprite 物理伤害彩;

	public static Sprite 战士伤害白;

	public static Sprite 战士伤害绿;

	public static Sprite 战士伤害蓝;

	public static Sprite 战士伤害紫;

	public static Sprite 战士伤害橙;

	public static Sprite 战士伤害粉;

	public static Sprite 战士伤害红;

	public static Sprite 战士伤害彩;

	public static Sprite 法师伤害白;

	public static Sprite 法师伤害绿;

	public static Sprite 法师伤害蓝;

	public static Sprite 法师伤害紫;

	public static Sprite 法师伤害橙;

	public static Sprite 法师伤害粉;

	public static Sprite 法师伤害红;

	public static Sprite 法师伤害彩;

	public static Sprite 射手伤害白;

	public static Sprite 射手伤害绿;

	public static Sprite 射手伤害蓝;

	public static Sprite 射手伤害紫;

	public static Sprite 射手伤害橙;

	public static Sprite 射手伤害粉;

	public static Sprite 射手伤害红;

	public static Sprite 射手伤害彩;

	public static Sprite 控制伤害白;

	public static Sprite 控制伤害绿;

	public static Sprite 控制伤害蓝;

	public static Sprite 控制伤害紫;

	public static Sprite 控制伤害橙;

	public static Sprite 控制伤害粉;

	public static Sprite 控制伤害红;

	public static Sprite 控制伤害彩;

	public static Sprite 辅助伤害白;

	public static Sprite 辅助伤害绿;

	public static Sprite 辅助伤害蓝;

	public static Sprite 辅助伤害紫;

	public static Sprite 辅助伤害橙;

	public static Sprite 辅助伤害粉;

	public static Sprite 辅助伤害红;

	public static Sprite 辅助伤害彩;

	public static Sprite 最终伤害白;

	public static Sprite 最终伤害绿;

	public static Sprite 最终伤害蓝;

	public static Sprite 最终伤害紫;

	public static Sprite 最终伤害橙;

	public static Sprite 最终伤害粉;

	public static Sprite 最终伤害红;

	public static Sprite 最终伤害彩;

	public static Sprite 修炼速度白;

	public static Sprite 修炼速度绿;

	public static Sprite 修炼速度蓝;

	public static Sprite 修炼速度紫;

	public static Sprite 修炼速度橙;

	public static Sprite 修炼速度粉;

	public static Sprite 修炼速度红;

	public static Sprite 修炼速度彩;

	public static Sprite 掉宝率白;

	public static Sprite 掉宝率绿;

	public static Sprite 掉宝率蓝;

	public static Sprite 掉宝率紫;

	public static Sprite 掉宝率橙;

	public static Sprite 掉宝率粉;

	public static Sprite 掉宝率红;

	public static Sprite 掉宝率彩;

	public static Sprite 英雄暴击伤害白;

	public static Sprite 英雄暴击伤害绿;

	public static Sprite 英雄暴击伤害蓝;

	public static Sprite 英雄暴击伤害紫;

	public static Sprite 英雄暴击伤害橙;

	public static Sprite 英雄暴击伤害粉;

	public static Sprite 英雄暴击伤害红;

	public static Sprite 英雄暴击伤害彩;

	public static Sprite 加跟脚白;

	public static Sprite 加跟脚绿;

	public static Sprite 加跟脚蓝;

	public static Sprite 加跟脚紫;

	public static Sprite 加跟脚橙;

	public static Sprite 加跟脚粉;

	public static Sprite 加跟脚红;

	public static Sprite 加跟脚彩;

	public static Sprite 英雄火焰伤害白;

	public static Sprite 英雄火焰伤害绿;

	public static Sprite 英雄火焰伤害蓝;

	public static Sprite 英雄火焰伤害紫;

	public static Sprite 英雄火焰伤害橙;

	public static Sprite 英雄火焰伤害粉;

	public static Sprite 英雄火焰伤害红;

	public static Sprite 英雄火焰伤害彩;

	public static Sprite 英雄冰霜伤害白;

	public static Sprite 英雄冰霜伤害绿;

	public static Sprite 英雄冰霜伤害蓝;

	public static Sprite 英雄冰霜伤害紫;

	public static Sprite 英雄冰霜伤害橙;

	public static Sprite 英雄冰霜伤害粉;

	public static Sprite 英雄冰霜伤害红;

	public static Sprite 英雄冰霜伤害彩;

	public static Sprite 英雄雷电伤害白;

	public static Sprite 英雄雷电伤害绿;

	public static Sprite 英雄雷电伤害蓝;

	public static Sprite 英雄雷电伤害紫;

	public static Sprite 英雄雷电伤害橙;

	public static Sprite 英雄雷电伤害粉;

	public static Sprite 英雄雷电伤害红;

	public static Sprite 英雄雷电伤害彩;

	public static Sprite 英雄黑暗伤害白;

	public static Sprite 英雄黑暗伤害绿;

	public static Sprite 英雄黑暗伤害蓝;

	public static Sprite 英雄黑暗伤害紫;

	public static Sprite 英雄黑暗伤害橙;

	public static Sprite 英雄黑暗伤害粉;

	public static Sprite 英雄黑暗伤害红;

	public static Sprite 英雄黑暗伤害彩;

	public static Sprite 英雄物理伤害白;

	public static Sprite 英雄物理伤害绿;

	public static Sprite 英雄物理伤害蓝;

	public static Sprite 英雄物理伤害紫;

	public static Sprite 英雄物理伤害橙;

	public static Sprite 英雄物理伤害粉;

	public static Sprite 英雄物理伤害红;

	public static Sprite 英雄物理伤害彩;

	public static Sprite 英雄战士伤害白;

	public static Sprite 英雄战士伤害绿;

	public static Sprite 英雄战士伤害蓝;

	public static Sprite 英雄战士伤害紫;

	public static Sprite 英雄战士伤害橙;

	public static Sprite 英雄战士伤害粉;

	public static Sprite 英雄战士伤害红;

	public static Sprite 英雄战士伤害彩;

	public static Sprite 英雄法师伤害白;

	public static Sprite 英雄法师伤害绿;

	public static Sprite 英雄法师伤害蓝;

	public static Sprite 英雄法师伤害紫;

	public static Sprite 英雄法师伤害橙;

	public static Sprite 英雄法师伤害粉;

	public static Sprite 英雄法师伤害红;

	public static Sprite 英雄法师伤害彩;

	public static Sprite 英雄射手伤害白;

	public static Sprite 英雄射手伤害绿;

	public static Sprite 英雄射手伤害蓝;

	public static Sprite 英雄射手伤害紫;

	public static Sprite 英雄射手伤害橙;

	public static Sprite 英雄射手伤害粉;

	public static Sprite 英雄射手伤害红;

	public static Sprite 英雄射手伤害彩;

	public static Sprite 英雄控制伤害白;

	public static Sprite 英雄控制伤害绿;

	public static Sprite 英雄控制伤害蓝;

	public static Sprite 英雄控制伤害紫;

	public static Sprite 英雄控制伤害橙;

	public static Sprite 英雄控制伤害粉;

	public static Sprite 英雄控制伤害红;

	public static Sprite 英雄控制伤害彩;

	public static Sprite 英雄辅助伤害白;

	public static Sprite 英雄辅助伤害绿;

	public static Sprite 英雄辅助伤害蓝;

	public static Sprite 英雄辅助伤害紫;

	public static Sprite 英雄辅助伤害橙;

	public static Sprite 英雄辅助伤害粉;

	public static Sprite 英雄辅助伤害红;

	public static Sprite 英雄辅助伤害彩;

	public static Sprite 英雄最终伤害白;

	public static Sprite 英雄最终伤害绿;

	public static Sprite 英雄最终伤害蓝;

	public static Sprite 英雄最终伤害紫;

	public static Sprite 英雄最终伤害橙;

	public static Sprite 英雄最终伤害粉;

	public static Sprite 英雄最终伤害红;

	public static Sprite 英雄最终伤害彩;

	public static Sprite 金银花蕊白;

	public static Sprite 金银花蕊绿;

	public static Sprite 金银花蕊蓝;

	public static Sprite 金银花蕊紫;

	public static Sprite 金银花蕊橙;

	public static Sprite 金银花蕊粉;

	public static Sprite 金银花蕊红;

	public static Sprite 金银花蕊彩;

	public static Sprite 马兜铃果白;

	public static Sprite 马兜铃果绿;

	public static Sprite 马兜铃果蓝;

	public static Sprite 马兜铃果紫;

	public static Sprite 马兜铃果橙;

	public static Sprite 马兜铃果粉;

	public static Sprite 马兜铃果红;

	public static Sprite 马兜铃果彩;

	public static Sprite 四叶参根白;

	public static Sprite 四叶参根绿;

	public static Sprite 四叶参根蓝;

	public static Sprite 四叶参根紫;

	public static Sprite 四叶参根橙;

	public static Sprite 四叶参根粉;

	public static Sprite 四叶参根红;

	public static Sprite 四叶参根彩;

	public static Sprite 千年雪莲白;

	public static Sprite 千年雪莲绿;

	public static Sprite 千年雪莲蓝;

	public static Sprite 千年雪莲紫;

	public static Sprite 千年雪莲橙;

	public static Sprite 千年雪莲粉;

	public static Sprite 千年雪莲红;

	public static Sprite 千年雪莲彩;

	public static Sprite 回春草白;

	public static Sprite 回春草绿;

	public static Sprite 回春草蓝;

	public static Sprite 回春草紫;

	public static Sprite 回春草橙;

	public static Sprite 回春草粉;

	public static Sprite 回春草红;

	public static Sprite 回春草彩;

	public static Sprite 补血花白;

	public static Sprite 补血花绿;

	public static Sprite 补血花蓝;

	public static Sprite 补血花紫;

	public static Sprite 补血花橙;

	public static Sprite 补血花粉;

	public static Sprite 补血花红;

	public static Sprite 补血花彩;

	public static Sprite 龙纹草白;

	public static Sprite 龙纹草绿;

	public static Sprite 龙纹草蓝;

	public static Sprite 龙纹草紫;

	public static Sprite 龙纹草橙;

	public static Sprite 龙纹草粉;

	public static Sprite 龙纹草红;

	public static Sprite 龙纹草彩;

	public static Sprite 九曲黄泉草白;

	public static Sprite 九曲黄泉草绿;

	public static Sprite 九曲黄泉草蓝;

	public static Sprite 九曲黄泉草紫;

	public static Sprite 九曲黄泉草橙;

	public static Sprite 九曲黄泉草粉;

	public static Sprite 九曲黄泉草红;

	public static Sprite 九曲黄泉草彩;

	public static Sprite 千幻蝶恋花白;

	public static Sprite 千幻蝶恋花绿;

	public static Sprite 千幻蝶恋花蓝;

	public static Sprite 千幻蝶恋花紫;

	public static Sprite 千幻蝶恋花橙;

	public static Sprite 千幻蝶恋花粉;

	public static Sprite 千幻蝶恋花红;

	public static Sprite 千幻蝶恋花彩;

	public static Sprite 聚灵凝神叶白;

	public static Sprite 聚灵凝神叶绿;

	public static Sprite 聚灵凝神叶蓝;

	public static Sprite 聚灵凝神叶紫;

	public static Sprite 聚灵凝神叶橙;

	public static Sprite 聚灵凝神叶粉;

	public static Sprite 聚灵凝神叶红;

	public static Sprite 聚灵凝神叶彩;

	public static Sprite 最终伤害;

	public static Sprite 冷却缩减;

	public static Sprite 全元素增伤;

	public static Sprite 元素人人为我;

	public static Sprite 元素我为人人;

	public static Sprite 全职业增伤;

	public static Sprite 职业人人为我;

	public static Sprite 职业我为人人;

	public static Sprite 暴击爆伤;

	public static Sprite 二次暴击;

	public static Sprite 轮回次数加伤;

	public static Sprite 轮回系数;

	public static Sprite 时间流速加快;

	public static Sprite 练气;

	public static Sprite 筑基;

	public static Sprite 金丹;

	public static Sprite 元婴;

	public static Sprite 化神;

	public static Sprite 合体;

	public static Sprite 大乘;

	public static Sprite 天仙;

	public static Sprite 玄仙;

	public static Sprite 金仙;

	public static Sprite 太乙金仙;

	public static Sprite 大罗金仙;

	public static Sprite 准圣;

	public static Sprite 圣人;

	public static Sprite 天道圣人;

	public static Sprite 大道圣人;

	public static Sprite 混元圣人;

	public static Sprite 仙石精华;
	public static Sprite 符箓;

	public static Sprite 法器粉尘;

	public static Sprite 古朴按钮亮;

	public static Sprite 古朴按钮暗;

	public static Sprite 按钮黑;

	public static Sprite 按钮白;

	public static Sprite 孔背景框;

	public static Dictionary<仙石Type, Sprite[]> 仙石SpriteCache = new Dictionary<仙石Type, Sprite[]>();

	public static Dictionary<丹药Type, Sprite[]> 丹药SpriteCache = new Dictionary<丹药Type, Sprite[]>();

	public static Dictionary<丹药Type, Sprite[]> 丹方SpriteCache = new Dictionary<丹药Type, Sprite[]>();

	public static Dictionary<法器Type, Sprite[]> 法器SpriteCache = new Dictionary<法器Type, Sprite[]>();

	public static Dictionary<法器材料Type, Sprite[]> 材料SpriteCache = new Dictionary<法器材料Type, Sprite[]>();

	public static Sprite 青木狼;

	public static Sprite 铁背龟;

	public static Sprite 荆棘猿;

	public static Sprite 千年树精;

	public static Sprite 熔岩蜥;

	public static Sprite 火鸦;

	public static Sprite 炎晶巨人;

	public static Sprite 地火蛟;

	public static Sprite 怨魂蝶;

	public static Sprite 食骨鳄;

	public static Sprite 无面鬼;

	public static Sprite 九幽尸王;

	public static Sprite 罡风鹫;

	public static Sprite 裂空蝎;

	public static Sprite 虚影兽;

	public static Sprite 双首海蛇;

	public static Sprite 幻鳞鱼;

	public static Sprite 铁钳蟹;

	public static Sprite 万象鲸;

	public static Sprite 饕餮;

	public static Sprite 云纹兽;

	public static Sprite 星光蝶;

	public static Sprite 朱雀;

	public static Sprite 白虎;

	public static Sprite 仙灵鹤;

	public static Sprite 玉兔精;

	public static Sprite 朱厌;

	public static Sprite 应龙;

	public static Sprite 虚空兽;

	public static Sprite 混沌兽;

	public static Sprite 归墟古凤;

	public static Sprite 归墟古龙;

	public static Sprite 道纹甲虫;

	public static Sprite 混沌蝠;

	public static Sprite 梼杌;

	public static Sprite 霸下;

	public static Sprite 玄黄蜉蝣;

	public static Sprite 剑齿虎;

	public static Sprite 混元兽;

	public static Sprite 道胎灵童;

	public static Sprite 青丘白狐;

	public static Sprite 青丘黑狐;

	public static Sprite 白泽;

	public static Sprite 九尾狐;

	public static Sprite 远古巨兽;

	public static Sprite 法则之兽;

	public static Sprite 凤凰;

	public static Sprite 真龙;

	public static Sprite 远古凶兽;

	public static Sprite 远古大蛇;

	public static Sprite 穷奇;

	public static Sprite 麒麟;

	public static Sprite 先天魔神;

	public static Sprite 混沌巨兽;

	public static Sprite 劫兽;

	public static Sprite 混沌之眼;

	public static Sprite 归墟古兽;

	public static Sprite 时空扭曲者;

	public static Sprite 混沌古兽;

	public static Sprite 永恒之门;

	public static Sprite 石皮野猪;

	public static Sprite 铁羽麻雀;

	public static Sprite 裂蹄蛮牛;

	public static Sprite 风吼应龙;

	public static Sprite 棘背豪猪;

	public static Sprite 赤眼乌鸦;

	public static Sprite 碎岩巨蜥;

	public static Sprite 雷翼飞廉;

	public static Sprite 甲壳穿山;

	public static Sprite 毒牙田鼠;

	public static Sprite 震地巨蟾;

	public static Sprite 冰晶玄龟;

	public static Sprite 骨刺刺猬;

	public static Sprite 火羽雉鸡;

	public static Sprite 熔岩巨蟒;

	public static Sprite 双首炎蟒;

	public static Sprite 铜鳞鲤鱼;

	public static Sprite 铁爪鹰隼;

	public static Sprite 金刚巨猿;

	public static Sprite 紫电麒麟;

	public static Sprite 青面狼妖;

	public static Sprite 赤尾狐精;

	public static Sprite 三眼毒蟾;

	public static Sprite 九尾天狐;

	public static Sprite 黑风蛇妖;

	public static Sprite 金瞳猫妖;

	public static Sprite 四臂魔猿;

	public static Sprite 七首蛟龙;

	public static Sprite 碧磷蝎精;

	public static Sprite 霜白蛛妖;

	public static Sprite 六翼蜈蚣;

	public static Sprite 八足火蛛;

	public static Sprite 黄沙鼠妖;

	public static Sprite 紫电貂精;

	public static Sprite 双头狼王;

	public static Sprite 金翅大鹏;

	public static Sprite 赤焰蚁精;

	public static Sprite 寒冰蝶妖;

	public static Sprite 五色毒蟾;

	public static Sprite 玄冥巨蟒;

	public static Sprite 噬骨秃鹫;

	public static Sprite 腐肉豺狼;

	public static Sprite 血瞳巨人;

	public static Sprite 三头地狱犬;

	public static Sprite 丧魂幽灵;

	public static Sprite 碎骨骷髅;

	public static Sprite 尸煞尸王;

	public static Sprite 六臂夜叉;

	public static Sprite 怨气怨灵;

	public static Sprite 诅咒木偶;

	public static Sprite 嗜血蝠王;

	public static Sprite 九婴凶蛇;

	public static Sprite 毒雾瘴精;

	public static Sprite 枯木树妖;

	public static Sprite 熔岩巨人;

	public static Sprite 赤地旱魃;

	public static Sprite 暗影影魔;

	public static Sprite 蚀金蚁群;

	public static Sprite 暴风巨鹏;

	public static Sprite 吞天朱厌;

	public static Sprite 雷霆石像;

	public static Sprite 寒冰雕像;

	public static Sprite 烈焰守护者;

	public static Sprite 混沌饕餮;

	public static Sprite 黄金剑狮;

	public static Sprite 月影毒狼;

	public static Sprite 星辰守护者;

	public static Sprite 太极鲲鹏;

	public static Sprite 地脉石灵;

	public static Sprite 天罡星傀;

	public static Sprite 时空撕裂者;

	public static Sprite 烛龙九阴;

	public static Sprite 虚无吞噬兽;

	public static Sprite 混沌畸变体;

	public static Sprite 轮回审判官;

	public static Sprite 魔化盘古;

	public static Sprite 因果裁决者;

	public static Sprite 终末湮灭虫;

	public static Sprite 命运编织者;

	public static Sprite 混沌道尊;

	public static Sprite 藤蔓猴;

	public static Sprite 木灵蝶;

	public static Sprite 千年树妖;

	public static Sprite 青木蛟;

	public static Sprite 火岩虫;

	public static Sprite 熔岩火蜥;

	public static Sprite 炎髓魔猿;

	public static Sprite 火山兽;

	public static Sprite 黑风貂;

	public static Sprite 浮空水母;

	public static Sprite 黑风双煞;

	public static Sprite 黑风老妖;

	public static Sprite 水形怪;

	public static Sprite 深渊鮟鱇;

	public static Sprite 玄水毒蛟;

	public static Sprite 玄水兽;

	public static Sprite 雷纹蛛;

	public static Sprite 雷灵球;

	public static Sprite 紫雷夔牛;

	public static Sprite 紫雷兽;

	public static Sprite 白骨兵;

	public static Sprite 噬魂鸦;

	public static Sprite 白骨将;

	public static Sprite 白骨兽;

	public static Sprite 金甲傀;

	public static Sprite 戈刃灵;

	public static Sprite 金戈将;

	public static Sprite 金戈兽;

	public static Sprite 幻梦蝶;

	public static Sprite 幻梦虫;

	public static Sprite 幻梦妖;

	public static Sprite 幻梦兽;

	public static Sprite 混沌虫;

	public static Sprite 吞噬兽;

	public static Sprite 混沌魔将;

	public static Sprite 混沌兽王;

	public static Sprite 天道卫;

	public static Sprite 造化灵;

	public static Sprite 天道将;

	public static Sprite 天道兽;

	public static Sprite 练气白;

	public static Sprite 练气绿;

	public static Sprite 练气蓝;

	public static Sprite 练气紫;

	public static Sprite 练气橙;

	public static Sprite 练气粉;

	public static Sprite 练气红;

	public static Sprite 练气彩;

	public static Sprite 筑基白;

	public static Sprite 筑基绿;

	public static Sprite 筑基蓝;

	public static Sprite 筑基紫;

	public static Sprite 筑基橙;

	public static Sprite 筑基粉;

	public static Sprite 筑基红;

	public static Sprite 筑基彩;

	public static Sprite 金丹白;

	public static Sprite 金丹绿;

	public static Sprite 金丹蓝;

	public static Sprite 金丹紫;

	public static Sprite 金丹橙;

	public static Sprite 金丹粉;

	public static Sprite 金丹红;

	public static Sprite 金丹彩;

	public static Sprite 元婴白;

	public static Sprite 元婴绿;

	public static Sprite 元婴蓝;

	public static Sprite 元婴紫;

	public static Sprite 元婴橙;

	public static Sprite 元婴粉;

	public static Sprite 元婴红;

	public static Sprite 元婴彩;

	public static Sprite 化神白;

	public static Sprite 化神绿;

	public static Sprite 化神蓝;

	public static Sprite 化神紫;

	public static Sprite 化神橙;

	public static Sprite 化神粉;

	public static Sprite 化神红;

	public static Sprite 化神彩;

	public static Sprite 合体白;

	public static Sprite 合体绿;

	public static Sprite 合体蓝;

	public static Sprite 合体紫;

	public static Sprite 合体橙;

	public static Sprite 合体粉;

	public static Sprite 合体红;

	public static Sprite 合体彩;

	public static Sprite 大乘白;

	public static Sprite 大乘绿;

	public static Sprite 大乘蓝;

	public static Sprite 大乘紫;

	public static Sprite 大乘橙;

	public static Sprite 大乘粉;

	public static Sprite 大乘红;

	public static Sprite 大乘彩;

	public static Sprite 天仙白;

	public static Sprite 天仙绿;

	public static Sprite 天仙蓝;

	public static Sprite 天仙紫;

	public static Sprite 天仙橙;

	public static Sprite 天仙粉;

	public static Sprite 天仙红;

	public static Sprite 天仙彩;

	public static Sprite 玄仙白;

	public static Sprite 玄仙绿;

	public static Sprite 玄仙蓝;

	public static Sprite 玄仙紫;

	public static Sprite 玄仙橙;

	public static Sprite 玄仙粉;

	public static Sprite 玄仙红;

	public static Sprite 玄仙彩;

	public static Sprite 金仙白;

	public static Sprite 金仙绿;

	public static Sprite 金仙蓝;

	public static Sprite 金仙紫;

	public static Sprite 金仙橙;

	public static Sprite 金仙粉;

	public static Sprite 金仙红;

	public static Sprite 金仙彩;

	public static Sprite 太乙金仙白;

	public static Sprite 太乙金仙绿;

	public static Sprite 太乙金仙蓝;

	public static Sprite 太乙金仙紫;

	public static Sprite 太乙金仙橙;

	public static Sprite 太乙金仙粉;

	public static Sprite 太乙金仙红;

	public static Sprite 太乙金仙彩;

	public static Sprite 大罗金仙白;

	public static Sprite 大罗金仙绿;

	public static Sprite 大罗金仙蓝;

	public static Sprite 大罗金仙紫;

	public static Sprite 大罗金仙橙;

	public static Sprite 大罗金仙粉;

	public static Sprite 大罗金仙红;

	public static Sprite 大罗金仙彩;

	public static Sprite 准圣白;

	public static Sprite 准圣绿;

	public static Sprite 准圣蓝;

	public static Sprite 准圣紫;

	public static Sprite 准圣橙;

	public static Sprite 准圣粉;

	public static Sprite 准圣红;

	public static Sprite 准圣彩;

	public static Sprite 圣人白;

	public static Sprite 圣人绿;

	public static Sprite 圣人蓝;

	public static Sprite 圣人紫;

	public static Sprite 圣人橙;

	public static Sprite 圣人粉;

	public static Sprite 圣人红;

	public static Sprite 圣人彩;

	public static Sprite 天道圣人白;

	public static Sprite 天道圣人绿;

	public static Sprite 天道圣人蓝;

	public static Sprite 天道圣人紫;

	public static Sprite 天道圣人橙;

	public static Sprite 天道圣人粉;

	public static Sprite 天道圣人红;

	public static Sprite 天道圣人彩;

	public static Sprite 大道圣人白;

	public static Sprite 大道圣人绿;

	public static Sprite 大道圣人蓝;

	public static Sprite 大道圣人紫;

	public static Sprite 大道圣人橙;

	public static Sprite 大道圣人粉;

	public static Sprite 大道圣人红;

	public static Sprite 大道圣人彩;

	public static Sprite 混元圣人白;

	public static Sprite 混元圣人绿;

	public static Sprite 混元圣人蓝;

	public static Sprite 混元圣人紫;

	public static Sprite 混元圣人橙;

	public static Sprite 混元圣人粉;

	public static Sprite 混元圣人红;

	public static Sprite 混元圣人彩;

	public static Sprite 功法经验;

	public static Sprite 传道背景框彩;

	public static Sprite 传道背景框橙;

	public static Sprite 传道背景框白;

	public static Sprite 传道背景框粉;

	public static Sprite 传道背景框紫;

	public static Sprite 传道背景框红;

	public static Sprite 传道背景框绿;

	public static Sprite 传道背景框蓝;

	public static Sprite 传道icon彩;

	public static Sprite 传道icon橙;

	public static Sprite 传道icon白;

	public static Sprite 传道icon粉;

	public static Sprite 传道icon紫;

	public static Sprite 传道icon红;

	public static Sprite 传道icon绿;

	public static Sprite 传道icon蓝;

	public static Sprite 传道按钮彩;

	public static Sprite 传道按钮橙;

	public static Sprite 传道按钮白;

	public static Sprite 传道按钮粉;

	public static Sprite 传道按钮紫;

	public static Sprite 传道按钮红;

	public static Sprite 传道按钮绿;

	public static Sprite 传道按钮蓝;

	public static Sprite 射手彩;

	public static Sprite 射手橙;

	public static Sprite 射手白;

	public static Sprite 射手粉;

	public static Sprite 射手紫;

	public static Sprite 射手红;

	public static Sprite 射手绿;

	public static Sprite 射手蓝;

	public static Sprite 战士彩;

	public static Sprite 战士橙;

	public static Sprite 战士白;

	public static Sprite 战士粉;

	public static Sprite 战士紫;

	public static Sprite 战士红;

	public static Sprite 战士绿;

	public static Sprite 战士蓝;

	public static Sprite 控制彩;

	public static Sprite 控制橙;

	public static Sprite 控制白;

	public static Sprite 控制粉;

	public static Sprite 控制紫;

	public static Sprite 控制红;

	public static Sprite 控制绿;

	public static Sprite 控制蓝;

	public static Sprite 法师彩;

	public static Sprite 法师橙;

	public static Sprite 法师白;

	public static Sprite 法师粉;

	public static Sprite 法师紫;

	public static Sprite 法师红;

	public static Sprite 法师绿;

	public static Sprite 法师蓝;

	public static Sprite 辅助彩;

	public static Sprite 辅助橙;

	public static Sprite 辅助白;

	public static Sprite 辅助粉;

	public static Sprite 辅助紫;

	public static Sprite 辅助红;

	public static Sprite 辅助绿;

	public static Sprite 辅助蓝;

	public static AudioClip 首领出现;

	public static AudioClip 瑶池;

	public static AudioClip 土地;

	public static AudioClip 丹童;

	public static AudioClip 河伯1;

	public static AudioClip 河伯2;

	public static AudioClip 怪物死亡;

	public static AudioClip 太白金星;

	public static AudioClip 石敢当;

	public static AudioClip 玄女;

	public static AudioClip 龟丞相audio;

	public static AudioClip 哪吒;

	public static AudioClip 孙悟空;

	public static AudioClip 碧霄;

	public static AudioClip 琼霄;

	public static AudioClip 多闻天王;

	public static AudioClip 广目天王;

	public static AudioClip 雷震子;

	public static AudioClip 月老;

	public static AudioClip 嫦娥;

	public static AudioClip 杨戬;

	public static AudioClip 妲己;

	public static AudioClip 牛魔王audio;

	public static AudioClip 羲和;

	public static AudioClip 常羲;

	public static AudioClip 后羿;

	public static AudioClip 云霄;

	public static AudioClip 女娲;

	public static AudioClip 老子;

	public static AudioClip 元始;

	public static AudioClip 通天;

	public static AudioClip 鸿钧audio;

	public static AudioClip 盘古audio;

	public static AudioClip 按钮进入;

	public static AudioClip 按钮点击;

	public static AudioClip 错误;

	public static AudioClip Toggle;

	public static AudioClip 招募;

	public static AudioClip 成功;

	public static Sprite 问号;

	public static Sprite 开始按钮亮;

	public static Sprite 开始按钮暗;

	public static Sprite 倍速按钮亮;

	public static Sprite 倍速按钮暗;

	public static Sprite 羁绊背景框紫;

	public static Sprite 羁绊背景框橙;

	public static Sprite 羁绊背景框粉;

	public static Sprite 羁绊背景框红;

	public static Sprite 羁绊背景框彩;

	public static Sprite 混沌归元;

	public static Sprite 诛仙剑阵;

	public static Sprite 开天辟地;

	public static Sprite 圣德光辉;

	public static Sprite 造化乾坤;

	public static Sprite 菩提风火;

	public static Sprite 天地人;

	public static Sprite 山河七宝;

	public static Sprite 弑神定海;

	public static Sprite 翻海断岳;

	public static Sprite 五行飞仙斩;

	public static Sprite 照落金莲;

	public static Sprite 紫金断岳;

	public static Sprite 五方照落;

	public static Sprite 加号背景框;

	public static Sprite 城墙icon白;

	public static Sprite 城墙icon绿;

	public static Sprite 城墙icon蓝;

	public static Sprite 城墙icon紫;

	public static Sprite 城墙icon橙;

	public static Sprite 城墙icon粉;

	public static Sprite 城墙icon红;

	public static Sprite 城墙icon彩;

	public static Sprite 城墙装备背景框白;

	public static Sprite 城墙装备背景框绿;

	public static Sprite 城墙装备背景框蓝;

	public static Sprite 城墙装备背景框紫;

	public static Sprite 城墙装备背景框橙;

	public static Sprite 城墙装备背景框粉;

	public static Sprite 城墙装备背景框红;

	public static Sprite 城墙装备背景框彩;

	public static Sprite 不动明王阵;

	public static Sprite 不周山柱;

	public static Sprite 不朽魂晶;

	public static Sprite 不死木;

	public static Sprite 不灭玄石;

	public static Sprite 九曲黄河阵;

	public static Sprite 初源露;

	public static Sprite 厚土珠;

	public static Sprite 反伤岩;

	public static Sprite 周天星斗大阵;

	public static Sprite 土灵珠;

	public static Sprite 地髓晶;

	public static Sprite 大道本源;

	public static Sprite 天命罗盘;

	public static Sprite 天机石;

	public static Sprite 天罡石;

	public static Sprite 山河阵盘;

	public static Sprite 星辰沙;

	public static Sprite 星辰铁;

	public static Sprite 永恒之火;

	public static Sprite 混沌磐石;

	public static Sprite 灵兽骨粉;

	public static Sprite 灵石尘;

	public static Sprite 灵藤蔓;

	public static Sprite 玄武石;

	public static Sprite 玄黄之气;

	public static Sprite 百年桃木;

	public static Sprite 蛟龙骨;

	public static Sprite 血琥珀;

	public static Sprite 轮回印记;

	public static Sprite 雷击木;

	public static Sprite 鸿蒙灵根;

	public static Sprite 凌霄宝殿按钮;

	public static Sprite 凌霄宝殿按钮亮;

	public static Sprite 凌霄宝殿按钮暗;

	public static Sprite 混沌虚空格子亮;

	public static Sprite 混沌虚空格子暗;

	public static Sprite 道宝标签紫;

	public static Sprite 道宝标签橙;

	public static Sprite 道宝标签粉;

	public static Sprite 道宝标签红;

	public static Sprite 道宝标签彩;

	public static Sprite 山河社稷图;

	public static Sprite 七宝妙树;

	public static Sprite 天书;

	public static Sprite 地书;

	public static Sprite 弑神枪;

	public static Sprite 冥书;

	public static Sprite 定海神珠;

	public static Sprite 河图洛书;

	public static Sprite 翻天印;

	public static Sprite 紫金葫芦;

	public static Sprite 金蛟剪;

	public static Sprite 斩仙飞刀;

	public static Sprite 五色神光;

	public static Sprite 宝莲灯;

	public static Sprite 落宝金钱;

	public static Sprite 先天五方旗;

	public static Sprite 混沌青莲;

	public static Sprite 造化玉碟;

	public static Sprite 混沌珠;

	public static Sprite 开天斧;

	public static Sprite 盘古幡;

	public static Sprite 混沌钟;

	public static Sprite 诛仙剑;

	public static Sprite 戮仙剑;

	public static Sprite 陷仙剑;

	public static Sprite 绝仙剑;

	public static Sprite 乾坤鼎;

	public static Sprite 菩提妙树;

	public static Sprite 玲珑塔;

	public static Sprite 炼妖壶;

	public static Sprite 女娲石;

	public static Sprite 轩辕剑;

	public static Sprite 玉净瓶;

	public static Sprite 照妖镜;

	public static Sprite 风火轮;

	public static Sprite 如意金箍棒;

	public static Sprite 按钮亮;

	public static Sprite 按钮暗;

	public static Sprite 冰;

	public static Sprite 剑;

	public static Sprite 力;

	public static Sprite 原始;

	public static Sprite 斗;

	public static Sprite 日;

	public static Sprite 月;

	public static Sprite 火;

	public static Sprite 禁;

	public static Sprite 箭;

	public static Sprite 诛仙;

	public static Sprite 造化;

	public static Sprite 道;

	public static Sprite 鸿蒙;

	public static Sprite 品质元神白;

	public static Sprite 品质元神绿;

	public static Sprite 品质元神蓝;

	public static Sprite 品质元神紫;

	public static Sprite 品质元神橙;

	public static Sprite 品质元神粉;

	public static Sprite 品质元神红;

	public static Sprite 品质元神彩;

	public static TMP_ColorGradient 火焰TMP;

	public static TMP_ColorGradient 冰霜TMP;

	public static TMP_ColorGradient 物理TMP;

	public static TMP_ColorGradient 雷电TMP;

	public static TMP_ColorGradient 黑暗TMP;

	public static TMP_ColorGradient 黄TMP;

	public static TMP_ColorGradient 玄TMP;

	public static TMP_ColorGradient 地TMP;

	public static TMP_ColorGradient 天TMP;

	public static TMP_ColorGradient 宇TMP;

	public static TMP_ColorGradient 宙TMP;

	public static TMP_ColorGradient 洪TMP;

	public static TMP_ColorGradient 荒TMP;

	public static Sprite 丹童技能icon;

	public static Sprite 土地技能icon;

	public static Sprite 河伯技能icon;

	public static Sprite 瑶池仙女技能icon;

	public static Sprite 石敢当技能icon;

	public static Sprite 玄女技能icon;

	public static Sprite 龟丞相技能icon;

	public static Sprite 太白金星技能icon;

	public static Sprite 多闻天王技能icon;

	public static Sprite 广目天王技能icon;

	public static Sprite 雷震子技能icon;

	public static Sprite 月老技能icon;

	public static Sprite 嫦娥技能icon;

	public static Sprite 杨戬技能icon;

	public static Sprite 妲己技能icon;

	public static Sprite 牛魔王技能icon;

	public static Sprite 哪吒技能icon;

	public static Sprite 孙悟空技能icon;

	public static Sprite 碧霄技能icon;

	public static Sprite 琼霄技能icon;

	public static Sprite 羲和技能icon;

	public static Sprite 常羲技能icon;

	public static Sprite 后羿技能icon;

	public static Sprite 云霄技能icon;

	public static Sprite 女娲技能icon;

	public static Sprite 老子技能icon;

	public static Sprite 通天技能icon;

	public static Sprite 元始技能icon;

	public static Sprite 鸿钧技能icon;

	public static Sprite 盘古技能icon;

	public static Sprite 物理icon;

	public static Sprite 火焰icon;

	public static Sprite 黑暗icon;

	public static Sprite 雷电icon;

	public static Sprite 冰霜icon;

	public static Sprite 黄;

	public static Sprite 玄;

	public static Sprite 地;

	public static Sprite 天;

	public static Sprite 宇;

	public static Sprite 宙;

	public static Sprite 洪;

	public static Sprite 荒;

	public static Sprite 锁;

	public static Sprite 解锁;

	public static Sprite 强化窗口装备背景框亮;

	public static Sprite 强化窗口装备背景框暗;

	public static Sprite 强化窗口按钮亮;

	public static Sprite 强化窗口按钮暗;

	public static TMP_ColorGradient 灰色TMP;

	public static TMP_ColorGradient 高级招募TMP;

	public static TMP_ColorGradient 纯黄TMP;

	public static Sprite 突破背景凡;

	public static Sprite 突破背景灵;

	public static Sprite 突破背景仙;

	public static Sprite 突破背景圣;

	public static Sprite 突破背景荒;

	public static Sprite 护手白;

	public static Sprite 护手绿;

	public static Sprite 护手蓝;

	public static Sprite 护手紫;

	public static Sprite 护手橙;

	public static Sprite 护手粉;

	public static Sprite 护手红;

	public static Sprite 护手彩;

	public static Sprite 头盔白;

	public static Sprite 头盔绿;

	public static Sprite 头盔蓝;

	public static Sprite 头盔紫;

	public static Sprite 头盔橙;

	public static Sprite 头盔粉;

	public static Sprite 头盔红;

	public static Sprite 头盔彩;

	public static Sprite 项链白;

	public static Sprite 项链绿;

	public static Sprite 项链蓝;

	public static Sprite 项链紫;

	public static Sprite 项链橙;

	public static Sprite 项链粉;

	public static Sprite 项链红;

	public static Sprite 项链彩;

	public static Sprite 戒指白;

	public static Sprite 戒指绿;

	public static Sprite 戒指蓝;

	public static Sprite 戒指紫;

	public static Sprite 戒指橙;

	public static Sprite 戒指粉;

	public static Sprite 戒指红;

	public static Sprite 戒指彩;

	public static Sprite 衣服白;

	public static Sprite 衣服绿;

	public static Sprite 衣服蓝;

	public static Sprite 衣服紫;

	public static Sprite 衣服橙;

	public static Sprite 衣服粉;

	public static Sprite 衣服红;

	public static Sprite 衣服彩;

	public static Sprite 鞋子白;

	public static Sprite 鞋子绿;

	public static Sprite 鞋子蓝;

	public static Sprite 鞋子紫;

	public static Sprite 鞋子橙;

	public static Sprite 鞋子粉;

	public static Sprite 鞋子红;

	public static Sprite 鞋子彩;

	public static Sprite 招募概率按钮亮;

	public static Sprite 招募概率按钮暗;

	public static Sprite 品质标签白;

	public static Sprite 品质标签绿;

	public static Sprite 品质标签蓝;

	public static Sprite 品质标签紫;

	public static Sprite 品质标签橙;

	public static Sprite 品质标签粉;

	public static Sprite 品质标签红;

	public static Sprite 品质标签彩;

	public static Sprite UI人物背景框白;

	public static Sprite UI人物背景框绿;

	public static Sprite UI人物背景框蓝;

	public static Sprite UI人物背景框紫;

	public static Sprite UI人物背景框橙;

	public static Sprite UI人物背景框粉;

	public static Sprite UI人物背景框红;

	public static Sprite UI人物背景框彩;

	public static Sprite 战斗人物背景框白;

	public static Sprite 战斗人物背景框绿;

	public static Sprite 战斗人物背景框蓝;

	public static Sprite 战斗人物背景框紫;

	public static Sprite 战斗人物背景框橙;

	public static Sprite 战斗人物背景框粉;

	public static Sprite 战斗人物背景框红;

	public static Sprite 战斗人物背景框彩;

	public static Sprite 道具背景框白;

	public static Sprite 道具背景框绿;

	public static Sprite 道具背景框蓝;

	public static Sprite 道具背景框紫;

	public static Sprite 道具背景框橙;

	public static Sprite 道具背景框粉;

	public static Sprite 道具背景框红;

	public static Sprite 道具背景框彩;

	public static Sprite 道具背景框白1;

	public static Sprite 道具背景框绿1;

	public static Sprite 道具背景框蓝1;

	public static Sprite 道具背景框紫1;

	public static Sprite 道具背景框橙1;

	public static Sprite 道具背景框粉1;

	public static Sprite 道具背景框红1;

	public static Sprite 道具背景框彩1;

	public static Sprite 小怪背景框;

	public static Sprite 精英怪背景框;

	public static Sprite Boss背景框;

	public static Sprite 辅助;

	public static Sprite 射手;

	public static Sprite 控制;

	public static Sprite 战士;

	public static Sprite 法师;

	public static Sprite 全职业经验值;

	public static Sprite 功德;

	public static Sprite 头盔锻造石;

	public static Sprite 射手经验值;

	public static Sprite 戒指锻造石;

	public static Sprite 战士经验值;

	public static Sprite 护手锻造石;

	public static Sprite 招募卷;

	public static Sprite 控制经验值;

	public static Sprite 法师经验值;

	public static Sprite 洗练石;

	public static Sprite 灵魂;
	public static Sprite 灵石;

	public static Sprite 衣服锻造石;

	public static Sprite 辅助经验值;

	public static Sprite 鞋子锻造石;

	public static Sprite 项链锻造石;

	public static Sprite 高级招募卷;

	public static Sprite 花果山;

	public static Sprite 水帘洞;

	public static Sprite 傲来国;

	public static Sprite 东海龙宫;

	public static Sprite 蓬莱仙岛;

	public static Sprite 五行山;

	public static Sprite 高老庄;

	public static Sprite 平顶山;

	public static Sprite 女儿国;

	public static Sprite 火焰山;

	public static Sprite 狮驼岭;

	public static Sprite 小雷音寺;

	public static Sprite 流沙河;

	public static Sprite 芭蕉洞;

	public static Sprite 冥府;

	public static Sprite 南天门;

	public static Sprite 瑶池仙境;

	public static Sprite 斩妖台;

	public static Sprite 御马监;

	public static Sprite 蟠桃园;

	public static Sprite 兜率宫;

	public static Sprite 紫微宫;

	public static Sprite 昊天殿;

	public static Sprite 登天路;

	public static Sprite 欲界天;

	public static Sprite 色界天;

	public static Sprite 无色天;

	public static Sprite 四梵天;

	public static Sprite 玉清境清微天;

	public static Sprite 上清境禹余天;

	public static Sprite 太清境大赤天;

	public static Sprite 大罗天;

	public static Sprite 猴精;

	public static Sprite 山魈;

	public static Sprite 马猴头领;

	public static Sprite 通臂猿猴;

	public static Sprite 水虱精;

	public static Sprite 蝙蝠精;

	public static Sprite 铁背苍猿;

	public static Sprite 水帘洞主;

	public static Sprite 傲来民兵;

	public static Sprite 猎户;

	public static Sprite 傲来偏将;

	public static Sprite 傲来国师;

	public static Sprite 虾兵;

	public static Sprite 蟹将;

	public static Sprite 龟丞相;

	public static Sprite 东海龙王;

	public static Sprite 仙鹤;

	public static Sprite 灵芝童;

	public static Sprite 蓬莱剑仙;

	public static Sprite 蓬莱岛主;

	public static Sprite 山石精;

	public static Sprite 土蝼;

	public static Sprite 五行山神;

	public static Sprite 压山符灵;

	public static Sprite 野猪精;

	public static Sprite 高才;

	public static Sprite 高太公;

	public static Sprite 猪刚鬣;

	public static Sprite 莲花洞小妖;

	public static Sprite 狐阿七;

	public static Sprite 银角大王;

	public static Sprite 金角大王;

	public static Sprite 女儿国兵;

	public static Sprite 女儿国将;

	public static Sprite 女儿国太师;

	public static Sprite 女儿国国王;

	public static Sprite 火焰精;

	public static Sprite 赤蛇;

	public static Sprite 红孩儿;

	public static Sprite 牛魔王;

	public static Sprite 芭蕉精;

	public static Sprite 火焰童;

	public static Sprite 铁扇侍女;

	public static Sprite 铁扇公主;

	public static Sprite 流沙精;

	public static Sprite 水鬼;

	public static Sprite 水蛇妖;

	public static Sprite 沙和尚;

	public static Sprite 假罗汉;

	public static Sprite 假金刚;

	public static Sprite 黄眉童子;

	public static Sprite 黄眉老祖;

	public static Sprite 青狮精手下;

	public static Sprite 白象精手下;

	public static Sprite 大鹏金翅雕;

	public static Sprite 青狮精;

	public static Sprite 牛头;

	public static Sprite 马面;

	public static Sprite 判官;

	public static Sprite 阎罗王;

	public static Sprite 天兵;

	public static Sprite 天将;

	public static Sprite 守卫统领;

	public static Sprite 巨灵王;

	public static Sprite 瑶池仙女;

	public static Sprite 瑶池守卫;

	public static Sprite 仙女首领;

	public static Sprite 西王母;

	public static Sprite 执法天兵;

	public static Sprite 执法天将;

	public static Sprite 斩妖剑侍;

	public static Sprite 天刑星君;

	public static Sprite 天马精;

	public static Sprite 监丞侍卫;

	public static Sprite 弼马温;

	public static Sprite 天马星君;

	public static Sprite 桃园力士;

	public static Sprite 桃园仙女;

	public static Sprite 蟠桃守卫;

	public static Sprite 蟠桃树精;

	public static Sprite 炼丹道童;

	public static Sprite 烧火道童;

	public static Sprite 兜率宫侍卫;

	public static Sprite 太上老君;

	public static Sprite 紫微星侍;

	public static Sprite 天罡星卒;

	public static Sprite 北极星君;

	public static Sprite 紫微大帝;

	public static Sprite 镇殿守卫;

	public static Sprite 镇殿天将;

	public static Sprite 九龙神卫;

	public static Sprite 玉皇大帝;

	public static Sprite 登天石傀;

	public static Sprite 罡风精;

	public static Sprite 雷劫之灵;

	public static Sprite 守天路神将;

	public static Sprite 欲念魅妖;

	public static Sprite 幻音雀;

	public static Sprite 贪欲魔;

	public static Sprite 欲界天魔王;

	public static Sprite 色相天女;

	public static Sprite 光音天众;

	public static Sprite 形色尊者;

	public static Sprite 色界天主;

	public static Sprite 虚灵;

	public static Sprite 空无影;

	public static Sprite 太虚之魂;

	public static Sprite 无色天祖;

	public static Sprite 梵天守卫;

	public static Sprite 净居天人;

	public static Sprite 善现尊者;

	public static Sprite 四梵天王;

	public static Sprite 清微仙童;

	public static Sprite 玄光玉女;

	public static Sprite 玉清道卫;

	public static Sprite 魔元始天尊;

	public static Sprite 禹余灵官;

	public static Sprite 紫霞仙鹤;

	public static Sprite 上清剑侍;

	public static Sprite 魔灵宝天尊;

	public static Sprite 大赤丹童;

	public static Sprite 炉火精;

	public static Sprite 太清护卫;

	public static Sprite 魔老子;

	public static Sprite 弥罗侍卫;

	public static Sprite 弥罗宫卫;

	public static Sprite 混元道兵;

	public static Sprite 魔鸿钧;

	public static Sprite 混沌蠕虫;

	public static Sprite 虚空螯虫;

	public static Sprite 虚空巨兽;

	public static Sprite 混沌主宰;

	public static Sprite Get职业icon(ZhiYeType zhiYeType)
	{
		return (Sprite)(zhiYeType switch
		{
			ZhiYeType.射手 => 射手, 
			ZhiYeType.战士 => 战士, 
			ZhiYeType.辅助 => 辅助, 
			ZhiYeType.法师 => 法师, 
			ZhiYeType.控制 => 控制, 
			_ => null, 
		});
	}

	public static Sprite Get功法Sprite(功法Type type)
	{
		return (Sprite)(type switch
		{
			功法Type.战士白 => 战士白, 
			功法Type.战士绿 => 战士绿, 
			功法Type.战士蓝 => 战士蓝, 
			功法Type.战士紫 => 战士紫, 
			功法Type.战士粉 => 战士粉, 
			功法Type.战士红 => 战士红, 
			功法Type.战士橙 => 战士橙, 
			功法Type.战士彩 => 战士彩, 
			功法Type.射手白 => 射手白, 
			功法Type.射手绿 => 射手绿, 
			功法Type.射手蓝 => 射手蓝, 
			功法Type.射手紫 => 射手紫, 
			功法Type.射手粉 => 射手粉, 
			功法Type.射手红 => 射手红, 
			功法Type.射手橙 => 射手橙, 
			功法Type.射手彩 => 射手彩, 
			功法Type.控制白 => 控制白, 
			功法Type.控制绿 => 控制绿, 
			功法Type.控制蓝 => 控制蓝, 
			功法Type.控制紫 => 控制紫, 
			功法Type.控制粉 => 控制粉, 
			功法Type.控制红 => 控制红, 
			功法Type.控制橙 => 控制橙, 
			功法Type.控制彩 => 控制彩, 
			功法Type.辅助白 => 辅助白, 
			功法Type.辅助绿 => 辅助绿, 
			功法Type.辅助蓝 => 辅助蓝, 
			功法Type.辅助紫 => 辅助紫, 
			功法Type.辅助粉 => 辅助粉, 
			功法Type.辅助红 => 辅助红, 
			功法Type.辅助橙 => 辅助橙, 
			功法Type.辅助彩 => 辅助彩, 
			功法Type.法师白 => 法师白, 
			功法Type.法师绿 => 法师绿, 
			功法Type.法师蓝 => 法师蓝, 
			功法Type.法师紫 => 法师紫, 
			功法Type.法师粉 => 法师粉, 
			功法Type.法师红 => 法师红, 
			功法Type.法师橙 => 法师橙, 
			功法Type.法师彩 => 法师彩, 
			_ => null, 
		});
	}

	public static Sprite Get元素Sprite(YuanSuType yuanSuType)
	{
		return (Sprite)(yuanSuType switch
		{
			YuanSuType.火 => 火焰icon, 
			YuanSuType.冰 => 冰霜icon, 
			YuanSuType.电 => 雷电icon, 
			YuanSuType.黑暗 => 黑暗icon, 
			YuanSuType.物理 => 物理icon, 
			_ => null, 
		});
	}

	public static Sprite GetHeroSprite(HeroType type)
	{
		return (Sprite)(type switch
		{
			HeroType.丹童 => 丹童头像, 
			HeroType.土地 => 土地头像, 
			HeroType.河伯 => 河伯头像, 
			HeroType.瑶池仙女 => 瑶池仙女头像, 
			HeroType.石敢当 => 石敢当头像, 
			HeroType.玄女 => 玄女头像, 
			HeroType.龟丞相 => 龟丞相头像, 
			HeroType.太白金星 => 太白金星头像, 
			HeroType.多闻天王 => 多闻天王头像, 
			HeroType.广目天王 => 广目天王头像, 
			HeroType.雷震子 => 雷震子头像, 
			HeroType.月老 => 月老头像, 
			HeroType.嫦娥 => 嫦娥头像, 
			HeroType.杨戬 => 杨戬头像, 
			HeroType.妲己 => 妲己头像, 
			HeroType.牛魔王 => 牛魔王头像, 
			HeroType.哪吒 => 哪吒头像, 
			HeroType.孙悟空 => 孙悟空头像, 
			HeroType.碧霄 => 碧霄头像, 
			HeroType.琼霄 => 琼霄头像, 
			HeroType.羲和 => 羲和头像, 
			HeroType.常羲 => 常羲头像, 
			HeroType.后羿 => 后羿头像, 
			HeroType.云霄 => 云霄头像, 
			HeroType.女娲 => 女娲头像, 
			HeroType.老子 => 老子头像, 
			HeroType.通天 => 通天头像, 
			HeroType.元始 => 元始头像, 
			HeroType.鸿钧 => 鸿钧头像, 
			HeroType.盘古 => 盘古头像, 
			_ => null, 
		});
	}

	public static Sprite Get道宝标签Sprite(道宝Quality quality)
	{
		return (Sprite)(quality switch
		{
			道宝Quality.混沌至宝 => 道宝标签彩, 
			道宝Quality.先天至宝 => 道宝标签红, 
			道宝Quality.功德至宝 => 道宝标签粉, 
			道宝Quality.先天灵宝 => 道宝标签橙, 
			道宝Quality.后天法宝 => 道宝标签紫, 
			_ => null, 
		});
	}

	public static Sprite GetMonsterSprite(MonsterTypeName type)
	{
		return (Sprite)(type switch
		{
			MonsterTypeName.猴精 => 猴精, 
			MonsterTypeName.山魈 => 山魈, 
			MonsterTypeName.水虱精 => 水虱精, 
			MonsterTypeName.蝙蝠精 => 蝙蝠精, 
			MonsterTypeName.傲来民兵 => 傲来民兵, 
			MonsterTypeName.猎户 => 猎户, 
			MonsterTypeName.傲来偏将 => 傲来偏将, 
			MonsterTypeName.傲来国师 => 傲来国师, 
			MonsterTypeName.虾兵 => 虾兵, 
			MonsterTypeName.蟹将 => 蟹将, 
			MonsterTypeName.龟丞相 => 龟丞相, 
			MonsterTypeName.东海龙王 => 东海龙王, 
			MonsterTypeName.仙鹤 => 仙鹤, 
			MonsterTypeName.灵芝童 => 灵芝童, 
			MonsterTypeName.蓬莱剑仙 => 蓬莱剑仙, 
			MonsterTypeName.山石精 => 山石精, 
			MonsterTypeName.土蝼 => 土蝼, 
			MonsterTypeName.五行山神 => 五行山神, 
			MonsterTypeName.野猪精 => 野猪精, 
			MonsterTypeName.高才 => 高才, 
			MonsterTypeName.高太公 => 高太公, 
			MonsterTypeName.猪刚鬣 => 猪刚鬣, 
			MonsterTypeName.莲花洞小妖 => 莲花洞小妖, 
			MonsterTypeName.狐阿七 => 狐阿七, 
			MonsterTypeName.银角大王 => 银角大王, 
			MonsterTypeName.金角大王 => 金角大王, 
			MonsterTypeName.女儿国兵 => 女儿国兵, 
			MonsterTypeName.女儿国将 => 女儿国将, 
			MonsterTypeName.女儿国太师 => 女儿国太师, 
			MonsterTypeName.女儿国国王 => 女儿国国王, 
			MonsterTypeName.火焰精 => 火焰精, 
			MonsterTypeName.赤蛇 => 赤蛇, 
			MonsterTypeName.红孩儿 => 红孩儿, 
			MonsterTypeName.牛魔王 => 牛魔王, 
			MonsterTypeName.芭蕉精 => 芭蕉精, 
			MonsterTypeName.火焰童 => 火焰童, 
			MonsterTypeName.铁扇侍女 => 铁扇侍女, 
			MonsterTypeName.铁扇公主 => 铁扇公主, 
			MonsterTypeName.流沙精 => 流沙精, 
			MonsterTypeName.水鬼 => 水鬼, 
			MonsterTypeName.水蛇妖 => 水蛇妖, 
			MonsterTypeName.沙和尚 => 沙和尚, 
			MonsterTypeName.假罗汉 => 假罗汉, 
			MonsterTypeName.假金刚 => 假金刚, 
			MonsterTypeName.黄眉童子 => 黄眉童子, 
			MonsterTypeName.黄眉老祖 => 黄眉老祖, 
			MonsterTypeName.青狮精手下 => 青狮精手下, 
			MonsterTypeName.白象精手下 => 白象精手下, 
			MonsterTypeName.大鹏金翅雕 => 大鹏金翅雕, 
			MonsterTypeName.青狮精 => 青狮精, 
			MonsterTypeName.牛头 => 牛头, 
			MonsterTypeName.马面 => 马面, 
			MonsterTypeName.判官 => 判官, 
			MonsterTypeName.阎罗王 => 阎罗王, 
			MonsterTypeName.天兵 => 天兵, 
			MonsterTypeName.天将 => 天将, 
			MonsterTypeName.守卫统领 => 守卫统领, 
			MonsterTypeName.巨灵王 => 巨灵王, 
			MonsterTypeName.瑶池仙女 => 瑶池仙女, 
			MonsterTypeName.瑶池守卫 => 瑶池守卫, 
			MonsterTypeName.仙女首领 => 仙女首领, 
			MonsterTypeName.西王母 => 西王母, 
			MonsterTypeName.执法天兵 => 执法天兵, 
			MonsterTypeName.执法天将 => 执法天将, 
			MonsterTypeName.斩妖剑侍 => 斩妖剑侍, 
			MonsterTypeName.天刑星君 => 天刑星君, 
			MonsterTypeName.天马精 => 天马精, 
			MonsterTypeName.监丞侍卫 => 监丞侍卫, 
			MonsterTypeName.弼马温 => 弼马温, 
			MonsterTypeName.天马星君 => 天马星君, 
			MonsterTypeName.桃园力士 => 桃园力士, 
			MonsterTypeName.桃园仙女 => 桃园仙女, 
			MonsterTypeName.蟠桃守卫 => 蟠桃守卫, 
			MonsterTypeName.蟠桃树精 => 蟠桃树精, 
			MonsterTypeName.炼丹道童 => 炼丹道童, 
			MonsterTypeName.烧火道童 => 烧火道童, 
			MonsterTypeName.兜率宫侍卫 => 兜率宫侍卫, 
			MonsterTypeName.太上老君 => 太上老君, 
			MonsterTypeName.紫微星侍 => 紫微星侍, 
			MonsterTypeName.天罡星卒 => 天罡星卒, 
			MonsterTypeName.北极星君 => 北极星君, 
			MonsterTypeName.紫微大帝 => 紫微大帝, 
			MonsterTypeName.镇殿守卫 => 镇殿守卫, 
			MonsterTypeName.镇殿天将 => 镇殿天将, 
			MonsterTypeName.九龙神卫 => 九龙神卫, 
			MonsterTypeName.玉皇大帝 => 玉皇大帝, 
			MonsterTypeName.登天石傀 => 登天石傀, 
			MonsterTypeName.罡风精 => 罡风精, 
			MonsterTypeName.雷劫之灵 => 雷劫之灵, 
			MonsterTypeName.守天路神将 => 守天路神将, 
			MonsterTypeName.欲念魅妖 => 欲念魅妖, 
			MonsterTypeName.幻音雀 => 幻音雀, 
			MonsterTypeName.贪欲魔 => 贪欲魔, 
			MonsterTypeName.欲界天魔王 => 欲界天魔王, 
			MonsterTypeName.色相天女 => 色相天女, 
			MonsterTypeName.光音天众 => 光音天众, 
			MonsterTypeName.形色尊者 => 形色尊者, 
			MonsterTypeName.色界天主 => 色界天主, 
			MonsterTypeName.虚灵 => 虚灵, 
			MonsterTypeName.空无影 => 空无影, 
			MonsterTypeName.太虚之魂 => 太虚之魂, 
			MonsterTypeName.无色天祖 => 无色天祖, 
			MonsterTypeName.梵天守卫 => 梵天守卫, 
			MonsterTypeName.净居天人 => 净居天人, 
			MonsterTypeName.善现尊者 => 善现尊者, 
			MonsterTypeName.四梵天王 => 四梵天王, 
			MonsterTypeName.清微仙童 => 清微仙童, 
			MonsterTypeName.玄光玉女 => 玄光玉女, 
			MonsterTypeName.玉清道卫 => 玉清道卫, 
			MonsterTypeName.魔元始天尊 => 魔元始天尊, 
			MonsterTypeName.禹余灵官 => 禹余灵官, 
			MonsterTypeName.紫霞仙鹤 => 紫霞仙鹤, 
			MonsterTypeName.上清剑侍 => 上清剑侍, 
			MonsterTypeName.魔灵宝天尊 => 魔灵宝天尊, 
			MonsterTypeName.大赤丹童 => 大赤丹童, 
			MonsterTypeName.炉火精 => 炉火精, 
			MonsterTypeName.太清护卫 => 太清护卫, 
			MonsterTypeName.魔老子 => 魔老子, 
			MonsterTypeName.弥罗侍卫 => 弥罗侍卫, 
			MonsterTypeName.弥罗宫卫 => 弥罗宫卫, 
			MonsterTypeName.混元道兵 => 混元道兵, 
			MonsterTypeName.魔鸿钧 => 魔鸿钧, 
			MonsterTypeName.混沌蠕虫 => 混沌蠕虫, 
			MonsterTypeName.虚空螯虫 => 虚空螯虫, 
			MonsterTypeName.虚空巨兽 => 虚空巨兽, 
			MonsterTypeName.混沌主宰 => 混沌主宰, 
			MonsterTypeName.青木狼 => 青木狼, 
			MonsterTypeName.铁背龟 => 铁背龟, 
			MonsterTypeName.荆棘猿 => 荆棘猿, 
			MonsterTypeName.千年树精 => 千年树精, 
			MonsterTypeName.熔岩蜥 => 熔岩蜥, 
			MonsterTypeName.火鸦 => 火鸦, 
			MonsterTypeName.炎晶巨人 => 炎晶巨人, 
			MonsterTypeName.地火蛟 => 地火蛟, 
			MonsterTypeName.怨魂蝶 => 怨魂蝶, 
			MonsterTypeName.食骨鳄 => 食骨鳄, 
			MonsterTypeName.无面鬼 => 无面鬼, 
			MonsterTypeName.九幽尸王 => 九幽尸王, 
			MonsterTypeName.罡风鹫 => 罡风鹫, 
			MonsterTypeName.裂空蝎 => 裂空蝎, 
			MonsterTypeName.虚影兽 => 虚影兽, 
			MonsterTypeName.双首海蛇 => 双首海蛇, 
			MonsterTypeName.幻鳞鱼 => 幻鳞鱼, 
			MonsterTypeName.铁钳蟹 => 铁钳蟹, 
			MonsterTypeName.万象鲸 => 万象鲸, 
			MonsterTypeName.饕餮 => 饕餮, 
			MonsterTypeName.云纹兽 => 云纹兽, 
			MonsterTypeName.星光蝶 => 星光蝶, 
			MonsterTypeName.朱雀 => 朱雀, 
			MonsterTypeName.白虎 => 白虎, 
			MonsterTypeName.仙灵鹤 => 仙灵鹤, 
			MonsterTypeName.玉兔精 => 玉兔精, 
			MonsterTypeName.朱厌 => 朱厌, 
			MonsterTypeName.应龙 => 应龙, 
			MonsterTypeName.虚空兽 => 虚空兽, 
			MonsterTypeName.混沌兽 => 混沌兽, 
			MonsterTypeName.归墟古凤 => 归墟古凤, 
			MonsterTypeName.归墟古龙 => 归墟古龙, 
			MonsterTypeName.道纹甲虫 => 道纹甲虫, 
			MonsterTypeName.混沌蝠 => 混沌蝠, 
			MonsterTypeName.梼杌 => 梼杌, 
			MonsterTypeName.霸下 => 霸下, 
			MonsterTypeName.玄黄蜉蝣 => 玄黄蜉蝣, 
			MonsterTypeName.剑齿虎 => 剑齿虎, 
			MonsterTypeName.混元兽 => 混元兽, 
			MonsterTypeName.道胎灵童 => 道胎灵童, 
			MonsterTypeName.青丘白狐 => 青丘白狐, 
			MonsterTypeName.青丘黑狐 => 青丘黑狐, 
			MonsterTypeName.白泽 => 白泽, 
			MonsterTypeName.九尾狐 => 九尾狐, 
			MonsterTypeName.远古巨兽 => 远古巨兽, 
			MonsterTypeName.法则之兽 => 法则之兽, 
			MonsterTypeName.凤凰 => 凤凰, 
			MonsterTypeName.真龙 => 真龙, 
			MonsterTypeName.远古凶兽 => 远古凶兽, 
			MonsterTypeName.远古大蛇 => 远古大蛇, 
			MonsterTypeName.穷奇 => 穷奇, 
			MonsterTypeName.麒麟 => 麒麟, 
			MonsterTypeName.先天魔神 => 先天魔神, 
			MonsterTypeName.混沌巨兽 => 混沌巨兽, 
			MonsterTypeName.劫兽 => 劫兽, 
			MonsterTypeName.混沌之眼 => 混沌之眼, 
			MonsterTypeName.归墟古兽 => 归墟古兽, 
			MonsterTypeName.时空扭曲者 => 时空扭曲者, 
			MonsterTypeName.混沌古兽 => 混沌古兽, 
			MonsterTypeName.永恒之门 => 永恒之门, 
			MonsterTypeName.石皮野猪 => 石皮野猪, 
			MonsterTypeName.铁羽麻雀 => 铁羽麻雀, 
			MonsterTypeName.裂蹄蛮牛 => 裂蹄蛮牛, 
			MonsterTypeName.风吼应龙 => 风吼应龙, 
			MonsterTypeName.棘背豪猪 => 棘背豪猪, 
			MonsterTypeName.赤眼乌鸦 => 赤眼乌鸦, 
			MonsterTypeName.碎岩巨蜥 => 碎岩巨蜥, 
			MonsterTypeName.雷翼飞廉 => 雷翼飞廉, 
			MonsterTypeName.甲壳穿山 => 甲壳穿山, 
			MonsterTypeName.毒牙田鼠 => 毒牙田鼠, 
			MonsterTypeName.震地巨蟾 => 震地巨蟾, 
			MonsterTypeName.冰晶玄龟 => 冰晶玄龟, 
			MonsterTypeName.骨刺刺猬 => 骨刺刺猬, 
			MonsterTypeName.火羽雉鸡 => 火羽雉鸡, 
			MonsterTypeName.熔岩巨蟒 => 熔岩巨蟒, 
			MonsterTypeName.双首炎蟒 => 双首炎蟒, 
			MonsterTypeName.铜鳞鲤鱼 => 铜鳞鲤鱼, 
			MonsterTypeName.铁爪鹰隼 => 铁爪鹰隼, 
			MonsterTypeName.金刚巨猿 => 金刚巨猿, 
			MonsterTypeName.紫电麒麟 => 紫电麒麟, 
			MonsterTypeName.青面狼妖 => 青面狼妖, 
			MonsterTypeName.赤尾狐精 => 赤尾狐精, 
			MonsterTypeName.三眼毒蟾 => 三眼毒蟾, 
			MonsterTypeName.九尾天狐 => 九尾天狐, 
			MonsterTypeName.黑风蛇妖 => 黑风蛇妖, 
			MonsterTypeName.金瞳猫妖 => 金瞳猫妖, 
			MonsterTypeName.四臂魔猿 => 四臂魔猿, 
			MonsterTypeName.七首蛟龙 => 七首蛟龙, 
			MonsterTypeName.碧磷蝎精 => 碧磷蝎精, 
			MonsterTypeName.霜白蛛妖 => 霜白蛛妖, 
			MonsterTypeName.六翼蜈蚣 => 六翼蜈蚣, 
			MonsterTypeName.八足火蛛 => 八足火蛛, 
			MonsterTypeName.黄沙鼠妖 => 黄沙鼠妖, 
			MonsterTypeName.紫电貂精 => 紫电貂精, 
			MonsterTypeName.双头狼王 => 双头狼王, 
			MonsterTypeName.金翅大鹏 => 金翅大鹏, 
			MonsterTypeName.赤焰蚁精 => 赤焰蚁精, 
			MonsterTypeName.寒冰蝶妖 => 寒冰蝶妖, 
			MonsterTypeName.五色毒蟾 => 五色毒蟾, 
			MonsterTypeName.玄冥巨蟒 => 玄冥巨蟒, 
			MonsterTypeName.噬骨秃鹫 => 噬骨秃鹫, 
			MonsterTypeName.腐肉豺狼 => 腐肉豺狼, 
			MonsterTypeName.血瞳巨人 => 血瞳巨人, 
			MonsterTypeName.三头地狱犬 => 三头地狱犬, 
			MonsterTypeName.丧魂幽灵 => 丧魂幽灵, 
			MonsterTypeName.碎骨骷髅 => 碎骨骷髅, 
			MonsterTypeName.尸煞尸王 => 尸煞尸王, 
			MonsterTypeName.六臂夜叉 => 六臂夜叉, 
			MonsterTypeName.怨气怨灵 => 怨气怨灵, 
			MonsterTypeName.诅咒木偶 => 诅咒木偶, 
			MonsterTypeName.嗜血蝠王 => 嗜血蝠王, 
			MonsterTypeName.九婴凶蛇 => 九婴凶蛇, 
			MonsterTypeName.毒雾瘴精 => 毒雾瘴精, 
			MonsterTypeName.枯木树妖 => 枯木树妖, 
			MonsterTypeName.熔岩巨人 => 熔岩巨人, 
			MonsterTypeName.赤地旱魃 => 赤地旱魃, 
			MonsterTypeName.暗影影魔 => 暗影影魔, 
			MonsterTypeName.蚀金蚁群 => 蚀金蚁群, 
			MonsterTypeName.暴风巨鹏 => 暴风巨鹏, 
			MonsterTypeName.吞天朱厌 => 吞天朱厌, 
			MonsterTypeName.雷霆石像 => 雷霆石像, 
			MonsterTypeName.寒冰雕像 => 寒冰雕像, 
			MonsterTypeName.烈焰守护者 => 烈焰守护者, 
			MonsterTypeName.混沌饕餮 => 混沌饕餮, 
			MonsterTypeName.黄金剑狮 => 黄金剑狮, 
			MonsterTypeName.月影毒狼 => 月影毒狼, 
			MonsterTypeName.星辰守护者 => 星辰守护者, 
			MonsterTypeName.太极鲲鹏 => 太极鲲鹏, 
			MonsterTypeName.地脉石灵 => 地脉石灵, 
			MonsterTypeName.天罡星傀 => 天罡星傀, 
			MonsterTypeName.时空撕裂者 => 时空撕裂者, 
			MonsterTypeName.烛龙九阴 => 烛龙九阴, 
			MonsterTypeName.虚无吞噬兽 => 虚无吞噬兽, 
			MonsterTypeName.混沌畸变体 => 混沌畸变体, 
			MonsterTypeName.轮回审判官 => 轮回审判官, 
			MonsterTypeName.魔化盘古 => 魔化盘古, 
			MonsterTypeName.因果裁决者 => 因果裁决者, 
			MonsterTypeName.终末湮灭虫 => 终末湮灭虫, 
			MonsterTypeName.命运编织者 => 命运编织者, 
			MonsterTypeName.混沌道尊 => 混沌道尊, 
			MonsterTypeName.藤蔓猴 => 藤蔓猴, 
			MonsterTypeName.木灵蝶 => 木灵蝶, 
			MonsterTypeName.千年树妖 => 千年树妖, 
			MonsterTypeName.青木蛟 => 青木蛟, 
			MonsterTypeName.火岩虫 => 火岩虫, 
			MonsterTypeName.熔岩火蜥 => 熔岩火蜥, 
			MonsterTypeName.炎髓魔猿 => 炎髓魔猿, 
			MonsterTypeName.火山兽 => 火山兽, 
			MonsterTypeName.黑风貂 => 黑风貂, 
			MonsterTypeName.浮空水母 => 浮空水母, 
			MonsterTypeName.黑风双煞 => 黑风双煞, 
			MonsterTypeName.黑风老妖 => 黑风老妖, 
			MonsterTypeName.水形怪 => 水形怪, 
			MonsterTypeName.深渊鮟鱇 => 深渊鮟鱇, 
			MonsterTypeName.玄水毒蛟 => 玄水毒蛟, 
			MonsterTypeName.玄水兽 => 玄水兽, 
			MonsterTypeName.雷纹蛛 => 雷纹蛛, 
			MonsterTypeName.雷灵球 => 雷灵球, 
			MonsterTypeName.紫雷夔牛 => 紫雷夔牛, 
			MonsterTypeName.紫雷兽 => 紫雷兽, 
			MonsterTypeName.白骨兵 => 白骨兵, 
			MonsterTypeName.噬魂鸦 => 噬魂鸦, 
			MonsterTypeName.白骨将 => 白骨将, 
			MonsterTypeName.白骨兽 => 白骨兽, 
			MonsterTypeName.金甲傀 => 金甲傀, 
			MonsterTypeName.戈刃灵 => 戈刃灵, 
			MonsterTypeName.金戈将 => 金戈将, 
			MonsterTypeName.金戈兽 => 金戈兽, 
			MonsterTypeName.幻梦蝶 => 幻梦蝶, 
			MonsterTypeName.幻梦虫 => 幻梦虫, 
			MonsterTypeName.幻梦妖 => 幻梦妖, 
			MonsterTypeName.幻梦兽 => 幻梦兽, 
			MonsterTypeName.混沌虫 => 混沌虫, 
			MonsterTypeName.吞噬兽 => 吞噬兽, 
			MonsterTypeName.混沌魔将 => 混沌魔将, 
			MonsterTypeName.混沌兽王 => 混沌兽王, 
			MonsterTypeName.天道卫 => 天道卫, 
			MonsterTypeName.造化灵 => 造化灵, 
			MonsterTypeName.天道将 => 天道将, 
			MonsterTypeName.天道兽 => 天道兽, 
			_ => null, 
		});
	}

	public static Sprite GetPropSprite(PropType propType)
	{
		return (Sprite)(propType switch
		{
			PropType.功法经验 => 功法经验, 
			PropType.冰之法则 => 冰, 
			PropType.火之法则 => 火, 
			PropType.斗之法则 => 斗, 
			PropType.禁之法则 => 禁, 
			PropType.剑之法则 => 剑, 
			PropType.日之法则 => 日, 
			PropType.月之法则 => 月, 
			PropType.箭之法则 => 箭, 
			PropType.造化法则 => 造化, 
			PropType.原始法则 => 原始, 
			PropType.诛仙法则 => 诛仙, 
			PropType.道之法则 => 道, 
			PropType.鸿蒙法则 => 鸿蒙, 
			PropType.力之法则 => 力, 
			PropType.功德 => 功德, 
			PropType.洗练石 => 洗练石, 
			PropType.灵魂 => 灵魂, 
			PropType.灵石 => 灵石, 
			PropType.法师经验值 => 法师经验值, 
			PropType.战士经验值 => 战士经验值, 
			PropType.控制经验值 => 控制经验值, 
			PropType.辅助经验值 => 辅助经验值, 
			PropType.射手经验值 => 射手经验值, 
			PropType.全职业经验值 => 全职业经验值, 
			PropType.衣服锻造石 => 衣服锻造石, 
			PropType.头盔锻造石 => 头盔锻造石, 
			PropType.护手锻造石 => 护手锻造石, 
			PropType.项链锻造石 => 项链锻造石, 
			PropType.戒指锻造石 => 戒指锻造石, 
			PropType.鞋子锻造石 => 鞋子锻造石, 
			PropType.招募卷 => 招募卷, 
			PropType.高级招募卷 => 高级招募卷, 
			PropType.法器粉尘 => 法器粉尘, 
			PropType.仙石精华 => 仙石精华, 
			PropType.法器精华 => 法器精华, 
			PropType.符箓 => 符箓, 
			PropType.矿石 => 矿石, 
			PropType.玄铁 => 玄铁, 
			PropType.玉髓 => 玉髓, 
			PropType.石1 => Get法器材料Sprite(法器材料Type.石, 1), 
			PropType.石2 => Get法器材料Sprite(法器材料Type.石, 2), 
			PropType.石3 => Get法器材料Sprite(法器材料Type.石, 3), 
			PropType.石4 => Get法器材料Sprite(法器材料Type.石, 4), 
			PropType.石5 => Get法器材料Sprite(法器材料Type.石, 5), 
			PropType.石6 => Get法器材料Sprite(法器材料Type.石, 6), 
			PropType.石7 => Get法器材料Sprite(法器材料Type.石, 7), 
			PropType.石8 => Get法器材料Sprite(法器材料Type.石, 8), 
			PropType.石9 => Get法器材料Sprite(法器材料Type.石, 9), 
			PropType.石10 => Get法器材料Sprite(法器材料Type.石, 10), 
			PropType.石11 => Get法器材料Sprite(法器材料Type.石, 11), 
			PropType.石12 => Get法器材料Sprite(法器材料Type.石, 12), 
			PropType.石13 => Get法器材料Sprite(法器材料Type.石, 13), 
			PropType.石14 => Get法器材料Sprite(法器材料Type.石, 14), 
			PropType.石15 => Get法器材料Sprite(法器材料Type.石, 15), 
			PropType.石16 => Get法器材料Sprite(法器材料Type.石, 16), 
			PropType.铁1 => Get法器材料Sprite(法器材料Type.铁, 1), 
			PropType.铁2 => Get法器材料Sprite(法器材料Type.铁, 2), 
			PropType.铁3 => Get法器材料Sprite(法器材料Type.铁, 3), 
			PropType.铁4 => Get法器材料Sprite(法器材料Type.铁, 4), 
			PropType.铁5 => Get法器材料Sprite(法器材料Type.铁, 5), 
			PropType.铁6 => Get法器材料Sprite(法器材料Type.铁, 6), 
			PropType.铁7 => Get法器材料Sprite(法器材料Type.铁, 7), 
			PropType.铁8 => Get法器材料Sprite(法器材料Type.铁, 8), 
			PropType.铁9 => Get法器材料Sprite(法器材料Type.铁, 9), 
			PropType.铁10 => Get法器材料Sprite(法器材料Type.铁, 10), 
			PropType.铁11 => Get法器材料Sprite(法器材料Type.铁, 11), 
			PropType.铁12 => Get法器材料Sprite(法器材料Type.铁, 12), 
			PropType.铁13 => Get法器材料Sprite(法器材料Type.铁, 13), 
			PropType.铁14 => Get法器材料Sprite(法器材料Type.铁, 14), 
			PropType.铁15 => Get法器材料Sprite(法器材料Type.铁, 15), 
			PropType.铁16 => Get法器材料Sprite(法器材料Type.铁, 16), 
			PropType.羽1 => Get法器材料Sprite(法器材料Type.羽, 1), 
			PropType.羽2 => Get法器材料Sprite(法器材料Type.羽, 2), 
			PropType.羽3 => Get法器材料Sprite(法器材料Type.羽, 3), 
			PropType.羽4 => Get法器材料Sprite(法器材料Type.羽, 4), 
			PropType.羽5 => Get法器材料Sprite(法器材料Type.羽, 5), 
			PropType.羽6 => Get法器材料Sprite(法器材料Type.羽, 6), 
			PropType.羽7 => Get法器材料Sprite(法器材料Type.羽, 7), 
			PropType.羽8 => Get法器材料Sprite(法器材料Type.羽, 8), 
			PropType.羽9 => Get法器材料Sprite(法器材料Type.羽, 9), 
			PropType.羽10 => Get法器材料Sprite(法器材料Type.羽, 10), 
			PropType.羽11 => Get法器材料Sprite(法器材料Type.羽, 11), 
			PropType.羽12 => Get法器材料Sprite(法器材料Type.羽, 12), 
			PropType.羽13 => Get法器材料Sprite(法器材料Type.羽, 13), 
			PropType.羽14 => Get法器材料Sprite(法器材料Type.羽, 14), 
			PropType.羽15 => Get法器材料Sprite(法器材料Type.羽, 15), 
			PropType.羽16 => Get法器材料Sprite(法器材料Type.羽, 16), 
			PropType.砂1 => Get法器材料Sprite(法器材料Type.砂, 1), 
			PropType.砂2 => Get法器材料Sprite(法器材料Type.砂, 2), 
			PropType.砂3 => Get法器材料Sprite(法器材料Type.砂, 3), 
			PropType.砂4 => Get法器材料Sprite(法器材料Type.砂, 4), 
			PropType.砂5 => Get法器材料Sprite(法器材料Type.砂, 5), 
			PropType.砂6 => Get法器材料Sprite(法器材料Type.砂, 6), 
			PropType.砂7 => Get法器材料Sprite(法器材料Type.砂, 7), 
			PropType.砂8 => Get法器材料Sprite(法器材料Type.砂, 8), 
			PropType.砂9 => Get法器材料Sprite(法器材料Type.砂, 9), 
			PropType.砂10 => Get法器材料Sprite(法器材料Type.砂, 10), 
			PropType.砂11 => Get法器材料Sprite(法器材料Type.砂, 11), 
			PropType.砂12 => Get法器材料Sprite(法器材料Type.砂, 12), 
			PropType.砂13 => Get法器材料Sprite(法器材料Type.砂, 13), 
			PropType.砂14 => Get法器材料Sprite(法器材料Type.砂, 14), 
			PropType.砂15 => Get法器材料Sprite(法器材料Type.砂, 15), 
			PropType.砂16 => Get法器材料Sprite(法器材料Type.砂, 16), 
			PropType.轮回石 => 轮回石, 
			PropType.血晶 => 血晶, 
			PropType.须弥气运 => 须弥气运, 
			PropType.娲皇气运 => 娲皇气运, 
			PropType.八景气运 => 八景气运, 
			PropType.玉虚气运 => 玉虚气运, 
			PropType.碧游气运 => 碧游气运, 
			PropType.法器1 => Get通用法器材料(1), 
			PropType.法器2 => Get通用法器材料(2), 
			PropType.法器3 => Get通用法器材料(3), 
			PropType.法器4 => Get通用法器材料(4), 
			PropType.法器5 => Get通用法器材料(5), 
			PropType.法器6 => Get通用法器材料(6), 
			PropType.法器7 => Get通用法器材料(7), 
			PropType.法器8 => Get通用法器材料(8), 
			PropType.法器9 => Get通用法器材料(9), 
			PropType.法器10 => Get通用法器材料(10), 
			PropType.法器11 => Get通用法器材料(11), 
			PropType.法器12 => Get通用法器材料(12), 
			PropType.法器13 => Get通用法器材料(13), 
			PropType.法器14 => Get通用法器材料(14), 
			PropType.法器15 => Get通用法器材料(15), 
			PropType.法器16 => Get通用法器材料(16), 
			PropType.仙石1 => Get通用仙石(1), 
			PropType.仙石2 => Get通用仙石(2), 
			PropType.仙石3 => Get通用仙石(3), 
			PropType.仙石4 => Get通用仙石(4), 
			PropType.仙石5 => Get通用仙石(5), 
			PropType.仙石6 => Get通用仙石(6), 
			PropType.仙石7 => Get通用仙石(7), 
			PropType.仙石8 => Get通用仙石(8), 
			PropType.仙石9 => Get通用仙石(9), 
			PropType.仙石10 => Get通用仙石(10), 
			PropType.仙石11 => Get通用仙石(11), 
			PropType.仙石12 => Get通用仙石(12), 
			PropType.仙石13 => Get通用仙石(13), 
			PropType.仙石14 => Get通用仙石(14), 
			PropType.仙石15 => Get通用仙石(15), 
			PropType.仙石16 => Get通用仙石(16), 
			PropType.锻造石=>锻造石,
			PropType.职业经验=>职业经验,
			PropType.矿工精华=>矿工精华,
			PropType.矿工精魄=>矿工精魄,
			_ => null, 
		});
	}

	public static Sprite Get道具背景框Sprite(PropType propType)
	{
		return (Sprite)(PropConfig.GetProp品质(propType) switch
		{
			QualityType.黄品 => 道具背景框白, 
			QualityType.玄品 => 道具背景框绿, 
			QualityType.地品 => 道具背景框蓝, 
			QualityType.天品 => 道具背景框紫, 
			QualityType.宇品 => 道具背景框橙, 
			QualityType.宙品 => 道具背景框粉, 
			QualityType.洪品 => 道具背景框红, 
			QualityType.荒品 => 道具背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get道具背景框SpriteByPropType(QualityType propType)
	{
		return (Sprite)(propType switch
		{
			QualityType.黄品 => 道具背景框白1, 
			QualityType.玄品 => 道具背景框绿1, 
			QualityType.地品 => 道具背景框蓝1, 
			QualityType.天品 => 道具背景框紫1, 
			QualityType.宇品 => 道具背景框橙1, 
			QualityType.宙品 => 道具背景框粉1, 
			QualityType.洪品 => 道具背景框红1, 
			QualityType.荒品 => 道具背景框彩1, 
			_ => null, 
		});
	}

	public static Sprite Get道具背景框SpriteByQuality(QualityType QualityType)
	{
		return (Sprite)(QualityType switch
		{
			QualityType.黄品 => 道具背景框白, 
			QualityType.玄品 => 道具背景框绿, 
			QualityType.地品 => 道具背景框蓝, 
			QualityType.天品 => 道具背景框紫, 
			QualityType.宇品 => 道具背景框橙, 
			QualityType.宙品 => 道具背景框粉, 
			QualityType.洪品 => 道具背景框红, 
			QualityType.荒品 => 道具背景框彩, 
			_ => null, 
		});
	}

	public static Sprite GetEquipSprite(EquipType equipType, QualityType qualityType)
	{
		switch (equipType)
		{
		case EquipType.头盔:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 头盔白;
			case QualityType.玄品:
				return 头盔绿;
			case QualityType.地品:
				return 头盔蓝;
			case QualityType.天品:
				return 头盔紫;
			case QualityType.宇品:
				return 头盔橙;
			case QualityType.宙品:
				return 头盔粉;
			case QualityType.洪品:
				return 头盔红;
			case QualityType.荒品:
				return 头盔彩;
			}
			break;
		case EquipType.鞋子:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 鞋子白;
			case QualityType.玄品:
				return 鞋子绿;
			case QualityType.地品:
				return 鞋子蓝;
			case QualityType.天品:
				return 鞋子紫;
			case QualityType.宇品:
				return 鞋子橙;
			case QualityType.宙品:
				return 鞋子粉;
			case QualityType.洪品:
				return 鞋子红;
			case QualityType.荒品:
				return 鞋子彩;
			}
			break;
		case EquipType.衣服:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 衣服白;
			case QualityType.玄品:
				return 衣服绿;
			case QualityType.地品:
				return 衣服蓝;
			case QualityType.天品:
				return 衣服紫;
			case QualityType.宇品:
				return 衣服橙;
			case QualityType.宙品:
				return 衣服粉;
			case QualityType.洪品:
				return 衣服红;
			case QualityType.荒品:
				return 衣服彩;
			}
			break;
		case EquipType.项链:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 项链白;
			case QualityType.玄品:
				return 项链绿;
			case QualityType.地品:
				return 项链蓝;
			case QualityType.天品:
				return 项链紫;
			case QualityType.宇品:
				return 项链橙;
			case QualityType.宙品:
				return 项链粉;
			case QualityType.洪品:
				return 项链红;
			case QualityType.荒品:
				return 项链彩;
			}
			break;
		case EquipType.戒指:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 戒指白;
			case QualityType.玄品:
				return 戒指绿;
			case QualityType.地品:
				return 戒指蓝;
			case QualityType.天品:
				return 戒指紫;
			case QualityType.宇品:
				return 戒指橙;
			case QualityType.宙品:
				return 戒指粉;
			case QualityType.洪品:
				return 戒指红;
			case QualityType.荒品:
				return 戒指彩;
			}
			break;
		case EquipType.护手:
			switch (qualityType)
			{
			case QualityType.黄品:
				return 护手白;
			case QualityType.玄品:
				return 护手绿;
			case QualityType.地品:
				return 护手蓝;
			case QualityType.天品:
				return 护手紫;
			case QualityType.宇品:
				return 护手橙;
			case QualityType.宙品:
				return 护手粉;
			case QualityType.洪品:
				return 护手红;
			case QualityType.荒品:
				return 护手彩;
			}
			break;
		}
		return null;
	}

	public static Sprite Get标签背景(QualityType qualityType)
	{
		return (Sprite)(qualityType switch
		{
			QualityType.黄品 => 品质标签白, 
			QualityType.玄品 => 品质标签绿, 
			QualityType.地品 => 品质标签蓝, 
			QualityType.天品 => 品质标签紫, 
			QualityType.宇品 => 品质标签橙, 
			QualityType.宙品 => 品质标签粉, 
			QualityType.洪品 => 品质标签红, 
			QualityType.荒品 => 品质标签彩, 
			_ => null, 
		});
	}

	public static Sprite Get艺术字(QualityType qualityType)
	{
		return (Sprite)(qualityType switch
		{
			QualityType.黄品 => 黄, 
			QualityType.玄品 => 玄, 
			QualityType.地品 => 地, 
			QualityType.天品 => 天, 
			QualityType.宇品 => 宇, 
			QualityType.宙品 => 宙, 
			QualityType.洪品 => 洪, 
			QualityType.荒品 => 荒, 
			_ => null, 
		});
	}

	public static Sprite Get技能icon(HeroType heroType)
	{
		return (Sprite)(heroType switch
		{
			HeroType.None => null, 
			HeroType.丹童 => 丹童技能icon, 
			HeroType.土地 => 土地技能icon, 
			HeroType.河伯 => 河伯技能icon, 
			HeroType.瑶池仙女 => 瑶池仙女技能icon, 
			HeroType.石敢当 => 石敢当技能icon, 
			HeroType.玄女 => 玄女技能icon, 
			HeroType.龟丞相 => 龟丞相技能icon, 
			HeroType.太白金星 => 太白金星技能icon, 
			HeroType.多闻天王 => 多闻天王技能icon, 
			HeroType.广目天王 => 广目天王技能icon, 
			HeroType.雷震子 => 雷震子技能icon, 
			HeroType.月老 => 月老技能icon, 
			HeroType.嫦娥 => 嫦娥技能icon, 
			HeroType.杨戬 => 杨戬技能icon, 
			HeroType.妲己 => 妲己技能icon, 
			HeroType.牛魔王 => 牛魔王技能icon, 
			HeroType.哪吒 => 哪吒技能icon, 
			HeroType.孙悟空 => 孙悟空技能icon, 
			HeroType.碧霄 => 碧霄技能icon, 
			HeroType.琼霄 => 琼霄技能icon, 
			HeroType.羲和 => 羲和技能icon, 
			HeroType.常羲 => 常羲技能icon, 
			HeroType.后羿 => 后羿技能icon, 
			HeroType.云霄 => 云霄技能icon, 
			HeroType.女娲 => 女娲技能icon, 
			HeroType.老子 => 老子技能icon, 
			HeroType.通天 => 通天技能icon, 
			HeroType.元始 => 元始技能icon, 
			HeroType.鸿钧 => 鸿钧技能icon, 
			HeroType.盘古 => 盘古技能icon, 
			_ => null, 
		});
	}

	public static Sprite Get职业经验值Sprite(ZhiYeType zhiYeType)
	{
		return (Sprite)(zhiYeType switch
		{
			ZhiYeType.射手 => 射手经验值, 
			ZhiYeType.战士 => 战士经验值, 
			ZhiYeType.辅助 => 辅助经验值, 
			ZhiYeType.法师 => 法师经验值, 
			ZhiYeType.控制 => 控制经验值, 
			_ => null, 
		});
	}

	public static Sprite Get品质元神Sprite(QualityType qualityType)
	{
		return (Sprite)(qualityType switch
		{
			QualityType.黄品 => 品质元神白, 
			QualityType.玄品 => 品质元神绿, 
			QualityType.地品 => 品质元神蓝, 
			QualityType.天品 => 品质元神紫, 
			QualityType.宇品 => 品质元神橙, 
			QualityType.宙品 => 品质元神粉, 
			QualityType.洪品 => 品质元神红, 
			QualityType.荒品 => 品质元神彩, 
			_ => null, 
		});
	}

	public static Sprite Get法则Sprite(HeroType heroType)
	{
		return (Sprite)(heroType switch
		{
			HeroType.哪吒 => 火, 
			HeroType.孙悟空 => 斗, 
			HeroType.碧霄 => 冰, 
			HeroType.琼霄 => 禁, 
			HeroType.云霄 => 剑, 
			HeroType.后羿 => 箭, 
			HeroType.羲和 => 日, 
			HeroType.常羲 => 月, 
			HeroType.女娲 => 造化, 
			HeroType.元始 => 原始, 
			HeroType.通天 => 诛仙, 
			HeroType.老子 => 道, 
			HeroType.鸿钧 => 鸿蒙, 
			HeroType.盘古 => 力, 
			_ => null, 
		});
	}

	private static Sprite[] Load阶数Sprites(string path)
	{
		Sprite[] array = Resources.LoadAll<Sprite>(path);
		if (array == null || array.Length == 0)
		{
			return (Sprite[])(object)new Sprite[0];
		}
		Array.Sort(array, (Sprite a, Sprite b) => 取尾部序号(((Object)a).name).CompareTo(取尾部序号(((Object)b).name)));
		return array;
	}

	private static int 取尾部序号(string spriteName)
	{
		int num = spriteName.LastIndexOf('_');
		if (num >= 0 && int.TryParse(spriteName.Substring(num + 1), out var result))
		{
			return result;
		}
		return int.MaxValue;
	}

	// 从符文图集中截取8个品质子图：起点0为第一个符文，8为第二个符文
	private static Sprite[] 取品质子图(Sprite[] 图集, int 起点)
	{
		if (图集 == null || 图集.Length < 起点 + 8)
		{
			return (Sprite[])(object)new Sprite[0];
		}
		Sprite[] array = new Sprite[8];
		Array.Copy(图集, 起点, array, 0, 8);
		return array;
	}

	public static Sprite Get法器Sprite(法器Type 法器Type, int 阶数 = 1)
	{
		if (阶数 < 1 || 阶数 > 16)
		{
			return null;
		}
		if (法器SpriteCache.TryGetValue(法器Type, out var value) && value.Length >= 阶数)
		{
			return value[阶数 - 1];
		}
		return null;
	}

	public static Sprite Get道宝Sprite(道宝Type 道宝Type)
	{
		return (Sprite)(道宝Type switch
		{
			道宝Type.混沌青莲 => 混沌青莲, 
			道宝Type.造化玉碟 => 造化玉碟, 
			道宝Type.混沌珠 => 混沌珠, 
			道宝Type.开天斧 => 开天斧, 
			道宝Type.盘古幡 => 盘古幡, 
			道宝Type.混沌钟 => 混沌钟, 
			道宝Type.诛仙剑 => 诛仙剑, 
			道宝Type.戮仙剑 => 戮仙剑, 
			道宝Type.陷仙剑 => 陷仙剑, 
			道宝Type.绝仙剑 => 绝仙剑, 
			道宝Type.玲珑塔 => 玲珑塔, 
			道宝Type.轩辕剑 => 轩辕剑, 
			道宝Type.女娲石 => 女娲石, 
			道宝Type.炼妖壶 => 炼妖壶, 
			道宝Type.玉净瓶 => 玉净瓶, 
			道宝Type.乾坤鼎 => 乾坤鼎, 
			道宝Type.菩提妙树 => 菩提妙树, 
			道宝Type.风火轮 => 风火轮, 
			道宝Type.山河社稷图 => 山河社稷图, 
			道宝Type.七宝妙树 => 七宝妙树, 
			道宝Type.天书 => 天书, 
			道宝Type.地书 => 地书, 
			道宝Type.冥书 => 冥书, 
			道宝Type.弑神枪 => 弑神枪, 
			道宝Type.定海神珠 => 定海神珠, 
			道宝Type.河图洛书 => 河图洛书, 
			道宝Type.翻天印 => 翻天印, 
			道宝Type.紫金葫芦 => 紫金葫芦, 
			道宝Type.金蛟剪 => 金蛟剪, 
			道宝Type.斩仙飞刀 => 斩仙飞刀, 
			道宝Type.五色神光 => 五色神光, 
			道宝Type.宝莲灯 => 宝莲灯, 
			道宝Type.落宝金钱 => 落宝金钱, 
			道宝Type.先天五方旗 => 先天五方旗, 
			道宝Type.照妖镜 => 照妖镜, 
			道宝Type.如意金箍棒 => 如意金箍棒, 
			_ => null, 
		});
	}

	public static Sprite Get主线关卡Sprite(主线关卡Type Type)
	{
		return (Sprite)(Type switch
		{
			主线关卡Type.花果山 => 花果山, 
			主线关卡Type.水帘洞 => 水帘洞, 
			主线关卡Type.蓬莱仙岛 => 蓬莱仙岛, 
			主线关卡Type.五行山 => 五行山, 
			主线关卡Type.傲来国 => 傲来国, 
			主线关卡Type.高老庄 => 高老庄, 
			主线关卡Type.女儿国 => 女儿国, 
			主线关卡Type.小雷音寺 => 小雷音寺, 
			主线关卡Type.平顶山 => 平顶山, 
			主线关卡Type.火焰山 => 火焰山, 
			主线关卡Type.芭蕉洞 => 芭蕉洞, 
			主线关卡Type.流沙河 => 流沙河, 
			主线关卡Type.狮驼岭 => 狮驼岭, 
			主线关卡Type.东海龙宫 => 东海龙宫, 
			主线关卡Type.冥府 => 冥府, 
			主线关卡Type.南天门 => 南天门, 
			主线关卡Type.瑶池仙境 => 瑶池仙境, 
			主线关卡Type.斩妖台 => 斩妖台, 
			主线关卡Type.御马监 => 御马监, 
			主线关卡Type.蟠桃园 => 蟠桃园, 
			主线关卡Type.兜率宫 => 兜率宫, 
			主线关卡Type.紫微宫 => 紫微宫, 
			主线关卡Type.昊天殿 => 昊天殿, 
			主线关卡Type.登天路 => 登天路, 
			主线关卡Type.欲界天 => 欲界天, 
			主线关卡Type.色界天 => 色界天, 
			主线关卡Type.无色天 => 无色天, 
			主线关卡Type.四梵天 => 四梵天, 
			主线关卡Type.玉清境清微天 => 玉清境清微天, 
			主线关卡Type.上清境禹余天 => 上清境禹余天, 
			主线关卡Type.太清境大赤天 => 太清境大赤天, 
			主线关卡Type.大罗天 => 大罗天, 
			_ => null, 
		});
	}

	public static TMP_ColorGradient Get品质TMP(QualityType Type)
	{
		return Type switch
		{
			QualityType.黄品 => 黄TMP, 
			QualityType.玄品 => 玄TMP, 
			QualityType.地品 => 地TMP, 
			QualityType.天品 => 天TMP, 
			QualityType.宇品 => 宇TMP, 
			QualityType.宙品 => 宙TMP, 
			QualityType.洪品 => 洪TMP, 
			QualityType.荒品 => 荒TMP, 
			_ => null, 
		};
	}

	public static Sprite Get城墙Sprite(城墙道具Type Type)
	{
		return (Sprite)(Type switch
		{
			城墙道具Type.不动明王阵 => 不动明王阵, 
			城墙道具Type.不周山柱 => 不周山柱, 
			城墙道具Type.不朽魂晶 => 不朽魂晶, 
			城墙道具Type.不死木 => 不死木, 
			城墙道具Type.不灭玄石 => 不灭玄石, 
			城墙道具Type.九曲黄河阵 => 九曲黄河阵, 
			城墙道具Type.初源露 => 初源露, 
			城墙道具Type.厚土珠 => 厚土珠, 
			城墙道具Type.不灭岩 => 反伤岩, 
			城墙道具Type.周天星斗大阵 => 周天星斗大阵, 
			城墙道具Type.土灵珠 => 土灵珠, 
			城墙道具Type.地髓晶 => 地髓晶, 
			城墙道具Type.大道本源 => 大道本源, 
			城墙道具Type.天命罗盘 => 天命罗盘, 
			城墙道具Type.天机石 => 天机石, 
			城墙道具Type.天罡石 => 天罡石, 
			城墙道具Type.山河阵盘 => 山河阵盘, 
			城墙道具Type.星辰沙 => 星辰沙, 
			城墙道具Type.星辰铁 => 星辰铁, 
			城墙道具Type.永恒之火 => 永恒之火, 
			城墙道具Type.混沌磐石 => 混沌磐石, 
			城墙道具Type.灵兽骨粉 => 灵兽骨粉, 
			城墙道具Type.灵石尘 => 灵石尘, 
			城墙道具Type.灵藤蔓 => 灵藤蔓, 
			城墙道具Type.玄武石 => 玄武石, 
			城墙道具Type.玄黄之气 => 玄黄之气, 
			城墙道具Type.百年桃木 => 百年桃木, 
			城墙道具Type.蛟龙骨 => 蛟龙骨, 
			城墙道具Type.血琥珀 => 血琥珀, 
			城墙道具Type.轮回印记 => 轮回印记, 
			城墙道具Type.雷击木 => 雷击木, 
			城墙道具Type.鸿蒙灵根 => 鸿蒙灵根, 
			_ => null, 
		});
	}

	public static Sprite Get城墙Icon()
	{
		if (XSingleton<PlayerData>.S.城墙等级 < 10)
		{
			return 城墙icon白;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 20)
		{
			return 城墙icon绿;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 30)
		{
			return 城墙icon蓝;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 40)
		{
			return 城墙icon紫;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 50)
		{
			return 城墙icon橙;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 60)
		{
			return 城墙icon粉;
		}
		if (XSingleton<PlayerData>.S.城墙等级 < 70)
		{
			return 城墙icon红;
		}
		return 城墙icon彩;
	}

	public static Sprite Get城墙装备背景框(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 城墙装备背景框白, 
			QualityType.玄品 => 城墙装备背景框绿, 
			QualityType.地品 => 城墙装备背景框蓝, 
			QualityType.天品 => 城墙装备背景框紫, 
			QualityType.宇品 => 城墙装备背景框橙, 
			QualityType.宙品 => 城墙装备背景框粉, 
			QualityType.洪品 => 城墙装备背景框红, 
			QualityType.荒品 => 城墙装备背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get羁绊Sprite(羁绊Type Type)
	{
		return (Sprite)(Type switch
		{
			羁绊Type.混沌归元 => 混沌归元, 
			羁绊Type.诛仙剑阵 => 诛仙剑阵, 
			羁绊Type.开天辟地 => 开天辟地, 
			羁绊Type.圣德光辉 => 圣德光辉, 
			羁绊Type.造化乾坤 => 造化乾坤, 
			羁绊Type.菩提风火 => 菩提风火, 
			羁绊Type.天地人 => 天地人, 
			羁绊Type.山河七宝 => 山河七宝, 
			羁绊Type.弑神定海 => 弑神定海, 
			羁绊Type.翻海断岳 => 翻海断岳, 
			羁绊Type.五行飞仙斩 => 五行飞仙斩, 
			羁绊Type.照落金莲 => 照落金莲, 
			羁绊Type.紫金断岳 => 紫金断岳, 
			羁绊Type.五方照落 => 五方照落, 
			_ => 道具背景框白, 
		});
	}

	public static Sprite Get羁绊背景框(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.天品 => 羁绊背景框紫, 
			QualityType.宇品 => 羁绊背景框橙, 
			QualityType.宙品 => 羁绊背景框粉, 
			QualityType.洪品 => 羁绊背景框红, 
			QualityType.荒品 => 羁绊背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get传道背景框(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 传道背景框白, 
			QualityType.玄品 => 传道背景框绿, 
			QualityType.地品 => 传道背景框蓝, 
			QualityType.天品 => 传道背景框紫, 
			QualityType.宇品 => 传道背景框橙, 
			QualityType.宙品 => 传道背景框粉, 
			QualityType.洪品 => 传道背景框红, 
			QualityType.荒品 => 传道背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get突破卡底(QualityType type)
	{
		int i = (int)type;
		return (i > 0 && i < 突破卡底列表.Length) ? 突破卡底列表[i] : null;
	}

	public static Sprite Get灵果品质框(QualityType type)
	{
		int i = (int)type;
		return (i > 0 && i < 灵果品质框列表.Length) ? 灵果品质框列表[i] : null;
	}

	public static Sprite Get突破按钮底(QualityType type)
	{
		int i = (int)type;
		return (i > 0 && i < 突破按钮底列表.Length) ? 突破按钮底列表[i] : null;
	}

	public static Sprite Get传道按钮(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 传道按钮白, 
			QualityType.玄品 => 传道按钮绿, 
			QualityType.地品 => 传道按钮蓝, 
			QualityType.天品 => 传道按钮紫, 
			QualityType.宇品 => 传道按钮橙, 
			QualityType.宙品 => 传道按钮粉, 
			QualityType.洪品 => 传道按钮红, 
			QualityType.荒品 => 传道按钮彩, 
			_ => null, 
		});
	}

	public static Sprite Get传道icon(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 传道icon白, 
			QualityType.玄品 => 传道icon绿, 
			QualityType.地品 => 传道icon蓝, 
			QualityType.天品 => 传道icon紫, 
			QualityType.宇品 => 传道icon橙, 
			QualityType.宙品 => 传道icon粉, 
			QualityType.洪品 => 传道icon红, 
			QualityType.荒品 => 传道icon彩, 
			_ => null, 
		});
	}

	public static Sprite Get突破灵物(JingJieType jingJieType, QualityType type)
	{
		return (Sprite)(jingJieType switch
		{
			JingJieType.练气 => type switch
			{
				QualityType.黄品 => 练气白, 
				QualityType.玄品 => 练气绿, 
				QualityType.地品 => 练气蓝, 
				QualityType.天品 => 练气紫, 
				QualityType.宇品 => 练气橙, 
				QualityType.宙品 => 练气粉, 
				QualityType.洪品 => 练气红, 
				QualityType.荒品 => 练气彩, 
				_ => null, 
			}, 
			JingJieType.筑基 => type switch
			{
				QualityType.黄品 => 筑基白, 
				QualityType.玄品 => 筑基绿, 
				QualityType.地品 => 筑基蓝, 
				QualityType.天品 => 筑基紫, 
				QualityType.宇品 => 筑基橙, 
				QualityType.宙品 => 筑基粉, 
				QualityType.洪品 => 筑基红, 
				QualityType.荒品 => 筑基彩, 
				_ => null, 
			}, 
			JingJieType.金丹 => type switch
			{
				QualityType.黄品 => 金丹白, 
				QualityType.玄品 => 金丹绿, 
				QualityType.地品 => 金丹蓝, 
				QualityType.天品 => 金丹紫, 
				QualityType.宇品 => 金丹橙, 
				QualityType.宙品 => 金丹粉, 
				QualityType.洪品 => 金丹红, 
				QualityType.荒品 => 金丹彩, 
				_ => null, 
			}, 
			JingJieType.元婴 => type switch
			{
				QualityType.黄品 => 元婴白, 
				QualityType.玄品 => 元婴绿, 
				QualityType.地品 => 元婴蓝, 
				QualityType.天品 => 元婴紫, 
				QualityType.宇品 => 元婴橙, 
				QualityType.宙品 => 元婴粉, 
				QualityType.洪品 => 元婴红, 
				QualityType.荒品 => 元婴彩, 
				_ => null, 
			}, 
			JingJieType.化神 => type switch
			{
				QualityType.黄品 => 化神白, 
				QualityType.玄品 => 化神绿, 
				QualityType.地品 => 化神蓝, 
				QualityType.天品 => 化神紫, 
				QualityType.宇品 => 化神橙, 
				QualityType.宙品 => 化神粉, 
				QualityType.洪品 => 化神红, 
				QualityType.荒品 => 化神彩, 
				_ => null, 
			}, 
			JingJieType.合体 => type switch
			{
				QualityType.黄品 => 合体白, 
				QualityType.玄品 => 合体绿, 
				QualityType.地品 => 合体蓝, 
				QualityType.天品 => 合体紫, 
				QualityType.宇品 => 合体橙, 
				QualityType.宙品 => 合体粉, 
				QualityType.洪品 => 合体红, 
				QualityType.荒品 => 合体彩, 
				_ => null, 
			}, 
			JingJieType.大乘 => type switch
			{
				QualityType.黄品 => 大乘白, 
				QualityType.玄品 => 大乘绿, 
				QualityType.地品 => 大乘蓝, 
				QualityType.天品 => 大乘紫, 
				QualityType.宇品 => 大乘橙, 
				QualityType.宙品 => 大乘粉, 
				QualityType.洪品 => 大乘红, 
				QualityType.荒品 => 大乘彩, 
				_ => null, 
			}, 
			JingJieType.天仙 => type switch
			{
				QualityType.黄品 => 天仙白, 
				QualityType.玄品 => 天仙绿, 
				QualityType.地品 => 天仙蓝, 
				QualityType.天品 => 天仙紫, 
				QualityType.宇品 => 天仙橙, 
				QualityType.宙品 => 天仙粉, 
				QualityType.洪品 => 天仙红, 
				QualityType.荒品 => 天仙彩, 
				_ => null, 
			}, 
			JingJieType.玄仙 => type switch
			{
				QualityType.黄品 => 玄仙白, 
				QualityType.玄品 => 玄仙绿, 
				QualityType.地品 => 玄仙蓝, 
				QualityType.天品 => 玄仙紫, 
				QualityType.宇品 => 玄仙橙, 
				QualityType.宙品 => 玄仙粉, 
				QualityType.洪品 => 玄仙红, 
				QualityType.荒品 => 玄仙彩, 
				_ => null, 
			}, 
			JingJieType.金仙 => type switch
			{
				QualityType.黄品 => 金仙白, 
				QualityType.玄品 => 金仙绿, 
				QualityType.地品 => 金仙蓝, 
				QualityType.天品 => 金仙紫, 
				QualityType.宇品 => 金仙橙, 
				QualityType.宙品 => 金仙粉, 
				QualityType.洪品 => 金仙红, 
				QualityType.荒品 => 金仙彩, 
				_ => null, 
			}, 
			JingJieType.太乙金仙 => type switch
			{
				QualityType.黄品 => 太乙金仙白, 
				QualityType.玄品 => 太乙金仙绿, 
				QualityType.地品 => 太乙金仙蓝, 
				QualityType.天品 => 太乙金仙紫, 
				QualityType.宇品 => 太乙金仙橙, 
				QualityType.宙品 => 太乙金仙粉, 
				QualityType.洪品 => 太乙金仙红, 
				QualityType.荒品 => 太乙金仙彩, 
				_ => null, 
			}, 
			JingJieType.大罗金仙 => type switch
			{
				QualityType.黄品 => 大罗金仙白, 
				QualityType.玄品 => 大罗金仙绿, 
				QualityType.地品 => 大罗金仙蓝, 
				QualityType.天品 => 大罗金仙紫, 
				QualityType.宇品 => 大罗金仙橙, 
				QualityType.宙品 => 大罗金仙粉, 
				QualityType.洪品 => 大罗金仙红, 
				QualityType.荒品 => 大罗金仙彩, 
				_ => null, 
			}, 
			JingJieType.准圣 => type switch
			{
				QualityType.黄品 => 准圣白, 
				QualityType.玄品 => 准圣绿, 
				QualityType.地品 => 准圣蓝, 
				QualityType.天品 => 准圣紫, 
				QualityType.宇品 => 准圣橙, 
				QualityType.宙品 => 准圣粉, 
				QualityType.洪品 => 准圣红, 
				QualityType.荒品 => 准圣彩, 
				_ => null, 
			}, 
			JingJieType.圣人 => type switch
			{
				QualityType.黄品 => 圣人白, 
				QualityType.玄品 => 圣人绿, 
				QualityType.地品 => 圣人蓝, 
				QualityType.天品 => 圣人紫, 
				QualityType.宇品 => 圣人橙, 
				QualityType.宙品 => 圣人粉, 
				QualityType.洪品 => 圣人红, 
				QualityType.荒品 => 圣人彩, 
				_ => null, 
			}, 
			JingJieType.天道圣人 => type switch
			{
				QualityType.黄品 => 天道圣人白, 
				QualityType.玄品 => 天道圣人绿, 
				QualityType.地品 => 天道圣人蓝, 
				QualityType.天品 => 天道圣人紫, 
				QualityType.宇品 => 天道圣人橙, 
				QualityType.宙品 => 天道圣人粉, 
				QualityType.洪品 => 天道圣人红, 
				QualityType.荒品 => 天道圣人彩, 
				_ => null, 
			}, 
			JingJieType.大道圣人 => type switch
			{
				QualityType.黄品 => 大道圣人白, 
				QualityType.玄品 => 大道圣人绿, 
				QualityType.地品 => 大道圣人蓝, 
				QualityType.天品 => 大道圣人紫, 
				QualityType.宇品 => 大道圣人橙, 
				QualityType.宙品 => 大道圣人粉, 
				QualityType.洪品 => 大道圣人红, 
				QualityType.荒品 => 大道圣人彩, 
				_ => null, 
			}, 
			JingJieType.混元圣人 => type switch
			{
				QualityType.黄品 => 混元圣人白, 
				QualityType.玄品 => 混元圣人绿, 
				QualityType.地品 => 混元圣人蓝, 
				QualityType.天品 => 混元圣人紫, 
				QualityType.宇品 => 混元圣人橙, 
				QualityType.宙品 => 混元圣人粉, 
				QualityType.洪品 => 混元圣人红, 
				QualityType.荒品 => 混元圣人彩, 
				_ => null, 
			}, 
			_ => null, 
		});
	}

	public static Sprite Get仙石Sprite(仙石Type 仙石Type, int 阶数)
	{
		if (阶数 < 1 || 阶数 > 16)
		{
			return null;
		}
		if (仙石SpriteCache.TryGetValue(仙石Type, out var sprites) && sprites != null && sprites.Length >= 阶数)
		{
			return sprites[阶数 - 1];
		}
		return null;
	}

	public static Sprite Get境界Icon(JingJieType jingJieType)
	{
		switch (jingJieType)
		{
		case JingJieType.练气:
			return 练气;
		case JingJieType.筑基:
			return 筑基;
		case JingJieType.金丹:
			return 金丹;
		case JingJieType.元婴:
			return 元婴;
		case JingJieType.化神:
			return 化神;
		case JingJieType.合体:
			return 合体;
		case JingJieType.大乘:
			return 大乘;
		case JingJieType.天仙:
			return 天仙;
		case JingJieType.玄仙:
			return 玄仙;
		case JingJieType.金仙:
			return 金仙;
		case JingJieType.太乙金仙:
			return 太乙金仙;
		case JingJieType.大罗金仙:
			return 大罗金仙;
		case JingJieType.准圣:
			return 准圣;
		case JingJieType.圣人:
			return 圣人;
		case JingJieType.天道圣人:
			return 天道圣人;
		case JingJieType.大道圣人:
			return 大道圣人;
		case JingJieType.混元圣人:
		case JingJieType.鸿蒙:
			return 混元圣人;
		default:
			return null;
		}
	}

	public static Sprite Get神物Icon(神物Type type)
	{
		return (Sprite)(type switch
		{
			神物Type.最终伤害 => 最终伤害, 
			神物Type.冷却缩减 => 冷却缩减, 
			神物Type.全元素增伤 => 全元素增伤, 
			神物Type.元素穿透溢出 => 元素人人为我, 
			神物Type.元素我为人人 => 元素我为人人, 
			神物Type.全职业增伤 => 全职业增伤, 
			神物Type.暴击率溢出 => 职业人人为我, 
			神物Type.职业我为人人 => 职业我为人人, 
			神物Type.暴击爆伤 => 暴击爆伤, 
			神物Type.二次暴击 => 二次暴击, 
			神物Type.轮回次数加伤 => 轮回次数加伤, 
			神物Type.轮回系数 => 轮回系数, 
			神物Type.时间流速加快 => 时间流速加快, 
			_ => null, 
		});
	}

	public static Sprite Get灵药Icon(灵药Type type, QualityType qualityType)
	{
		return (Sprite)(type switch
		{
			灵药Type.金银花蕊 => qualityType switch
			{
				QualityType.黄品 => 金银花蕊白, 
				QualityType.玄品 => 金银花蕊绿, 
				QualityType.地品 => 金银花蕊蓝, 
				QualityType.天品 => 金银花蕊紫, 
				QualityType.宇品 => 金银花蕊橙, 
				QualityType.宙品 => 金银花蕊粉, 
				QualityType.洪品 => 金银花蕊红, 
				QualityType.荒品 => 金银花蕊彩, 
				_ => null, 
			}, 
			灵药Type.马兜铃果 => qualityType switch
			{
				QualityType.黄品 => 马兜铃果白, 
				QualityType.玄品 => 马兜铃果绿, 
				QualityType.地品 => 马兜铃果蓝, 
				QualityType.天品 => 马兜铃果紫, 
				QualityType.宇品 => 马兜铃果橙, 
				QualityType.宙品 => 马兜铃果粉, 
				QualityType.洪品 => 马兜铃果红, 
				QualityType.荒品 => 马兜铃果彩, 
				_ => null, 
			}, 
			灵药Type.四叶参根 => qualityType switch
			{
				QualityType.黄品 => 四叶参根白, 
				QualityType.玄品 => 四叶参根绿, 
				QualityType.地品 => 四叶参根蓝, 
				QualityType.天品 => 四叶参根紫, 
				QualityType.宇品 => 四叶参根橙, 
				QualityType.宙品 => 四叶参根粉, 
				QualityType.洪品 => 四叶参根红, 
				QualityType.荒品 => 四叶参根彩, 
				_ => null, 
			}, 
			灵药Type.千年雪莲 => qualityType switch
			{
				QualityType.黄品 => 千年雪莲白, 
				QualityType.玄品 => 千年雪莲绿, 
				QualityType.地品 => 千年雪莲蓝, 
				QualityType.天品 => 千年雪莲紫, 
				QualityType.宇品 => 千年雪莲橙, 
				QualityType.宙品 => 千年雪莲粉, 
				QualityType.洪品 => 千年雪莲红, 
				QualityType.荒品 => 千年雪莲彩, 
				_ => null, 
			}, 
			灵药Type.回春草 => qualityType switch
			{
				QualityType.黄品 => 回春草白, 
				QualityType.玄品 => 回春草绿, 
				QualityType.地品 => 回春草蓝, 
				QualityType.天品 => 回春草紫, 
				QualityType.宇品 => 回春草橙, 
				QualityType.宙品 => 回春草粉, 
				QualityType.洪品 => 回春草红, 
				QualityType.荒品 => 回春草彩, 
				_ => null, 
			}, 
			灵药Type.补血花 => qualityType switch
			{
				QualityType.黄品 => 补血花白, 
				QualityType.玄品 => 补血花绿, 
				QualityType.地品 => 补血花蓝, 
				QualityType.天品 => 补血花紫, 
				QualityType.宇品 => 补血花橙, 
				QualityType.宙品 => 补血花粉, 
				QualityType.洪品 => 补血花红, 
				QualityType.荒品 => 补血花彩, 
				_ => null, 
			}, 
			灵药Type.龙纹草 => qualityType switch
			{
				QualityType.黄品 => 龙纹草白, 
				QualityType.玄品 => 龙纹草绿, 
				QualityType.地品 => 龙纹草蓝, 
				QualityType.天品 => 龙纹草紫, 
				QualityType.宇品 => 龙纹草橙, 
				QualityType.宙品 => 龙纹草粉, 
				QualityType.洪品 => 龙纹草红, 
				QualityType.荒品 => 龙纹草彩, 
				_ => null, 
			}, 
			灵药Type.九曲黄泉草 => qualityType switch
			{
				QualityType.黄品 => 九曲黄泉草白, 
				QualityType.玄品 => 九曲黄泉草绿, 
				QualityType.地品 => 九曲黄泉草蓝, 
				QualityType.天品 => 九曲黄泉草紫, 
				QualityType.宇品 => 九曲黄泉草橙, 
				QualityType.宙品 => 九曲黄泉草粉, 
				QualityType.洪品 => 九曲黄泉草红, 
				QualityType.荒品 => 九曲黄泉草彩, 
				_ => null, 
			}, 
			灵药Type.千幻蝶恋花 => qualityType switch
			{
				QualityType.黄品 => 千幻蝶恋花白, 
				QualityType.玄品 => 千幻蝶恋花绿, 
				QualityType.地品 => 千幻蝶恋花蓝, 
				QualityType.天品 => 千幻蝶恋花紫, 
				QualityType.宇品 => 千幻蝶恋花橙, 
				QualityType.宙品 => 千幻蝶恋花粉, 
				QualityType.洪品 => 千幻蝶恋花红, 
				QualityType.荒品 => 千幻蝶恋花彩, 
				_ => null, 
			}, 
			灵药Type.聚灵凝神叶 => qualityType switch
			{
				QualityType.黄品 => 聚灵凝神叶白, 
				QualityType.玄品 => 聚灵凝神叶绿, 
				QualityType.地品 => 聚灵凝神叶蓝, 
				QualityType.天品 => 聚灵凝神叶紫, 
				QualityType.宇品 => 聚灵凝神叶橙, 
				QualityType.宙品 => 聚灵凝神叶粉, 
				QualityType.洪品 => 聚灵凝神叶红, 
				QualityType.荒品 => 聚灵凝神叶彩, 
				_ => null, 
			}, 
			_ => null, 
		});
	}


	/// <summary>按阶数取丹方icon（Resources/Sprite/丹方icon/下按丹药中文名存图集，切片名_0~_15对应1~16阶）</summary>
	public static Sprite Get丹方icon(丹药Type type, int 阶数)
	{
		if (type == 丹药Type.None || 阶数 < 1 || 阶数 > 16) return null;
		if (!丹方SpriteCache.TryGetValue(type, out var sprites) || sprites == null || sprites.Length == 0)
		{
			string name = 丹药Config.丹药名Dic.TryGetValue(type, out var n) ? n : type.ToString();
			sprites = Resources.LoadAll<Sprite>($"Sprite/丹方icon/{name}");
			// LoadAll 返回顺序不保证；按切片名尾部数字排序，确保 [0]=子图0、[15]=子图15
			if (sprites != null && sprites.Length > 1)
			{
				System.Array.Sort(sprites, (a, b) =>
				{
					int.TryParse(System.Text.RegularExpressions.Regex.Replace(a.name, @"^.*_", ""), out int ai);
					int.TryParse(System.Text.RegularExpressions.Regex.Replace(b.name, @"^.*_", ""), out int bi);
					return ai.CompareTo(bi);
				});
			}
			丹方SpriteCache[type] = sprites;
		}
		if (sprites != null && sprites.Length >= 阶数) return sprites[阶数 - 1];
		return null;
	}

	/// <summary>按阶数取丹药新icon（Resources/Sprite/丹药icon/下按丹药中文名存图集，切片名_0~_15对应1~16阶）</summary>
	public static Sprite Get丹药icon(丹药Type type, int 阶数)
	{
		if (type == 丹药Type.None || 阶数 < 1 || 阶数 > 16) return null;
		if (!丹药SpriteCache.TryGetValue(type, out var sprites) || sprites == null || sprites.Length == 0)
		{
			string 名字 = 丹药Config.丹药名Dic.TryGetValue(type, out var n) ? n : type.ToString();
			sprites = Resources.LoadAll<Sprite>($"Sprite/丹药icon/{名字}");
			// LoadAll 返回顺序不保证；按切片名尾部数字排序，确保 [0]=子图0、[15]=子图15
			if (sprites != null && sprites.Length > 0)
			{
				System.Array.Sort(sprites, (a, b) =>
				{
					int.TryParse(System.Text.RegularExpressions.Regex.Replace(a.name, @"^.*_", ""), out int ai);
					int.TryParse(System.Text.RegularExpressions.Regex.Replace(b.name, @"^.*_", ""), out int bi);
					return ai.CompareTo(bi);
				});
			}
			丹药SpriteCache[type] = sprites;
		}
		if (sprites != null && sprites.Length >= 阶数) return sprites[阶数 - 1];
		return null;
	}

	public static Sprite Get丹药icon(丹药Type 丹药Type, QualityType qualityType)
	{
		// 旧版按品质取 icon 已废弃，fallback 到按阶数版本（品质枚举值 1-8 映射到阶数 1-8）
		return Get丹药icon(丹药Type, (int)qualityType);
	}

	public static Sprite GetBuffIcon(丹药Type type, QualityType qualityType)
	{
		switch (type)
		{
		case 丹药Type.修炼速度:
			switch (qualityType)
			{
			case QualityType.黄品:
				return Buff修炼速度白;
			case QualityType.玄品:
				return Buff修炼速度绿;
			case QualityType.地品:
				return Buff修炼速度蓝;
			case QualityType.天品:
				return Buff修炼速度紫;
			case QualityType.宇品:
				return Buff修炼速度橙;
			case QualityType.宙品:
				return Buff修炼速度粉;
			case QualityType.洪品:
				return Buff修炼速度红;
			case QualityType.荒品:
				return Buff修炼速度彩;
			}
			break;
		case 丹药Type.掉宝率:
			switch (qualityType)
			{
			case QualityType.黄品:
				return Buff掉宝率白;
			case QualityType.玄品:
				return Buff掉宝率绿;
			case QualityType.地品:
				return Buff掉宝率蓝;
			case QualityType.天品:
				return Buff掉宝率紫;
			case QualityType.宇品:
				return Buff掉宝率橙;
			case QualityType.宙品:
				return Buff掉宝率粉;
			case QualityType.洪品:
				return Buff掉宝率红;
			case QualityType.荒品:
				return Buff掉宝率彩;
			}
			break;
		}
		return null;
	}

	public static Sprite Get英雄神通横幅(HeroType herotype)
	{
		return (Sprite)(herotype switch
		{
			HeroType.丹童 => 丹童神通横幅, 
			HeroType.土地 => 土地神通横幅, 
			HeroType.河伯 => 河伯神通横幅, 
			HeroType.瑶池仙女 => 瑶池仙女神通横幅, 
			HeroType.石敢当 => 石敢当神通横幅, 
			HeroType.玄女 => 玄女神通横幅, 
			HeroType.龟丞相 => 龟丞相神通横幅, 
			HeroType.太白金星 => 太白金星神通横幅, 
			HeroType.多闻天王 => 多闻天王神通横幅, 
			HeroType.广目天王 => 广目天王神通横幅, 
			HeroType.雷震子 => 雷震子神通横幅, 
			HeroType.月老 => 月老神通横幅, 
			HeroType.嫦娥 => 嫦娥神通横幅, 
			HeroType.杨戬 => 杨戬神通横幅, 
			HeroType.妲己 => 妲己神通横幅, 
			HeroType.牛魔王 => 牛魔王神通横幅, 
			HeroType.哪吒 => 哪吒神通横幅, 
			HeroType.孙悟空 => 孙悟空神通横幅, 
			HeroType.碧霄 => 碧霄神通横幅, 
			HeroType.琼霄 => 琼霄神通横幅, 
			HeroType.羲和 => 羲和神通横幅, 
			HeroType.常羲 => 常羲神通横幅, 
			HeroType.后羿 => 后羿神通横幅, 
			HeroType.云霄 => 云霄神通横幅, 
			HeroType.女娲 => 女娲神通横幅, 
			HeroType.老子 => 老子神通横幅, 
			HeroType.通天 => 通天神通横幅, 
			HeroType.元始 => 元始神通横幅, 
			HeroType.鸿钧 => 鸿钧神通横幅, 
			HeroType.盘古 => 盘古神通横幅, 
			_ => null, 
		});
	}

	public static Sprite Get英雄技能树Icon(技能Type type)
	{
		return (Sprite)(type switch
		{
			技能Type.英雄伤害 => 英雄伤害, 
			技能Type.技能冷却缩减 => 技能冷却缩减, 
			技能Type.击退距离 => 击退距离, 
			技能Type.效果范围 => 效果范围, 
			技能Type.瑶池减速效果 => 瑶池减速效果, 
			技能Type.瑶池持续时间 => 瑶池持续时间, 
			技能Type.龟丞相减速 => 龟丞相减速, 
			技能Type.妲己效果 => 妲己效果, 
			技能Type.妲己持续时间 => 妲己持续时间, 
			技能Type.孙悟空挥棒次数 => 孙悟空挥棒次数, 
			技能Type.琼霄控制时长 => 琼霄控制时长, 
			技能Type.女娲效果 => 女娲效果, 
			技能Type.女娲持续时间 => 女娲持续时间, 
			技能Type.元始火种个数 => 元始火种个数, 
			技能Type.火种旋转速度 => 火种旋转速度, 
			技能Type.元始下场时间 => 元始下场时间, 
			技能Type.玄冰风弹道速度减少 => 玄冰风弹道速度减少, 
			技能Type.玄冰风每秒增长速度增加 => 玄冰风每秒增长速度增加, 
			技能Type.无极天火数量 => 无极天火数量, 
			技能Type.混沌开天拳出拳数量增加 => 混沌开天拳出拳数量增加, 
			技能Type.神通冷却时间 => 神通冷却时间, 
			技能Type.神通伤害1 => 神通伤害1, 
			技能Type.神通伤害2 => 神通伤害2, 
			技能Type.神通能量 => 神通能量, 
			技能Type.被辅助英雄伤害 => 被辅助英雄伤害, 
			技能Type.被辅助英雄暴击率 => 被辅助英雄暴击率, 
			技能Type.被辅助英雄暴击伤害 => 被辅助英雄暴击伤害, 
			技能Type.技能伤害1 => 技能伤害1, 
			技能Type.技能伤害2 => 技能伤害2, 
			技能Type.射手分裂 => 射手分裂, 
			技能Type.射手穿透 => 射手穿透, 
			技能Type.物理伤害 => 物理伤害, 
			技能Type.雷电伤害 => 雷电伤害, 
			技能Type.黑暗伤害 => 黑暗伤害, 
			技能Type.火焰伤害 => 火焰伤害, 
			技能Type.冰霜伤害 => 冰霜伤害, 
			技能Type.火焰灼烧伤害 => 火焰灼烧伤害, 
			技能Type.火焰灼烧时间 => 火焰灼烧时间, 
			技能Type.火焰灼烧最大层数 => 火焰灼烧最大层数, 
			技能Type.冰减速 => 冰减速, 
			技能Type.冰概率冰冻 => 冰概率冰冻, 
			技能Type.冰冻时间 => 冰冻时间, 
			技能Type.冰冻增伤 => 冰冻增伤, 
			技能Type.易电状态概率 => 易电状态概率, 
			技能Type.易电状态时间 => 易电状态时间, 
			技能Type.易电状态伤害 => 易电状态伤害, 
			技能Type.黑暗印记储存伤害 => 黑暗印记储存伤害, 
			技能Type.黑暗印记减少引爆层数 => 黑暗印记减少引爆层数, 
			技能Type.黑暗印记增加引爆层数 => 黑暗印记增加引爆层数, 
			技能Type.物理碎甲怪物百分比 => 物理碎甲怪物百分比, 
			技能Type.物理碎甲领主攻击百分比 => 物理碎甲领主攻击百分比, 
			技能Type.物理无抗性加伤害 => 物理无抗性加伤害, 
			技能Type.增加所有英雄伤害 => 增加所有英雄伤害, 
			技能Type.寻宝速度 => 寻宝速度, 
			技能Type.概率紫变橙 => 概率紫变橙, 
			技能Type.概率橙变粉 => 概率橙变粉, 
			技能Type.概率粉变红 => 概率粉变红, 
			技能Type.概率红变彩 => 概率红变彩, 
			技能Type.概率提升数量 => 概率提升数量, 
			技能Type.暴击率 => 暴击率, 
			技能Type.暴击伤害 => 暴击伤害, 
			技能Type.普通怪增伤 => 普通怪增伤, 
			技能Type.精英怪增伤 => 精英怪增伤, 
			技能Type.首领怪增伤 => 首领怪增伤, 
			技能Type.石敢当锤子速度 => 石敢当锤子速度, 
			技能Type.被辅助英雄普通怪伤害 => 被辅助英雄普通怪伤害, 
			技能Type.被辅助英雄精英怪伤害 => 被辅助英雄精英怪伤害, 
			技能Type.被辅助英雄首领怪伤害 => 被辅助英雄首领怪伤害, 
			技能Type.被辅助元素伤害 => 被辅助元素伤害, 
			技能Type.哪吒神通数量 => 哪吒神通数量, 
			技能Type.碧霄神通数量 => 碧霄神通数量, 
			技能Type.羲和神通数量 => 羲和神通数量, 
			技能Type.被辅助英雄技能伤害 => 被辅助英雄技能伤害, 
			技能Type.女娲神通效果 => 女娲神通效果, 
			_ => null, 
		});
	}

	public static Sprite Get英雄神通icon(HeroType herotype)
	{
		return (Sprite)(herotype switch
		{
			HeroType.丹童 => 丹童神通icon, 
			HeroType.土地 => 土地神通icon, 
			HeroType.河伯 => 河伯神通icon, 
			HeroType.瑶池仙女 => 瑶池仙女神通icon, 
			HeroType.石敢当 => 石敢当神通icon, 
			HeroType.玄女 => 玄女神通icon, 
			HeroType.龟丞相 => 龟丞相神通icon, 
			HeroType.太白金星 => 太白金星神通icon, 
			HeroType.多闻天王 => 多闻天王神通icon, 
			HeroType.广目天王 => 广目天王神通icon, 
			HeroType.雷震子 => 雷震子神通icon, 
			HeroType.月老 => 月老神通icon, 
			HeroType.嫦娥 => 嫦娥神通icon, 
			HeroType.杨戬 => 杨戬神通icon, 
			HeroType.妲己 => 妲己神通icon, 
			HeroType.牛魔王 => 牛魔王神通icon, 
			HeroType.哪吒 => 哪吒神通icon, 
			HeroType.孙悟空 => 孙悟空神通icon, 
			HeroType.碧霄 => 碧霄神通icon, 
			HeroType.琼霄 => 琼霄神通icon, 
			HeroType.羲和 => 羲和神通icon, 
			HeroType.常羲 => 常羲神通icon, 
			HeroType.后羿 => 后羿神通icon, 
			HeroType.云霄 => 云霄神通icon, 
			HeroType.女娲 => 女娲神通icon, 
			HeroType.老子 => 老子神通icon, 
			HeroType.通天 => 通天神通icon, 
			HeroType.元始 => 元始神通icon, 
			HeroType.鸿钧 => 鸿钧神通icon, 
			HeroType.盘古 => 盘古神通icon, 
			_ => null, 
		});
	}

	public static Sprite Get英雄背景框(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 英雄背景框白, 
			QualityType.玄品 => 英雄背景框绿, 
			QualityType.地品 => 英雄背景框蓝, 
			QualityType.天品 => 英雄背景框紫, 
			QualityType.宇品 => 英雄背景框橙, 
			QualityType.宙品 => 英雄背景框粉, 
			QualityType.洪品 => 英雄背景框红, 
			QualityType.荒品 => 英雄背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get编队界面英雄背景框(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 编队界面英雄背景框白, 
			QualityType.玄品 => 编队界面英雄背景框绿, 
			QualityType.地品 => 编队界面英雄背景框蓝, 
			QualityType.天品 => 编队界面英雄背景框紫, 
			QualityType.宇品 => 编队界面英雄背景框橙, 
			QualityType.宙品 => 编队界面英雄背景框粉, 
			QualityType.洪品 => 编队界面英雄背景框红, 
			QualityType.荒品 => 编队界面英雄背景框彩, 
			_ => null, 
		});
	}


	public static Sprite Get英雄编队卡框(QualityType type)
	{
		Sprite sp=null;
		switch (type)
		{
			case QualityType.黄品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/白");
				break;
			case QualityType.玄品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/绿");
				break;
			case QualityType.地品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/蓝");
				break;
			case QualityType.天品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/紫");
				break;
			case QualityType.宇品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/橙");
				break;
			case QualityType.宙品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/粉");
				break;
			case QualityType.洪品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/红");
				break;
			case QualityType.荒品:
				sp = Resources.Load<Sprite>("Sprite/英雄编队新/卡框/彩");
				break;
		}
		return sp;
	}

	public static Sprite Get英雄平台Sprite(HeroType herotype)
	{
		return (Sprite)(herotype switch
		{
			HeroType.丹童 => 丹童平台, 
			HeroType.土地 => 土地平台, 
			HeroType.河伯 => 河伯平台, 
			HeroType.瑶池仙女 => 瑶池仙女平台, 
			HeroType.石敢当 => 石敢当平台, 
			HeroType.玄女 => 玄女平台, 
			HeroType.龟丞相 => 龟丞相平台, 
			HeroType.太白金星 => 太白金星平台, 
			HeroType.多闻天王 => 多闻天王平台, 
			HeroType.广目天王 => 广目天王平台, 
			HeroType.雷震子 => 雷震子平台, 
			HeroType.月老 => 月老平台, 
			HeroType.嫦娥 => 嫦娥平台, 
			HeroType.杨戬 => 杨戬平台, 
			HeroType.妲己 => 妲己平台, 
			HeroType.牛魔王 => 牛魔王平台, 
			HeroType.哪吒 => 哪吒平台, 
			HeroType.孙悟空 => 孙悟空平台, 
			HeroType.碧霄 => 碧霄平台, 
			HeroType.琼霄 => 琼霄平台, 
			HeroType.羲和 => 羲和平台, 
			HeroType.常羲 => 常羲平台, 
			HeroType.后羿 => 后羿平台, 
			HeroType.云霄 => 云霄平台, 
			HeroType.女娲 => 女娲平台, 
			HeroType.老子 => 老子平台, 
			HeroType.通天 => 通天平台, 
			HeroType.元始 => 元始平台, 
			HeroType.鸿钧 => 鸿钧平台, 
			HeroType.盘古 => 盘古平台, 
			_ => null, 
		});
	}

	public static Sprite Get符文Sprite(符文Type type, QualityType quality)
	{
		int index = (int)quality - 1;
		if (type == 符文Type.None || index < 0 || index > 7)
		{
			return null;
		}
		if (符文SpriteCache.TryGetValue(type, out var arr) && arr.Length > index)
		{
			return arr[index];
		}
		return null;
	}

	public static Sprite Get女供奉Sprite()
	{
		return Get女供奉Sprite(Random.Range(1, 31));
	}

	public static Sprite Get女供奉Sprite(int id)
	{
		return (Sprite)(id switch
		{
			1 => 女供奉1, 
			2 => 女供奉2, 
			3 => 女供奉3, 
			4 => 女供奉4, 
			5 => 女供奉5, 
			6 => 女供奉6, 
			7 => 女供奉7, 
			8 => 女供奉8, 
			9 => 女供奉9, 
			10 => 女供奉10, 
			11 => 女供奉11, 
			12 => 女供奉12, 
			13 => 女供奉13, 
			14 => 女供奉14, 
			15 => 女供奉15, 
			16 => 女供奉16, 
			17 => 女供奉17, 
			18 => 女供奉18, 
			19 => 女供奉19, 
			20 => 女供奉20, 
			21 => 女供奉21, 
			22 => 女供奉22, 
			23 => 女供奉23, 
			24 => 女供奉24, 
			25 => 女供奉25, 
			26 => 女供奉26, 
			27 => 女供奉27, 
			28 => 女供奉28, 
			29 => 女供奉29, 
			30 => 女供奉30, 
			_ => 女供奉1, 
		});
	}

	public static Sprite Get领主数值icon(建筑Type 建筑type)
	{
		return (Sprite)(建筑type switch
		{
			建筑Type.功德碑 => 德, 
			建筑Type.玄铁洞 => 铁, 
			建筑Type.矿场 => 矿, 
			建筑Type.炼丹室 => 丹, 
			建筑Type.炼器室 => 器, 
			建筑Type.坊市 => 坊, 
			建筑Type.灵兽坊 => 兽, 
			建筑Type.仙女阁 => 仙, 
			建筑Type.地脉 => 玉, 
			建筑Type.聚贤阁 => 贤, 
			_ => null, 
		});
	}

	public static Sprite Get供奉特性标签(供奉品质Type 供奉品质Type)
	{
		return (Sprite)(供奉品质Type switch
		{
			供奉品质Type.凡 => 供奉特性标签白, 
			供奉品质Type.灵 => 供奉特性标签蓝, 
			供奉品质Type.仙 => 供奉特性标签橙, 
			供奉品质Type.圣 => 供奉特性标签红, 
			供奉品质Type.道 => 供奉特性标签彩, 
			_ => null, 
		});
	}
	
	public static Sprite Get供奉特性标签(QualityType QualityType)
	{
		return (Sprite)(QualityType switch
		{
			QualityType.黄品 => 供奉特性标签白, 
			QualityType.地品 => 供奉特性标签蓝, 
			QualityType.宇品 => 供奉特性标签橙, 
			QualityType.洪品 => 供奉特性标签红, 
			QualityType.荒品 => 供奉特性标签彩, 
			_ => null, 
		});
	}

	public static Sprite Get供奉品质标签(供奉品质Type 供奉品质Type)
	{
		return (Sprite)(供奉品质Type switch
		{
			供奉品质Type.凡 => 供奉品质标签白, 
			供奉品质Type.灵 => 供奉品质标签蓝, 
			供奉品质Type.仙 => 供奉品质标签橙, 
			供奉品质Type.圣 => 供奉品质标签红, 
			供奉品质Type.道 => 供奉品质标签彩, 
			_ => null, 
		});
	}

	public static Sprite Get道场建筑Sprite(建筑Type type)
	{
		return (Sprite)(type switch
		{
			建筑Type.矿场 => 道场矿场, 
			建筑Type.坊市 => 道场坊市, 
			建筑Type.聚贤阁 => 道场聚贤阁, 
			建筑Type.灵兽坊 => 道场灵兽坊, 
			建筑Type.灵植园 => 道场灵植园, 
			建筑Type.仙女阁 => 道场仙女阁, 
			建筑Type.地脉 => 道场地脉, 
			建筑Type.领主府 => 道场领主府, 
			建筑Type.炼丹室 => 道场炼丹室, 
			建筑Type.炼器室 => 道场炼器室, 
			建筑Type.玄铁洞 => 道场玄铁洞, 
			建筑Type.功德碑 => 道场功德碑, 
			_ => null, 
		});
	}

	/// <summary>建筑列表缩略图：新美术有 7 座，其余建筑沿用旧的建筑立绘。</summary>
	public static Sprite Get领主府建筑缩略图(建筑Type type)
	{
		return 领主府建筑缩略图.TryGetValue(type, out var sprite) ? sprite : Get道场建筑Sprite(type);
	}

	/// <summary>建筑详情大图：新美术有 7 座，其余建筑沿用旧的建筑立绘。</summary>
	public static Sprite Get领主府建筑大图(建筑Type type)
	{
		return 领主府建筑大图.TryGetValue(type, out var sprite) ? sprite : Get道场建筑Sprite(type);
	}

	/// <summary>升级效果表底：聚贤阁/领主府/灵植园三张整表，其余按行数用单行/双行裁剪版，未列出的返回 null 走旧表。</summary>
	public static Sprite Get领主府升级表(建筑Type type)
	{
		return (Sprite)(type switch
		{
			建筑Type.聚贤阁 => 领主府升级表聚贤阁, 
			建筑Type.领主府 => 领主府升级表领主府, 
			建筑Type.灵植园 => 领主府升级表灵植园, 
			建筑Type.矿场 => 领主府升级表单行产出, 
			建筑Type.玄铁洞 => 领主府升级表单行产出, 
			建筑Type.地脉 => 领主府升级表单行产出, 
			建筑Type.功德碑 => 领主府升级表单行产出, 
			建筑Type.仙女阁 => 领主府升级表单行产出, 
			建筑Type.坊市 => 领主府升级表单行产出, 
			建筑Type.炼丹室 => 领主府升级表双行, 
			建筑Type.炼器室 => 领主府升级表双行, 
			建筑Type.灵兽坊 => 领主府升级表双行, 
			_ => null, 
		});
	}

	/// <summary>建筑详情大图左上角坐标（1920x1080 画布，左上原点），表里没列到的按右对齐兜底。</summary>
	public static Vector2 Get领主府建筑大图位置(建筑Type type, float 宽, float 高)
	{
		switch (type)
		{
			case 建筑Type.聚贤阁: return new Vector2(1240, 225);
			case 建筑Type.领主府: return new Vector2(1211, 233);
			case 建筑Type.灵植园: return new Vector2(1211, 239);
			case 建筑Type.炼器室: return new Vector2(1766 - 宽, 176);
			case 建筑Type.坊市: return new Vector2(1766 - 宽, 240);
			case 建筑Type.灵兽坊: return new Vector2(1766 - 宽, 228);
			case 建筑Type.仙女阁: return new Vector2(1766 - 宽, 280);
			// 旧立绘 455x347 原本就摆在这里
			default: return new Vector2(1268, 223);
		}
	}

	public static Sprite Get法器材料Sprite(法器材料Type 法器材料Type, int 阶数)
	{
		if (阶数 < 1 || 阶数 > 16)
		{
			return null;
		}
		if (材料SpriteCache.TryGetValue(法器材料Type, out var value) && value.Length >= 阶数)
		{
			return value[阶数 - 1];
		}
		return null;
	}

	[Obsolete("请使用 Get法器材料Sprite(法器材料Type type, int 阶数) 代替")]
	public static Sprite Get法器材料Sprite(法器材料Type 法器材料Type, QualityType qualityType)
	{
		if (qualityType < QualityType.黄品 || qualityType > (QualityType)16)
		{
			return null;
		}
		return Get法器材料Sprite(法器材料Type, (int)qualityType);
	}

	public static Sprite Get灵兽Sprite(灵兽Type 灵兽Type)
	{
		return (Sprite)(灵兽Type switch
		{
			灵兽Type.火1 => 火1, 
			灵兽Type.火2 => 火2, 
			灵兽Type.火3 => 火3, 
			灵兽Type.火4 => 火4, 
			灵兽Type.火5 => 火5, 
			灵兽Type.火6 => 火6, 
			灵兽Type.火7 => 火7, 
			灵兽Type.火8 => 火8, 
			灵兽Type.电1 => 电1, 
			灵兽Type.电2 => 电2, 
			灵兽Type.电3 => 电3, 
			灵兽Type.电4 => 电4, 
			灵兽Type.电5 => 电5, 
			灵兽Type.电6 => 电6, 
			灵兽Type.电7 => 电7, 
			灵兽Type.电8 => 电8, 
			灵兽Type.物1 => 物1, 
			灵兽Type.物2 => 物2, 
			灵兽Type.物3 => 物3, 
			灵兽Type.物4 => 物4, 
			灵兽Type.物5 => 物5, 
			灵兽Type.物6 => 物6, 
			灵兽Type.物7 => 物7, 
			灵兽Type.物8 => 物8, 
			灵兽Type.冰1 => 冰1, 
			灵兽Type.冰2 => 冰2, 
			灵兽Type.冰3 => 冰3, 
			灵兽Type.冰4 => 冰4, 
			灵兽Type.冰5 => 冰5, 
			灵兽Type.冰6 => 冰6, 
			灵兽Type.冰7 => 冰7, 
			灵兽Type.冰8 => 冰8, 
			灵兽Type.暗1 => 暗1, 
			灵兽Type.暗2 => 暗2, 
			灵兽Type.暗3 => 暗3, 
			灵兽Type.暗4 => 暗4, 
			灵兽Type.暗5 => 暗5, 
			灵兽Type.暗6 => 暗6, 
			灵兽Type.暗7 => 暗7, 
			灵兽Type.暗8 => 暗8, 
			_ => null, 
		});
	}

	public static Sprite Get仙子Icon(仙子Type 仙子Type)
	{
		return (Sprite)(仙子Type switch
		{
			仙子Type.伤害 => 仙子icon1, 
			仙子Type.合欢 => 仙子icon13, 
			仙子Type.灵兽 => 仙子icon9, 
			仙子Type.炼器 => 仙子icon14, 
			仙子Type.炼丹 => 仙子icon12, 
			仙子Type.掉宝 => 仙子icon11, 
			仙子Type.时间流速 => 仙子icon3, 
			仙子Type.功法 => 仙子icon8, 
			仙子Type.符文 => 仙子icon10, 
			仙子Type.领主装备 => 仙子icon7, 
			_ => null, 
		});
	}

	public static Sprite Get仙子头像(仙子Type 仙子Type)
	{
		return (Sprite)(仙子Type switch
		{
			仙子Type.伤害 => 仙子头像1, 
			仙子Type.合欢 => 仙子头像13, 
			仙子Type.灵兽 => 仙子头像9, 
			仙子Type.炼器 => 仙子头像14, 
			仙子Type.炼丹 => 仙子头像12, 
			仙子Type.掉宝 => 仙子头像11, 
			仙子Type.时间流速 => 仙子头像3, 
			仙子Type.功法 => 仙子头像8, 
			仙子Type.符文 => 仙子头像10, 
			仙子Type.领主装备 => 仙子头像7, 
			_ => null, 
		});
	}

	public static Sprite Get灵植幼苗Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英幼苗, 
			灵植Type.曜日葵 => 曜日葵幼苗, 
			灵植Type.幻音铃 => 幻音铃幼苗, 
			灵植Type.幻紫玫 => 幻紫玫幼苗, 
			灵植Type.九幽紫 => 九幽紫幼苗, 
			灵植Type.赤焰百合 => 赤焰百合幼苗, 
			灵植Type.碧海螺 => 碧海螺幼苗, 
			灵植Type.粉面佛莲 => 粉面佛莲幼苗, 
			灵植Type.紫幽草 => 紫幽草幼苗, 
			灵植Type.三生花 => 三生花幼苗, 
			灵植Type.向阳花 => 向阳花幼苗, 
			灵植Type.白玉玲 => 白玉玲幼苗, 
			灵植Type.赤阳花 => 赤阳花幼苗, 
			灵植Type.寒星兰 => 寒星兰幼苗, 
			灵植Type.赤霞花 => 赤霞花幼苗, 
			灵植Type.惊雷子 => 惊雷子幼苗, 
			灵植Type.幽兰铃 => 幽兰铃幼苗, 
			灵植Type.空谷幽兰 => 空谷幽兰幼苗, 
			灵植Type.醉仙球 => 醉仙球幼苗, 
			灵植Type.醉仙菌 => 醉仙菌幼苗, 
			灵植Type.太素花 => 太素花幼苗, 
			灵植Type.灵犀铃 => 灵犀铃幼苗, 
			灵植Type.血菩提 => 血菩提幼苗, 
			灵植Type.紫晶铃 => 紫晶铃幼苗, 
			灵植Type.招财草 => 招财草幼苗, 
			灵植Type.粉霞仙 => 粉霞仙幼苗, 
			灵植Type.黄龙掌 => 黄龙掌幼苗, 
			灵植Type.玄冰魄 => 玄冰魄幼苗, 
			灵植Type.修罗花 => 修罗花幼苗, 
			灵植Type.金乌葵 => 金乌葵幼苗, 
			灵植Type.幻樱木 => 幻樱木幼苗, 
			灵植Type.白玉莲 => 白玉莲幼苗, 
			_ => null, 
		});
	}

	public static Sprite Get灵植成长Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英成长, 
			灵植Type.曜日葵 => 曜日葵成长, 
			灵植Type.幻音铃 => 幻音铃成长, 
			灵植Type.幻紫玫 => 幻紫玫成长, 
			灵植Type.九幽紫 => 九幽紫成长, 
			灵植Type.赤焰百合 => 赤焰百合成长, 
			灵植Type.碧海螺 => 碧海螺成长, 
			灵植Type.粉面佛莲 => 粉面佛莲成长, 
			灵植Type.紫幽草 => 紫幽草成长, 
			灵植Type.三生花 => 三生花成长, 
			灵植Type.向阳花 => 向阳花成长, 
			灵植Type.白玉玲 => 白玉玲成长, 
			灵植Type.赤阳花 => 赤阳花成长, 
			灵植Type.寒星兰 => 寒星兰成长, 
			灵植Type.赤霞花 => 赤霞花成长, 
			灵植Type.惊雷子 => 惊雷子成长, 
			灵植Type.幽兰铃 => 幽兰铃成长, 
			灵植Type.空谷幽兰 => 空谷幽兰成长, 
			灵植Type.醉仙球 => 醉仙球成长, 
			灵植Type.醉仙菌 => 醉仙菌成长, 
			灵植Type.太素花 => 太素花成长, 
			灵植Type.灵犀铃 => 灵犀铃成长, 
			灵植Type.血菩提 => 血菩提成长, 
			灵植Type.紫晶铃 => 紫晶铃成长, 
			灵植Type.招财草 => 招财草成长, 
			灵植Type.粉霞仙 => 粉霞仙成长, 
			灵植Type.黄龙掌 => 黄龙掌成长, 
			灵植Type.玄冰魄 => 玄冰魄成长, 
			灵植Type.修罗花 => 修罗花成长, 
			灵植Type.金乌葵 => 金乌葵成长, 
			灵植Type.幻樱木 => 幻樱木成长, 
			灵植Type.白玉莲 => 白玉莲成长, 
			_ => null, 
		});
	}

	public static Sprite Get灵植成熟Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英成熟, 
			灵植Type.曜日葵 => 曜日葵成熟, 
			灵植Type.幻音铃 => 幻音铃成熟, 
			灵植Type.幻紫玫 => 幻紫玫成熟, 
			灵植Type.九幽紫 => 九幽紫成熟, 
			灵植Type.赤焰百合 => 赤焰百合成熟, 
			灵植Type.碧海螺 => 碧海螺成熟, 
			灵植Type.粉面佛莲 => 粉面佛莲成熟, 
			灵植Type.紫幽草 => 紫幽草成熟, 
			灵植Type.三生花 => 三生花成熟, 
			灵植Type.向阳花 => 向阳花成熟, 
			灵植Type.白玉玲 => 白玉玲成熟, 
			灵植Type.赤阳花 => 赤阳花成熟, 
			灵植Type.寒星兰 => 寒星兰成熟, 
			灵植Type.赤霞花 => 赤霞花成熟, 
			灵植Type.惊雷子 => 惊雷子成熟, 
			灵植Type.幽兰铃 => 幽兰铃成熟, 
			灵植Type.空谷幽兰 => 空谷幽兰成熟, 
			灵植Type.醉仙球 => 醉仙球成熟, 
			灵植Type.醉仙菌 => 醉仙菌成熟, 
			灵植Type.太素花 => 太素花成熟, 
			灵植Type.灵犀铃 => 灵犀铃成熟, 
			灵植Type.血菩提 => 血菩提成熟, 
			灵植Type.紫晶铃 => 紫晶铃成熟, 
			灵植Type.招财草 => 招财草成熟, 
			灵植Type.粉霞仙 => 粉霞仙成熟, 
			灵植Type.黄龙掌 => 黄龙掌成熟, 
			灵植Type.玄冰魄 => 玄冰魄成熟, 
			灵植Type.修罗花 => 修罗花成熟, 
			灵植Type.金乌葵 => 金乌葵成熟, 
			灵植Type.幻樱木 => 幻樱木成熟, 
			灵植Type.白玉莲 => 白玉莲成熟, 
			_ => null, 
		});
	}

	public static Sprite Get灵植变异Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英变异, 
			灵植Type.曜日葵 => 曜日葵变异, 
			灵植Type.幻音铃 => 幻音铃变异, 
			灵植Type.幻紫玫 => 幻紫玫变异, 
			灵植Type.九幽紫 => 九幽紫变异, 
			灵植Type.赤焰百合 => 赤焰百合变异, 
			灵植Type.碧海螺 => 碧海螺变异, 
			灵植Type.粉面佛莲 => 粉面佛莲变异, 
			灵植Type.紫幽草 => 紫幽草变异, 
			灵植Type.三生花 => 三生花变异, 
			灵植Type.向阳花 => 向阳花变异, 
			灵植Type.白玉玲 => 白玉玲变异, 
			灵植Type.赤阳花 => 赤阳花变异, 
			灵植Type.寒星兰 => 寒星兰变异, 
			灵植Type.赤霞花 => 赤霞花变异, 
			灵植Type.惊雷子 => 惊雷子变异, 
			灵植Type.幽兰铃 => 幽兰铃变异, 
			灵植Type.空谷幽兰 => 空谷幽兰变异, 
			灵植Type.醉仙球 => 醉仙球变异, 
			灵植Type.醉仙菌 => 醉仙菌变异, 
			灵植Type.太素花 => 太素花变异, 
			灵植Type.灵犀铃 => 灵犀铃变异, 
			灵植Type.血菩提 => 血菩提变异, 
			灵植Type.紫晶铃 => 紫晶铃变异, 
			灵植Type.招财草 => 招财草变异, 
			灵植Type.粉霞仙 => 粉霞仙变异, 
			灵植Type.黄龙掌 => 黄龙掌变异, 
			灵植Type.玄冰魄 => 玄冰魄变异, 
			灵植Type.修罗花 => 修罗花变异, 
			灵植Type.金乌葵 => 金乌葵变异, 
			灵植Type.幻樱木 => 幻樱木变异, 
			灵植Type.白玉莲 => 白玉莲变异, 
			_ => null, 
		});
	}

	public static Sprite Get灵植种子Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英种子, 
			灵植Type.曜日葵 => 曜日葵种子, 
			灵植Type.幻音铃 => 幻音铃种子, 
			灵植Type.幻紫玫 => 幻紫玫种子, 
			灵植Type.九幽紫 => 九幽紫种子, 
			灵植Type.赤焰百合 => 赤焰百合种子, 
			灵植Type.碧海螺 => 碧海螺种子, 
			灵植Type.粉面佛莲 => 粉面佛莲种子, 
			灵植Type.紫幽草 => 紫幽草种子, 
			灵植Type.三生花 => 三生花种子, 
			灵植Type.向阳花 => 向阳花种子, 
			灵植Type.白玉玲 => 白玉玲种子, 
			灵植Type.赤阳花 => 赤阳花种子, 
			灵植Type.寒星兰 => 寒星兰种子, 
			灵植Type.赤霞花 => 赤霞花种子, 
			灵植Type.惊雷子 => 惊雷子种子, 
			灵植Type.幽兰铃 => 幽兰铃种子, 
			灵植Type.空谷幽兰 => 空谷幽兰种子, 
			灵植Type.醉仙球 => 醉仙球种子, 
			灵植Type.醉仙菌 => 醉仙菌种子, 
			灵植Type.太素花 => 太素花种子, 
			灵植Type.灵犀铃 => 灵犀铃种子, 
			灵植Type.血菩提 => 血菩提种子, 
			灵植Type.紫晶铃 => 紫晶铃种子, 
			灵植Type.招财草 => 招财草种子, 
			灵植Type.粉霞仙 => 粉霞仙种子, 
			灵植Type.黄龙掌 => 黄龙掌种子, 
			灵植Type.玄冰魄 => 玄冰魄种子, 
			灵植Type.修罗花 => 修罗花种子, 
			灵植Type.金乌葵 => 金乌葵种子, 
			灵植Type.幻樱木 => 幻樱木种子, 
			灵植Type.白玉莲 => 白玉莲种子, 
			_ => null, 
		});
	}

	public static Sprite Get灵植收获Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英收获, 
			灵植Type.曜日葵 => 曜日葵收获, 
			灵植Type.幻音铃 => 幻音铃收获, 
			灵植Type.幻紫玫 => 幻紫玫收获, 
			灵植Type.九幽紫 => 九幽紫收获, 
			灵植Type.赤焰百合 => 赤焰百合收获, 
			灵植Type.碧海螺 => 碧海螺收获, 
			灵植Type.粉面佛莲 => 粉面佛莲收获, 
			灵植Type.紫幽草 => 紫幽草收获, 
			灵植Type.三生花 => 三生花收获, 
			灵植Type.向阳花 => 向阳花收获, 
			灵植Type.白玉玲 => 白玉玲收获, 
			灵植Type.赤阳花 => 赤阳花收获, 
			灵植Type.寒星兰 => 寒星兰收获, 
			灵植Type.赤霞花 => 赤霞花收获, 
			灵植Type.惊雷子 => 惊雷子收获, 
			灵植Type.幽兰铃 => 幽兰铃收获, 
			灵植Type.空谷幽兰 => 空谷幽兰收获, 
			灵植Type.醉仙球 => 醉仙球收获, 
			灵植Type.醉仙菌 => 醉仙菌收获, 
			灵植Type.太素花 => 太素花收获, 
			灵植Type.灵犀铃 => 灵犀铃收获, 
			灵植Type.血菩提 => 血菩提收获, 
			灵植Type.紫晶铃 => 紫晶铃收获, 
			灵植Type.招财草 => 招财草收获, 
			灵植Type.粉霞仙 => 粉霞仙收获, 
			灵植Type.黄龙掌 => 黄龙掌收获, 
			灵植Type.玄冰魄 => 玄冰魄收获, 
			灵植Type.修罗花 => 修罗花收获, 
			灵植Type.金乌葵 => 金乌葵收获, 
			灵植Type.幻樱木 => 幻樱木收获, 
			灵植Type.白玉莲 => 白玉莲收获, 
			_ => null, 
		});
	}

	public static Sprite Get灵植变异收获Sprite(灵植Type 灵植Type)
	{
		return (Sprite)(灵植Type switch
		{
			灵植Type.紫云英 => 紫云英变异收获, 
			灵植Type.曜日葵 => 曜日葵变异收获, 
			灵植Type.幻音铃 => 幻音铃变异收获, 
			灵植Type.幻紫玫 => 幻紫玫变异收获, 
			灵植Type.九幽紫 => 九幽紫变异收获, 
			灵植Type.赤焰百合 => 赤焰百合变异收获, 
			灵植Type.碧海螺 => 碧海螺变异收获, 
			灵植Type.粉面佛莲 => 粉面佛莲变异收获, 
			灵植Type.紫幽草 => 紫幽草变异收获, 
			灵植Type.三生花 => 三生花变异收获, 
			灵植Type.向阳花 => 向阳花变异收获, 
			灵植Type.白玉玲 => 白玉玲变异收获, 
			灵植Type.赤阳花 => 赤阳花变异收获, 
			灵植Type.寒星兰 => 寒星兰变异收获, 
			灵植Type.赤霞花 => 赤霞花变异收获, 
			灵植Type.惊雷子 => 惊雷子变异收获, 
			灵植Type.幽兰铃 => 幽兰铃变异收获, 
			灵植Type.空谷幽兰 => 空谷幽兰变异收获, 
			灵植Type.醉仙球 => 醉仙球变异收获, 
			灵植Type.醉仙菌 => 醉仙菌变异收获, 
			灵植Type.太素花 => 太素花变异收获, 
			灵植Type.灵犀铃 => 灵犀铃变异收获, 
			灵植Type.血菩提 => 血菩提变异收获, 
			灵植Type.紫晶铃 => 紫晶铃变异收获, 
			灵植Type.招财草 => 招财草变异收获, 
			灵植Type.粉霞仙 => 粉霞仙变异收获, 
			灵植Type.黄龙掌 => 黄龙掌变异收获, 
			灵植Type.玄冰魄 => 玄冰魄变异收获, 
			灵植Type.修罗花 => 修罗花变异收获, 
			灵植Type.金乌葵 => 金乌葵变异收获, 
			灵植Type.幻樱木 => 幻樱木变异收获, 
			灵植Type.白玉莲 => 白玉莲变异收获, 
			_ => null, 
		});
	}

	public static Sprite Get土地Sprite(土地Type 土地Type)
	{
		return (Sprite)(土地Type switch
		{
			土地Type.普通土地 => 土地默认, 
			土地Type.黑土地 => 黑土地, 
			土地Type.紫土地 => 紫土地, 
			土地Type.金土地 => 金土地, 
			土地Type.红土地 => 红土地, 
			_ => null, 
		});
	}

	public static Sprite Get土地亮Sprite(土地Type 土地Type)
	{
		return (Sprite)(土地Type switch
		{
			土地Type.普通土地 => 土地默认亮, 
			土地Type.黑土地 => 黑土地亮, 
			土地Type.紫土地 => 紫土地亮, 
			土地Type.金土地 => 金土地亮, 
			土地Type.红土地 => 红土地亮, 
			_ => null, 
		});
	}

	public static Sprite Get作物品质背景框(QualityType qualityType)
	{
		return (Sprite)(qualityType switch
		{
			QualityType.黄品 => 作物品质背景框白, 
			QualityType.玄品 => 作物品质背景框绿, 
			QualityType.地品 => 作物品质背景框蓝, 
			QualityType.天品 => 作物品质背景框紫, 
			QualityType.宇品 => 作物品质背景框橙, 
			QualityType.宙品 => 作物品质背景框粉, 
			QualityType.洪品 => 作物品质背景框红, 
			QualityType.荒品 => 作物品质背景框彩, 
			_ => null, 
		});
	}

	public static Sprite Get肥料Icon(肥料Type 肥料Type, QualityType QualityType)
	{
		return (Sprite)(肥料Type switch
		{
			肥料Type.提速 => QualityType switch
			{
				QualityType.黄品 => 提速肥料白, 
				QualityType.玄品 => 提速肥料绿, 
				QualityType.地品 => 提速肥料蓝, 
				QualityType.天品 => 提速肥料紫, 
				QualityType.宇品 => 提速肥料橙, 
				QualityType.宙品 => 提速肥料粉, 
				QualityType.洪品 => 提速肥料红, 
				QualityType.荒品 => 提速肥料彩, 
				_ => null, 
			}, 
			肥料Type.增产 => QualityType switch
			{
				QualityType.黄品 => 增产肥料白, 
				QualityType.玄品 => 增产肥料绿, 
				QualityType.地品 => 增产肥料蓝, 
				QualityType.天品 => 增产肥料紫, 
				QualityType.宇品 => 增产肥料橙, 
				QualityType.宙品 => 增产肥料粉, 
				QualityType.洪品 => 增产肥料红, 
				QualityType.荒品 => 增产肥料彩, 
				_ => null, 
			}, 
			肥料Type.延时 => QualityType switch
			{
				QualityType.黄品 => 延时肥料白, 
				QualityType.玄品 => 延时肥料绿, 
				QualityType.地品 => 延时肥料蓝, 
				QualityType.天品 => 延时肥料紫, 
				QualityType.宇品 => 延时肥料橙, 
				QualityType.宙品 => 延时肥料粉, 
				QualityType.洪品 => 延时肥料红, 
				QualityType.荒品 => 延时肥料彩, 
				_ => null, 
			}, 
			肥料Type.异化 => QualityType switch
			{
				QualityType.黄品 => 异化肥料白, 
				QualityType.玄品 => 异化肥料绿, 
				QualityType.地品 => 异化肥料蓝, 
				QualityType.天品 => 异化肥料紫, 
				QualityType.宇品 => 异化肥料橙, 
				QualityType.宙品 => 异化肥料粉, 
				QualityType.洪品 => 异化肥料红, 
				QualityType.荒品 => 异化肥料彩, 
				_ => null, 
			}, 
			_ => null, 
		});
	}

	public static Sprite Get灵植背包格子(QualityType type)
	{
		return (Sprite)(type switch
		{
			QualityType.黄品 => 灵植背包格子白, 
			QualityType.玄品 => 灵植背包格子绿, 
			QualityType.地品 => 灵植背包格子蓝, 
			QualityType.天品 => 灵植背包格子紫, 
			QualityType.宇品 => 灵植背包格子橙, 
			QualityType.宙品 => 灵植背包格子粉, 
			QualityType.洪品 => 灵植背包格子红, 
			QualityType.荒品 => 灵植背包格子彩, 
			_ => null, 
		});
	}

	/// <summary>品质对应的 V03 切图文件名前缀</summary>
	private static string 品质切图名(QualityType type)
	{
		return (string)(type switch
		{
			QualityType.黄品 => "黄品", 
			QualityType.玄品 => "玄品", 
			QualityType.地品 => "地品", 
			QualityType.天品 => "天品", 
			QualityType.宇品 => "宇品", 
			QualityType.宙品 => "宙品", 
			QualityType.洪品 => "洪品", 
			QualityType.荒品 => "荒品", 
			_ => "黄品", 
		});
	}

	/// <summary>仙女殿喜好灵植格底（按品质，首次加载后缓存）</summary>
	public static Sprite Get喜好灵植框(QualityType type)
	{
		if (喜好灵植框缓存 == null) 喜好灵植框缓存 = new Dictionary<QualityType, Sprite>();
		Sprite sp;
		if (喜好灵植框缓存.TryGetValue(type, out sp)) return sp;
		sp = Resources.Load<Sprite>("Sprite/仙女殿新/喜好灵植_" + 品质切图名(type) + "_70x70");
		喜好灵植框缓存[type] = sp;
		return sp;
	}

	/// <summary>灵植赠送格底（按品质，首次加载后缓存）</summary>
	public static Sprite Get赠礼灵植框(QualityType type)
	{
		if (赠礼灵植框缓存 == null) 赠礼灵植框缓存 = new Dictionary<QualityType, Sprite>();
		Sprite sp;
		if (赠礼灵植框缓存.TryGetValue(type, out sp)) return sp;
		sp = Resources.Load<Sprite>("Sprite/仙女殿新/赠礼灵植_" + 品质切图名(type) + "_140x160");
		赠礼灵植框缓存[type] = sp;
		return sp;
	}

	/// <summary>按序号取道具图标（0 起，对应 Sprite/DaoJu/道具 切图 道具_0~道具_15），首次调用时加载</summary>
	public static Sprite Get道具Sprite(int 索引)
	{
		if (道具Sprites == null || 道具Sprites.Length == 0)
		{
			道具Sprites = Load阶数Sprites("Sprite/DaoJu/1");
		}
		if (索引 < 0 || 索引 >= 道具Sprites.Length)
		{
			return null;
		}
		return 道具Sprites[索引];
	}

	/// <summary>按序号取道具2图标（0 起，对应 Sprite/DaoJu/道具2 切图 道具2_0~道具2_15），首次调用时加载</summary>
	public static Sprite Get道具2Sprite(int 索引)
	{
		if (道具2Sprites == null || 道具2Sprites.Length == 0)
		{
			道具2Sprites = Load阶数Sprites("Sprite/DaoJu/2");
		}
		if (索引 < 0 || 索引 >= 道具2Sprites.Length)
		{
			return null;
		}
		return 道具2Sprites[索引];
	}

	/// <summary>按序号取属性图标（0 起，对应 Sprite/DaoJu/属性icon 切图 属性icon_0~属性icon_15），首次调用时加载</summary>
	public static Sprite Get属性iconSprite(int 索引)
	{
		if (属性iconSprites == null || 属性iconSprites.Length == 0)
		{
			属性iconSprites = Load阶数Sprites("Sprite/DaoJu/属性icon");
		}
		if (索引 < 0 || 索引 >= 属性iconSprites.Length)
		{
			return null;
		}
		return 属性iconSprites[索引];
	}

	/// <summary>按序号取赌坊道具图标（0 起，对应切图 道具_0~道具_15），首次调用时加载</summary>
	public static Sprite Get赌坊道具Sprite(int 索引)
	{
		if (赌坊道具Sprites == null || 赌坊道具Sprites.Length == 0)
		{
			赌坊道具Sprites = Load阶数Sprites("Sprite/赌坊icon/道具");
		}
		if (索引 < 0 || 索引 >= 赌坊道具Sprites.Length)
		{
			return null;
		}
		return 赌坊道具Sprites[索引];
	}

	/// <summary>按大道Type取大道图标（按枚举顺序排列：icon1覆盖0~15，icon2覆盖16~28），首次调用时加载</summary>
	public static Sprite Get大道Icon(大道Type type)
	{
		if (大道icon1Sprites == null || 大道icon1Sprites.Length == 0)
		{
			大道icon1Sprites = Load阶数Sprites("Sprite/悟道崖/大道icon1");
		}
		if (大道icon2Sprites == null || 大道icon2Sprites.Length == 0)
		{
			大道icon2Sprites = Load阶数Sprites("Sprite/悟道崖/大道icon2");
		}
		int idx = (int)(type-1);
		if (idx >= 0 && idx < 大道icon1Sprites.Length)
		{
			return 大道icon1Sprites[idx];
		}
		int idx2 = idx - 大道icon1Sprites.Length;
		if (idx2 >= 0 && idx2 < 大道icon2Sprites.Length)
		{
			return 大道icon2Sprites[idx2];
		}
		return null;
	}

	/// <summary>按大道Type取果位图标（一张图集按顺序排列），首次调用时加载</summary>
	public static Sprite Get果位Icon(大道Type type)
	{
		if (果位iconSprites == null || 果位iconSprites.Length == 0)
		{
			果位iconSprites = Load阶数Sprites("Sprite/悟道崖/果位icon");
		}
		int idx = (int)type;
		if (idx >= 0 && idx < 果位iconSprites.Length)
		{
			return 果位iconSprites[idx];
		}
		return null;
	}

	public static Sprite Get藏品Sprite(藏品Type Type)
{
    switch (Type)
    {
        // ===== 1×1 =====
        case 藏品Type.青竹短匕:           return 青竹短匕藏品;
        case 藏品Type.凡铁箭簇:           return 凡铁箭簇藏品;
        case 藏品Type.苦竹笛:             return 苦竹笛藏品;
        case 藏品Type.桐木简册:           return 桐木简册藏品;
        case 藏品Type.山涧石钵:           return 山涧石钵藏品;
        case 藏品Type.粗麻灵袋:           return 粗麻灵袋藏品;
        case 藏品Type.老藤酒瓢:           return 老藤酒瓢藏品;
        case 藏品Type.寒溪卵石:           return 寒溪卵石藏品;
        case 藏品Type.土陶丹瓶:           return 土陶丹瓶藏品;
        case 藏品Type.兽皮手札:           return 兽皮手札藏品;
        case 藏品Type.凝露草:             return 凝露草藏品;
        case 藏品Type.青纹石佩:           return 青纹石佩藏品;
        case 藏品Type.松风笛:             return 松风笛藏品;
        case 藏品Type.赤铜灵镜:           return 赤铜灵镜藏品;
        case 藏品Type.云纹木簪:           return 云纹木簪藏品;
        case 藏品Type.灵狐尾羽:           return 灵狐尾羽藏品;
        case 藏品Type.清泉玉珠:           return 清泉玉珠藏品;
        case 藏品Type.月华草根:           return 月华草根藏品;
        case 藏品Type.流霞石灯:           return 流霞石灯藏品;
        case 藏品Type.幽泉玉佩:           return 幽泉玉佩藏品;
        case 藏品Type.灵犀角:             return 灵犀角藏品;
        case 藏品Type.幽溟珠:             return 幽溟珠藏品;
        case 藏品Type.九幽罗幡:           return 九幽罗幡藏品;
        case 藏品Type.定风珠:             return 定风珠藏品;
        case 藏品Type.二十四颗定海神珠:   return 二十四颗定海神珠藏品;
        case 藏品Type.鸿蒙珠:             return 鸿蒙珠藏品;
        case 藏品Type.赤霞珠:             return 赤霞珠藏品;

        // ===== 1×2 =====
        case 藏品Type.灵鹿角屑:           return 灵鹿角屑藏品;
        case 藏品Type.引风幡残片:         return 引风幡残片藏品;
        case 藏品Type.玄铁短戈:           return 玄铁短戈藏品;
        case 藏品Type.聚灵瓦炉:           return 聚灵瓦炉藏品;
        case 藏品Type.沧澜舟桨:           return 沧澜舟桨藏品;
        case 藏品Type.落霞琉璃瓶:         return 落霞琉璃瓶藏品;
        case 藏品Type.玉荷盏:             return 玉荷盏藏品;
        case 藏品Type.裂风枪:             return 裂风枪藏品;
        case 藏品Type.碧游简册:           return 碧游简册藏品;
        case 藏品Type.千丝缚仙索:         return 千丝缚仙索藏品;
        case 藏品Type.镇水神碑:           return 镇水神碑藏品;
        case 藏品Type.幽冥轮回简:         return 幽冥轮回简藏品;
        case 藏品Type.翠玉拂尘:           return 翠玉拂尘藏品;
        case 藏品Type.幽夜灯:             return 幽夜灯藏品;

        // ===== 2×1 =====
        case 藏品Type.玄水玉璧:           return 玄水玉璧藏品;
        case 藏品Type.引星盘残片:         return 引星盘残片藏品;
        case 藏品Type.青岚幡:             return 青岚幡藏品;
        case 藏品Type.吞灵玉蝉:           return 吞灵玉蝉藏品;
        case 藏品Type.玄岳印:             return 玄岳印藏品;
        case 藏品Type.惊雷钺:             return 惊雷钺藏品;
        case 藏品Type.玄黄玉圭:           return 玄黄玉圭藏品;
        case 藏品Type.素色云界旗:         return 素色云界旗藏品;
        case 藏品Type.离地焰光旗:         return 离地焰光旗藏品;
        case 藏品Type.业火红莲:           return 业火红莲藏品;
        case 藏品Type.竹编鱼篓:           return 竹编鱼篓藏品;
        case 藏品Type.灰陶酒坛:           return 灰陶酒坛藏品;
        case 藏品Type.藤编提篮:           return 藤编提篮藏品;

        // ===== 1×3 =====
        case 藏品Type.九叶凝芝:           return 九叶凝芝藏品;
        case 藏品Type.撼山弓:             return 撼山钺藏品;
        case 藏品Type.逐日离弓:           return 逐日离弓藏品;
        case 藏品Type.镇岳神印:           return 镇岳神印藏品;
        case 藏品Type.落宝金钱:           return 落宝金钱藏品;
        case 藏品Type.青莲斧:         return 青莲宝色旗藏品;
        case 藏品Type.河图洛书:           return 河图洛书藏品;
        case 藏品Type.万道之源:           return 万道之源藏品;
        case 藏品Type.镇魔石碑:           return 镇魔石碑藏品;
        case 藏品Type.山海玉简:           return 山海玉简藏品;

        // ===== 3×1 =====
        case 藏品Type.焚天蒲团:           return 焚天蒲团藏品;
        case 藏品Type.伏羲琴:             return 伏羲琴藏品;
        case 藏品Type.灭世黑莲:           return 灭世黑莲藏品;
        case 藏品Type.诸天庆云:           return 诸天庆云藏品;
        case 藏品Type.六道轮回盘:         return 六道轮回盘藏品;
        case 藏品Type.轮回核心:           return 轮回核心藏品;
        case 藏品Type.无始灵枢:           return 无始灵枢藏品;
        case 藏品Type.太虚本源:           return 太虚本源藏品;
        case 藏品Type.白石镇纸:           return 白石镇纸藏品;
        case 藏品Type.青玉卦签:           return 青玉卦签藏品;
        case 藏品Type.碧水砚台:           return 碧水砚台藏品;
        case 藏品Type.紫纹符牌:           return 紫纹符牌藏品;

        // ===== 2×2 =====
        case 藏品Type.碧霞丹炉:           return 碧霞丹炉藏品;
        case 藏品Type.紫纹鼎:             return 紫纹鼎藏品;
        case 藏品Type.聚灵青葫:           return 聚灵青葫藏品;
        case 藏品Type.万载灵根:           return 万载灵根藏品;
        case 藏品Type.云荒罗盘:           return 云荒罗盘藏品;
        case 藏品Type.赤霞鼎:             return 赤霞鼎藏品;
        case 藏品Type.焚天玄鼎:           return 焚天玄鼎藏品;
        case 藏品Type.碧霞仙钟:           return 碧霞仙钟藏品;
        case 藏品Type.混元金斗:           return 混元金斗藏品;
        case 藏品Type.天衍盘:             return 天衍盘藏品;
        case 藏品Type.老布背包:           return 老布背包藏品;
        case 藏品Type.玄龟小盾:           return 玄龟小盾藏品;
        case 藏品Type.霜月寒镜:           return 霜月寒镜藏品;
        case 藏品Type.苍龙鳞甲:           return 苍龙鳞甲藏品;
        case 藏品Type.焚天罗盘:           return 焚天罗盘藏品;
        case 藏品Type.玄冥玉壶:           return 玄冥玉壶藏品;
        case 藏品Type.星陨铁:             return 星陨铁藏品;
        case 藏品Type.紫云蒲扇:           return 紫云蒲扇藏品;

        // ===== 3×3 =====
        case 藏品Type.玄天宝鉴:           return 玄天宝鉴藏品;
        case 藏品Type.太极图:             return 太极图藏品;
        case 藏品Type.混沌钟:             return 混沌钟藏品;
        case 藏品Type.盘古幡:             return 盘古幡藏品;
        case 藏品Type.乾坤鼎:             return 乾坤鼎藏品;
        case 藏品Type.天外混沌鼎:         return 天外混沌鼎藏品;
        case 藏品Type.白玉蒲团:           return 白玉蒲团藏品;
        case 藏品Type.素纱灯罩:           return 素纱灯罩藏品;
        case 藏品Type.青木棋盘:           return 青木棋盘藏品;
        case 藏品Type.碧水瑶琴:           return 碧水瑶琴藏品;
        case 藏品Type.苍澜神鼎:           return 苍澜神鼎藏品;
        case 藏品Type.赤霄玉磬:           return 赤霄玉磬藏品;

        // ===== 2×4 =====
        case 藏品Type.山海图残卷:         return 山海图残卷藏品;
        case 藏品Type.流虹仙槎:           return 流虹仙槎藏品;
        case 藏品Type.苍澜战鼓:           return 苍澜战鼓藏品;
        case 藏品Type.山河社稷图:         return 山河社稷图藏品;
        case 藏品Type.诛仙四剑:           return 诛仙四剑藏品;
        case 藏品Type.七宝琉璃塔:         return 七宝琉璃塔藏品;
        case 藏品Type.麻布长卷:           return 麻布长卷藏品;
        case 藏品Type.竹节令牌:           return 竹节令牌藏品;
        case 藏品Type.青藤长鞭:           return 青藤长鞭藏品;
        case 藏品Type.寒潭玉尺:           return 寒潭玉尺藏品;
        case 藏品Type.玄天战鼓:           return 玄天战鼓藏品;

        // ===== 4×2 =====
        case 藏品Type.落星琉璃盏:         return 落星琉璃盏藏品;
        case 藏品Type.霜河玉璜:           return 霜河玉璜藏品;
        case 藏品Type.金蛟剪:             return 金蛟剪藏品;
        case 藏品Type.混沌青莲:           return 混沌青莲藏品;
        case 藏品Type.开天斧:             return 开天斧藏品;
        case 藏品Type.粗木长案:           return 粗木长案藏品;
        case 藏品Type.石纹屏风:           return 石纹屏风藏品;
        case 藏品Type.素麻挂毯:           return 素麻挂毯藏品;
        case 藏品Type.青竹长箫:           return 青竹长箫藏品;
        case 藏品Type.藤纹盾:             return 藤纹盾藏品;
        case 藏品Type.碧波长绫:           return 碧波长绫藏品;

        // ===== 2×5 =====
        case 藏品Type.墨灵古琴:           return 墨灵古琴藏品;
        case 藏品Type.万灵归墟盏:         return 万灵归墟盏藏品;
        case 藏品Type.崆峒印:             return 崆峒印藏品;
        case 藏品Type.量天尺:             return 量天尺藏品;
        case 藏品Type.白木长匣:           return 白木长匣藏品;
        case 藏品Type.素绢画卷:           return 素绢画卷藏品;
        case 藏品Type.青藤长索:           return 青藤长索藏品;
        case 藏品Type.翠竹令旗:           return 翠竹令旗藏品;
        case 藏品Type.木灵符牌:           return 木灵符牌藏品;
        case 藏品Type.紫檀长匣:           return 紫檀长匣藏品;

        // ===== 5×2 =====
        case 藏品Type.灵龟玄甲:           return 灵龟玄甲藏品;
        case 藏品Type.逐月弓:             return 逐月弓藏品;
        case 藏品Type.灵犀玉:             return 灵犀玉藏品;
        case 藏品Type.造化玉牒:           return 造化玉牒藏品;
        case 藏品Type.白麻长幡:           return 白麻长幡藏品;
        case 藏品Type.青木长戟:           return 青木长戟藏品;
        case 藏品Type.藤甲披风:           return 藤甲披风藏品;
        case 藏品Type.碧海长绸:           return 碧海长绸藏品;
        case 藏品Type.寒玉长笛:           return 寒玉长笛藏品;
        case 藏品Type.青墟灯:             return 青墟灯藏品;
        case 藏品Type.紫电长鞭:           return 紫电长鞭藏品;
        case 藏品Type.霞光长绫:           return 霞光长绫藏品;
        case 藏品Type.旧麻囊:           return 旧麻囊藏品;
        case 藏品Type.粗陶小盏:           return 粗陶小盏藏品;
        case 藏品Type.旧木药臼杵:           return 旧木药臼杵藏品;
        case 藏品Type.石纹牌:           return 石纹牌藏品;
        case 藏品Type.草编蚱笼:           return 草编蚱笼藏品;
        case 藏品Type.素麻拭尘巾:           return 素麻拭尘巾藏品;
        case 藏品Type.苔心石:           return 苔心石藏品;
        case 藏品Type.凝露灵芽:           return 凝露灵芽藏品;
        case 藏品Type.青藤缠脉腕:           return 青藤缠脉腕藏品;
        case 藏品Type.青木种:           return 青木种藏品;
        case 藏品Type.篁风短笛:           return 篁风短笛藏品;
        case 藏品Type.山花酿蜜囊:           return 山花酿蜜囊藏品;
        case 藏品Type.青鳞片:           return 青鳞片藏品;
        case 藏品Type.盘根灵须:           return 盘根灵须藏品;
        case 藏品Type.寒渊听潮螺:           return 寒渊听潮螺藏品;
        case 藏品Type.清溟珠:           return 清溟珠藏品;
        case 藏品Type.漱月寒石:           return 漱月寒石藏品;
        case 藏品Type.玄水引灵印:           return 玄水引灵印藏品;
        case 藏品Type.冰魄粒:           return 冰魄粒藏品;
        case 藏品Type.幽潭青苔:           return 幽潭青苔藏品;
        case 藏品Type.碧落涵波粒:           return 碧落涵波粒藏品;
        case 藏品Type.凝霜珠:           return 凝霜珠藏品;
        case 藏品Type.玉髓碎屑:           return 玉髓碎屑藏品;
        case 藏品Type.冥纹镇魂牌:           return 冥纹镇魂牌藏品;
        case 藏品Type.幽篆囊:           return 幽篆囊藏品;
        case 藏品Type.蚀月萤粉:           return 蚀月萤粉藏品;
        case 藏品Type.雷髓蕴电节:           return 雷髓蕴电节藏品;
        case 藏品Type.紫微芯:           return 紫微芯藏品;
        case 藏品Type.玄昙幽花:           return 玄昙幽花藏品;
        case 藏品Type.劫灰锁魂壶:           return 劫灰锁魂壶藏品;
        case 藏品Type.夜灯芯:           return 夜灯芯藏品;
        case 藏品Type.熔星小铃:           return 熔星小铃藏品;
        case 藏品Type.熔星焚云石:           return 熔星焚云石藏品;
        case 藏品Type.烈阳烬:           return 烈阳烬藏品;
        case 藏品Type.曜金碎屑:           return 曜金碎屑藏品;
        case 藏品Type.金乌焚天羽:           return 金乌焚天羽藏品;
        case 藏品Type.焚霄珠:           return 焚霄珠藏品;
        case 藏品Type.赤霄朱砂:           return 赤霄朱砂藏品;
        case 藏品Type.坠日玄金羽:           return 坠日玄金羽藏品;
        case 藏品Type.霞绮贝:           return 霞绮贝藏品;
        case 藏品Type.幻月流尘:           return 幻月流尘藏品;
        case 藏品Type.烟霞映月贝:           return 烟霞映月贝藏品;
        case 藏品Type.星墟砂:           return 星墟砂藏品;
        case 藏品Type.混沌灵石:           return 混沌灵石藏品;
        case 藏品Type.归墟渡虚尘:           return 归墟渡虚尘藏品;
        case 藏品Type.青竹竿:           return 青竹竿藏品;
        case 藏品Type.木柄药铲:           return 木柄药铲藏品;
        case 藏品Type.粗布束灵带:           return 粗布束灵带藏品;
        case 藏品Type.石纹棍:           return 石纹棍藏品;
        case 藏品Type.麻布短绳:           return 麻布短绳藏品;
        case 藏品Type.木纹量灵尺:           return 木纹量灵尺藏品;
        case 藏品Type.石短砚:           return 石短砚藏品;
        case 藏品Type.陶制小瓶:           return 陶制小瓶藏品;
        case 藏品Type.粗陶纳露盏:           return 粗陶纳露盏藏品;
        case 藏品Type.藤心盾:           return 藤心盾藏品;
        case 藏品Type.青叶短笛:           return 青叶短笛藏品;
        case 藏品Type.灵草安神囊:           return 灵草安神囊藏品;
        case 藏品Type.草云席:           return 草云席藏品;
        case 藏品Type.水纹短匕:           return 水纹短匕藏品;
        case 藏品Type.碧玉锁灵簪:           return 碧玉锁灵簪藏品;
        case 藏品Type.寒铁剑:           return 寒铁剑藏品;
        case 藏品Type.清心碧笛:           return 清心碧笛藏品;
        case 藏品Type.紫藤缚灵鞭:           return 紫藤缚灵鞭藏品;
        case 藏品Type.幽光杖:           return 幽光杖藏品;
        case 藏品Type.藏雷檀匣:           return 藏雷檀匣藏品;
        case 藏品Type.震岳破云锤:           return 震岳破云锤藏品;
        case 藏品Type.流火矛:           return 流火矛藏品;
        case 藏品Type.拂月霞扇:           return 拂月霞扇藏品;
        case 藏品Type.拭心霞光帕:           return 拭心霞光帕藏品;
        case 藏品Type.麻长巾:           return 麻长巾藏品;
        case 藏品Type.木纹短案:           return 木纹短案藏品;
        case 藏品Type.石臼碾药槽:           return 石臼碾药槽藏品;
        case 藏品Type.陶长瓶:           return 陶长瓶藏品;
        case 藏品Type.草云长席:           return 草云长席藏品;
        case 藏品Type.青藤采霞篮:           return 青藤采霞篮藏品;
        case 藏品Type.蕴春匣:           return 蕴春匣藏品;
        case 藏品Type.镇脉灵牌:           return 镇脉灵牌藏品;
        case 藏品Type.青藤负山筐:           return 青藤负山筐藏品;
        case 藏品Type.收露袋:           return 收露袋藏品;
        case 藏品Type.养魂木匣:           return 养魂木匣藏品;
        case 藏品Type.碧水藏潮匣:           return 碧水藏潮匣藏品;
        case 藏品Type.镇心牌:           return 镇心牌藏品;
        case 藏品Type.封雷檀盒:           return 封雷檀盒藏品;
        case 藏品Type.雷纹引劫牌:           return 雷纹引劫牌藏品;
        case 藏品Type.锁幽牌:           return 锁幽牌藏品;
        case 藏品Type.熔阳小匣:           return 熔阳小匣藏品;
        case 藏品Type.召焰焚霄幡:           return 召焰焚霄幡藏品;
        case 藏品Type.织梦帕:           return 织梦帕藏品;
        case 藏品Type.绕月霞带:           return 绕月霞带藏品;
        case 藏品Type.焚天血魂枪:           return 焚天血魂枪藏品;
        case 藏品Type.敕令印:           return 敕令印藏品;
        case 藏品Type.镇魄血牌:           return 镇魄血牌藏品;
        case 藏品Type.白木牌:           return 白木牌藏品;
        case 藏品Type.麻布小幡_1x3:           return 麻布小幡_1x3藏品;
        case 藏品Type.粗麻遮天幡:           return 粗麻遮天幡藏品;
        case 藏品Type.白石牌:           return 白石牌藏品;
        case 藏品Type.素麻小卷_1x3:           return 素麻小卷_1x3藏品;
        case 藏品Type.唤鹤青竹笛:           return 唤鹤青竹笛藏品;
        case 藏品Type.缚妖鞭:           return 缚妖鞭藏品;
        case 藏品Type.绕月青笛:           return 绕月青笛藏品;
        case 藏品Type.裂云翠竹笛:           return 裂云翠竹笛藏品;
        case 藏品Type.引潮箫:           return 引潮箫藏品;
        case 藏品Type.量渊寒尺:           return 量渊寒尺藏品;
        case 藏品Type.断流碧水尺:           return 断流碧水尺藏品;
        case 藏品Type.藏海卷:           return 藏海卷藏品;
        case 藏品Type.破罡紫戟:           return 破罡紫戟藏品;
        case 藏品Type.镇岳紫雷戟:           return 镇岳紫雷戟藏品;
        case 藏品Type.斩日戈:           return 斩日戈藏品;
        case 藏品Type.裂空金戈:           return 裂空金戈藏品;
        case 藏品Type.缚仙霞光绫:           return 缚仙霞光绫藏品;
        case 藏品Type.掩月帕:           return 掩月帕藏品;
        case 藏品Type.渡虚混沌梭:           return 渡虚混沌梭藏品;
        case 藏品Type.粗木案:           return 粗木案藏品;
        case 藏品Type.素麻小巾:           return 素麻小巾藏品;
        case 藏品Type.白石映心屏:           return 白石映心屏藏品;
        case 藏品Type.麻布案:           return 麻布案藏品;
        case 藏品Type.青竹云席:           return 青竹云席藏品;
        case 藏品Type.青玉养灵案:           return 青玉养灵案藏品;
        case 藏品Type.青藤席:           return 青藤席藏品;
        case 藏品Type.碧波小卷:           return 碧波小卷藏品;
        case 藏品Type.碧水凝寒席:           return 碧水凝寒席藏品;
        case 藏品Type.听潮案:           return 听潮案藏品;
        case 藏品Type.锁雷紫屏:           return 锁雷紫屏藏品;
        case 藏品Type.遮月紫云帕:           return 遮月紫云帕藏品;
        case 藏品Type.裂空屏:           return 裂空屏藏品;
        case 藏品Type.紫霄弓:           return 藏火小匣藏品;
        case 藏品Type.穿云火金枪:           return 穿云火金梭藏品;
        case 藏品Type.烈焰弓:           return 渡焰梭藏品;
        case 藏品Type.破灭枪:           return 笼月霞帕藏品;
        case 藏品Type.招鹤霞光弓:           return 招鹤霞光旗藏品;
        case 藏品Type.粗布巾:           return 粗布巾藏品;
        case 藏品Type.木纹方匣:           return 木纹方匣藏品;
        case 藏品Type.石纹镇基砖:           return 石纹镇基砖藏品;
        case 藏品Type.陶方瓶:           return 陶方瓶藏品;
        case 藏品Type.青石小砚:           return 青石小砚藏品;
        case 藏品Type.麻布收灵袋:           return 麻布收灵袋藏品;
        case 藏品Type.木方盘:           return 木方盘藏品;
        case 藏品Type.粗陶小罐:           return 粗陶小罐藏品;
        case 藏品Type.素麻眠云垫:           return 素麻眠云垫藏品;
        case 藏品Type.采月篮:           return 采月篮藏品;
        case 藏品Type.养元草囊:           return 养元草囊藏品;
        case 藏品Type.木灵护道牌:           return 木灵护道牌藏品;
        case 藏品Type.藤编席:           return 藤编席藏品;
        case 藏品Type.听风青席:           return 听风青席藏品;
        case 藏品Type.蕴春灵木匣:           return 蕴春灵木匣藏品;
        case 藏品Type.凝露盒:           return 凝露盒藏品;
        case 藏品Type.锁灵青匣:           return 锁灵青匣藏品;
        case 藏品Type.研灵碧水砚:           return 研灵碧水砚藏品;
        case 藏品Type.镇海印:           return 镇海印藏品;
        case 藏品Type.照魂水镜:           return 照魂水镜藏品;
        case 藏品Type.映月碧波镜:           return 映月碧波镜藏品;
        case 藏品Type.纳潮壶:           return 纳潮壶藏品;
        case 藏品Type.封幽檀盒:           return 封幽檀盒藏品;
        case 藏品Type.敕令雷纹牌:           return 敕令雷纹牌藏品;
        case 藏品Type.炼阳鼎:           return 炼阳鼎藏品;
        case 藏品Type.焚虚火炉:           return 焚虚火炉藏品;
        case 藏品Type.麻布帐:           return 麻布帐藏品;
        case 藏品Type.白石小屏:           return 白石小屏藏品;
        case 藏品Type.素麻隐月帐:           return 素麻隐月帐藏品;
        case 藏品Type.白玉案:           return 白玉案藏品;
        case 藏品Type.素纱小帐:           return 素纱小帐藏品;
        case 藏品Type.白木听风屏:           return 白木听风屏藏品;
        case 藏品Type.铺云席:           return 铺云席藏品;
        case 藏品Type.聚灵青案:           return 聚灵青案藏品;
        case 藏品Type.养神翠竹案:           return 养神翠竹案藏品;
        case 藏品Type.听泉席:           return 听泉席藏品;
        case 藏品Type.藏月藤帐:           return 藏月藤帐藏品;
        case 藏品Type.潮生碧海屏:           return 潮生碧海屏藏品;
        case 藏品Type.镇渊鼎:           return 镇渊鼎藏品;
        case 藏品Type.映天碧屏:           return 映天碧屏藏品;
        case 藏品Type.纳灵寒水案:           return 纳灵寒水案藏品;
        case 藏品Type.熔霞鼎:           return 熔霞鼎藏品;
        case 藏品Type.烬空火炉:           return 烬空火炉藏品;
        case 藏品Type.照界焚天镜:           return 照界焚天镜藏品;
        case 藏品Type.粗木匣:           return 粗木匣藏品;
        case 藏品Type.素绢小卷:           return 素绢小卷藏品;
        case 藏品Type.白石听泉案:           return 白石听泉案藏品;
        case 藏品Type.麻布匣:           return 麻布匣藏品;
        case 藏品Type.白木小卷:           return 白木小卷藏品;
        case 藏品Type.素麻静心案:           return 素麻静心案藏品;
        case 藏品Type.引凤箫:           return 引凤箫藏品;
        case 藏品Type.缠春藤卷:           return 缠春藤卷藏品;
        case 藏品Type.写云翠竹卷:           return 写云翠竹卷藏品;
        case 藏品Type.承露案:           return 承露案藏品;
        case 藏品Type.刻月竹卷:           return 刻月竹卷藏品;
        case 藏品Type.织雨碧波绫:           return 织雨碧波绫藏品;
        case 藏品Type.漱玉琴:           return 漱玉琴藏品;
        case 藏品Type.鸣潮碧琴:           return 鸣潮碧琴藏品;
        case 藏品Type.照心寒潭琴:           return 照心寒潭琴藏品;
        case 藏品Type.镇雷琴:           return 镇雷琴藏品;
        case 藏品Type.召魂紫旗:           return 召魂紫旗藏品;
        case 藏品Type.裂云焚空号:           return 裂云焚空号藏品;
        case 藏品Type.坠星烬天旗:           return 坠星烬天旗藏品;
        case 藏品Type.白木匣:           return 白木匣藏品;
        case 藏品Type.麻布小幡_4x2:           return 麻布小幡_4x2藏品;
        case 藏品Type.白石镇海屏:           return 白石镇海屏藏品;
        case 藏品Type.素麻屏:           return 素麻屏藏品;
        case 藏品Type.粗木小屏:           return 粗木小屏藏品;
        case 藏品Type.白麻养灵案:           return 白麻养灵案藏品;
        case 藏品Type.缚仙索:           return 缚仙索藏品;
        case 藏品Type.聚霞青案:           return 聚霞青案藏品;
        case 藏品Type.缠云翠竹案:           return 缠云翠竹案藏品;
        case 藏品Type.听月案:           return 听月案藏品;
        case 藏品Type.渡厄青索:           return 渡厄青索藏品;
        case 藏品Type.织潮碧海绸:           return 织潮碧海绸藏品;
        case 藏品Type.凝月绸:           return 凝月绸藏品;
        case 藏品Type.流云碧绸:           return 流云碧绸藏品;
        case 藏品Type.锁魂寒玉绸:           return 锁魂寒玉绸藏品;
        case 藏品Type.封雷屏:           return 封雷屏藏品;
        case 藏品Type.射月紫弓:           return 射月紫弓藏品;
        case 藏品Type.破阵焚金弓:           return 破阵焚金戟藏品;
        case 藏品Type.坠星焚天枪:           return 坠星焚天弓藏品;
        case 藏品Type.白石案:           return 白石案藏品;
        case 藏品Type.麻布小卷:           return 麻布小卷藏品;
        case 藏品Type.素绢记尘卷:           return 素绢记尘卷藏品;
        case 藏品Type.白木卷:           return 白木卷藏品;
        case 藏品Type.素麻小卷_2x5:           return 素麻小卷_2x5藏品;
        case 藏品Type.白麻含露案:           return 白麻含露案藏品;
        case 藏品Type.写风卷:           return 写风卷藏品;
        case 藏品Type.引鹤青琴:           return 引鹤青琴藏品;
        case 藏品Type.招云翠竹旗:           return 招云翠竹旗藏品;
        case 藏品Type.缠月卷:           return 缠月卷藏品;
        case 藏品Type.养心青琴:           return 养心青琴藏品;
        case 藏品Type.清心碧水琴:           return 清心碧水琴藏品;
        case 藏品Type.潮生琴:           return 潮生琴藏品;
        case 藏品Type.藏月碧卷:           return 藏月碧卷藏品;
        case 藏品Type.锁魂寒玉琴:           return 锁魂寒玉琴藏品;
        case 藏品Type.录劫卷:           return 录劫卷藏品;
        case 藏品Type.镇幽紫印:           return 镇幽紫印藏品;
        case 藏品Type.敕雷紫云印:           return 敕雷紫云印藏品;
        case 藏品Type.烬天印:           return 烬天印藏品;
        case 藏品Type.耀日火旗:           return 耀日火旗藏品;
        case 藏品Type.白石碑:           return 白石碑藏品;
        case 藏品Type.素麻小幡:           return 素麻小幡藏品;
        case 藏品Type.聚魂白石幡:           return 聚魂白石幡藏品;
        case 藏品Type.白麻碑:           return 白麻碑藏品;
        case 藏品Type.养灵青碑:           return 养灵青碑藏品;
        case 藏品Type.缚龙青藤戟:           return 缚龙青藤戟藏品;
        case 藏品Type.打神鞭:           return 打神鞭藏品;
        case 藏品Type.破云竹戟:           return 破云竹戟藏品;
        case 藏品Type.断流碧水戟:           return 断流碧水戟藏品;
        case 藏品Type.镇海戟:           return 镇海戟藏品;
        case 藏品Type.缚潮寒鞭:           return 缚潮寒鞭藏品;
        case 藏品Type.驭雷紫云鞭:           return 驭雷紫云鞭藏品;
        case 藏品Type.镇幽幡:           return 镇幽幡藏品;
        case 藏品Type.裂日金戟:           return 裂日金戟藏品;
        case 藏品Type.烬空焚天幡:           return 烬空焚天幡藏品;
        case 藏品Type.弑神枪:           return 破军戟藏品;
        case 藏品Type.震岳火鞭:           return 震岳火鞭藏品;
        case 藏品Type.缚霞流光绫:           return 缚霞流光绫藏品;
        // ===== 粉11 =====
        case 藏品Type.南离火枣:           return 南离火枣藏品;
        case 藏品Type.戊土玄精:           return 戊土玄精藏品;
        case 藏品Type.太阳金翎:           return 太阳金翎藏品;
        case 藏品Type.共工玄珠:           return 共工玄珠藏品;
        case 藏品Type.厚坤晶:           return 厚坤晶藏品;
        case 藏品Type.玄冥晶:           return 玄冥晶藏品;
        case 藏品Type.共工珀:           return 共工珀藏品;
        case 藏品Type.九凤衔珠簪:           return 九凤衔珠簪藏品;
        case 藏品Type.雷祖震岳令:           return 雷祖震岳令藏品;
        // ===== 粉12 =====
        case 藏品Type.玄穹星晷:           return 玄穹星晷藏品;
        case 藏品Type.金阙云箓:           return 金阙云箓藏品;
        case 藏品Type.青华月佩:           return 青华月佩藏品;
        case 藏品Type.杳冥晷:           return 杳冥晷藏品;
        case 藏品Type.青琳佩:           return 青琳佩藏品;
        case 藏品Type.璇玑霞帔:           return 璇玑霞帔藏品;
        case 藏品Type.天孙云锦:           return 天孙云锦藏品;
        case 藏品Type.东华紫敕:           return 东华紫敕藏品;
        // ===== 粉21 =====
        case 藏品Type.紫霄雷泽印:           return 紫霄雷泽印藏品;
        case 藏品Type.玉清紫霞灯:           return 玉清紫霞灯藏品;
        case 藏品Type.斗枢盏:           return 斗枢盏藏品;
        case 藏品Type.青华月露瓶:           return 青华月露瓶藏品;
        case 藏品Type.西昆玉髓:           return 西昆玉髓藏品;
        case 藏品Type.北冥玄鳍:           return 北冥玄鳍藏品;
        case 藏品Type.东华紫府符:           return 东华紫府符藏品;
        case 藏品Type.西昆玄玉壶:           return 西昆玄玉壶藏品;
        // ===== 粉13 =====
        case 藏品Type.北冥鲲鳍甲:           return 北冥鲲鳍甲藏品;
        case 藏品Type.雷祖金锤:           return 雷祖金锤藏品;
        case 藏品Type.斗母星灯:           return 斗母星灯藏品;
        case 藏品Type.太阴霜绡:           return 太阴霜绡藏品;
        case 藏品Type.紫虚牒:           return 紫虚牒藏品;
        case 藏品Type.玉晨诰:           return 玉晨诰藏品;
        case 藏品Type.戊土厚德塔:           return 戊土厚德塔藏品;
        case 藏品Type.螭吻砚:           return 螭吻砚藏品;
        case 藏品Type.斗母璇光盏:           return 斗母璇光盏藏品;
        case 藏品Type.太阴广寒帕:           return 太阴广寒帕藏品;
        case 藏品Type.太阳扶桑扇:           return 太阳扶桑扇藏品;
        case 藏品Type.勾陈玄甲胄:           return 勾陈玄甲胄藏品;
        // ===== 粉31 =====
        case 藏品Type.囚牛瑟:           return 囚牛瑟藏品;
        case 藏品Type.睚眦锋:           return 睚眦锋藏品;
        case 藏品Type.白泽册:           return 白泽册藏品;
        case 藏品Type.重明鉴:           return 重明鉴藏品;
        case 藏品Type.毕方翮:           return 毕方翮藏品;
        case 藏品Type.九凤簪:           return 九凤簪藏品;
        case 藏品Type.囚牛听琴:           return 囚牛听琴藏品;
        case 藏品Type.重明照镜:           return 重明照镜藏品;
        case 藏品Type.狻猊烟炉:           return 狻猊烟炉藏品;
        case 藏品Type.椒图衔环:           return 椒图衔环藏品;
        case 藏品Type.勾陈镇甲:           return 勾陈镇甲藏品;
        case 藏品Type.毕方焚羽:           return 毕方焚羽藏品;
        // ===== 粉22 =====
        case 藏品Type.太乙璋:           return 太乙璋藏品;
        case 藏品Type.九凤鸣钗:           return 九凤鸣钗藏品;
        case 藏品Type.陆吾守印:           return 陆吾守印藏品;
        case 藏品Type.英招巡符:           return 英招巡符藏品;
        case 藏品Type.帝江空鼓:           return 帝江空鼓藏品;
        case 藏品Type.烛龙衔烛:           return 烛龙衔烛藏品;
        case 藏品Type.蓐收金戈:           return 蓐收金戈藏品;
        case 藏品Type.句芒青令:           return 句芒青令藏品;
        case 藏品Type.玄冥寒髓:           return 玄冥寒髓藏品;
        // ===== 粉33 =====
        case 藏品Type.后土息盏:           return 后土息盏藏品;
        case 藏品Type.天吴水纹袍:           return 天吴水纹袍藏品;
        case 藏品Type.九婴焚天瓶:           return 九婴焚天瓶藏品;
        case 藏品Type.帝江囊:           return 帝江囊藏品;
        case 藏品Type.陆吾镇山玺:           return 陆吾镇山玺藏品;
        case 藏品Type.英招巡天节:           return 英招巡天节藏品;
        case 藏品Type.帝江混元鼓:           return 帝江混元鼓藏品;
        case 藏品Type.祝融火旗:           return 祝融火旗藏品;
        case 藏品Type.璇光帔:           return 璇光帔藏品;
        // ===== 粉24 =====
        case 藏品Type.紫垣星珪:           return 紫垣星珪藏品;
        case 藏品Type.玉衡月璜:           return 玉衡月璜藏品;
        case 藏品Type.丹枢霞璧:           return 丹枢霞璧藏品;
        case 藏品Type.碧落云玦:           return 碧落云玦藏品;
        case 藏品Type.角木剑:           return 角木剑藏品;
        case 藏品Type.亢金塔:           return 亢金塔藏品;
        case 藏品Type.氐土印:           return 氐土印藏品;
        case 藏品Type.房日镜:           return 房日镜藏品;
        // ===== 粉42 =====
        case 藏品Type.昆仑玉虚钟:           return 昆仑玉虚钟藏品;
        case 藏品Type.蓬莱碧游鼎:           return 蓬莱碧游鼎藏品;
        case 藏品Type.方丈瀛洲印:           return 方丈瀛洲印藏品;
        case 藏品Type.心月琴:           return 心月琴藏品;
        case 藏品Type.尾火旗:           return 尾火旗藏品;
        case 藏品Type.七杀金戈:           return 七杀金戈藏品;
        case 藏品Type.紫微天钟:           return 紫微天钟藏品;
        case 藏品Type.天梁玉鼎:           return 天梁玉鼎藏品;
        // ===== 粉25 =====
        case 藏品Type.破军雷鼓:           return 破军雷鼓藏品;
        case 藏品Type.贪狼火铃:           return 贪狼火铃藏品;
        case 藏品Type.文昌玉简:           return 文昌玉简藏品;
        case 藏品Type.武曲金印:           return 武曲金印藏品;
        case 藏品Type.巨门玄镜:           return 巨门玄镜藏品;
        case 藏品Type.虚日珠:           return 虚日珠藏品;
        case 藏品Type.危月佩:           return 危月佩藏品;
        case 藏品Type.牛金锁:           return 牛金锁藏品;
        case 藏品Type.十洲三岛图:           return 十洲三岛图藏品;
        case 藏品Type.弱水三千舟:           return 弱水三千舟藏品;
        // ===== 粉52 =====
        case 藏品Type.若木扶桑灯:           return 若木扶桑灯藏品;
        case 藏品Type.蟠桃瑶池盏:           return 蟠桃瑶池盏藏品;
        case 藏品Type.广寒桂魄琴:           return 广寒桂魄琴藏品;
        case 藏品Type.扶桑金乌杖:           return 扶桑金乌杖藏品;
        case 藏品Type.太阴玄兔杵:           return 太阴玄兔杵藏品;
        case 藏品Type.星河鹊桥绫:           return 星河鹊桥绫藏品;
        case 藏品Type.雷泽华胥鼓:           return 雷泽华胥鼓藏品;
        case 藏品Type.解神玉钥:           return 解神玉钥藏品;
        case 藏品Type.天马星鞍:           return 天马星鞍藏品;
        case 藏品Type.天寿玄杖:           return 天寿玄杖藏品;
        // ===== 洪11 =====
        case 藏品Type.血煞魂珠:           return 血煞魂珠藏品;
        case 藏品Type.蚀运魔晶:           return 蚀运魔晶藏品;
        case 藏品Type.劫灰灵珠:           return 劫灰灵珠藏品;
        case 藏品Type.煞魂血晶:           return 煞魂血晶藏品;
        case 藏品Type.冥血魂珠:           return 冥血魂珠藏品;
        case 藏品Type.戮魂煞晶:           return 戮魂煞晶藏品;
        case 藏品Type.孽煞劫珠:           return 孽煞劫珠藏品;
        case 藏品Type.葬魂冥晶:           return 葬魂冥晶藏品;
        case 藏品Type.焚劫血晶:           return 焚劫血晶藏品;
        // ===== 洪12 =====
        case 藏品Type.血魂骨幡:           return 血魂骨幡藏品;
        case 藏品Type.煞骨阴旗:           return 煞骨阴旗藏品;
        case 藏品Type.劫运血锁:           return 劫运血锁藏品;
        case 藏品Type.镇魂鬼铃:           return 镇魂鬼铃藏品;
        case 藏品Type.裂命血钉:           return 裂命血钉藏品;
        case 藏品Type.吞灵袋:           return 吞灵袋藏品;
        case 藏品Type.断运刀:           return 断运刀藏品;
        case 藏品Type.蚀魂照骨镜:           return 蚀魂照骨镜藏品;
        // ===== 洪21 =====
        case 藏品Type.焚城火罐:           return 焚城火罐藏品;
        case 藏品Type.裂海骨叉:           return 裂海骨叉藏品;
        case 藏品Type.镇魂血印:           return 镇魂血印藏品;
        case 藏品Type.削运金刀:           return 削运金刀藏品;
        case 藏品Type.斩劫魔剑:           return 斩劫魔剑藏品;
        case 藏品Type.殛劫锤:           return 殛劫锤藏品;
        case 藏品Type.囚道锁:           return 囚道锁藏品;
        case 藏品Type.吞灵血纹袋:           return 吞灵血纹袋藏品;
        // ===== 洪13 =====
        case 藏品Type.尸山骨塔:           return 尸山骨塔藏品;
        case 藏品Type.照魂血镜:           return 照魂血镜藏品;
        case 藏品Type.血莲宝座:           return 血莲宝座藏品;
        case 藏品Type.枯骨阴幡:           return 枯骨阴幡藏品;
        case 藏品Type.噬魂血瓮:           return 噬魂血瓮藏品;
        case 藏品Type.镇魄阴玺:           return 镇魄阴玺藏品;
        case 藏品Type.断头血斧:           return 断头血斧藏品;
        case 藏品Type.裂魂钩:           return 裂魂钩藏品;
        case 藏品Type.饮血钵:           return 饮血钵藏品;
        case 藏品Type.焚尸鉴:           return 焚尸鉴藏品;
        case 藏品Type.锁魂寒铁匣:           return 锁魂寒铁匣藏品;
        case 藏品Type.葬骨灰纹坛:           return 葬骨灰纹坛藏品;
        // ===== 洪31 =====
        case 藏品Type.灭运血尺:           return 灭运血尺藏品;
        case 藏品Type.吞劫雷囊:           return 吞劫雷囊藏品;
        case 藏品Type.斩运骨刀:           return 斩运骨刀藏品;
        case 藏品Type.蚀魂黑镜:           return 蚀魂黑镜藏品;
        case 藏品Type.镇煞血碑:           return 镇煞血碑藏品;
        case 藏品Type.囚魂铁笼:           return 囚魂铁笼藏品;
        case 藏品Type.屠仙骨戟:           return 屠仙骨戟藏品;
        case 藏品Type.戮神枪:           return 戮神枪藏品;
        case 藏品Type.焚道炉:           return 焚道炉藏品;
        case 藏品Type.裂天锥:           return 裂天锥藏品;
        case 藏品Type.吞月魔纹壶:           return 吞月魔纹壶藏品;
        case 藏品Type.镇劫血纹鼎:           return 镇劫血纹鼎藏品;
        // ===== 洪22 =====
        case 藏品Type.血煞魂棺:           return 血煞魂棺藏品;
        case 藏品Type.蚀运魔冕:           return 蚀运魔冕藏品;
        case 藏品Type.雷罚血台:           return 雷罚血台藏品;
        case 藏品Type.吞星血瓮:           return 吞星血瓮藏品;
        case 藏品Type.镇狱血令:           return 镇狱血令藏品;
        case 藏品Type.裂命匣:           return 裂命匣藏品;
        case 藏品Type.焚魂杯:           return 焚魂杯藏品;
        case 藏品Type.锁星玄铁匣:           return 锁星玄铁匣藏品;
        case 藏品Type.血煞镇魂棺:           return 血煞镇魂棺藏品;
        // ===== 洪33 =====
        case 藏品Type.饮血魔镰:           return 饮血魔镰藏品;
        case 藏品Type.破煞黑伞:           return 破煞黑伞藏品;
        case 藏品Type.断运血幡:           return 断运血幡藏品;
        case 藏品Type.囚天铁笼:           return 囚天铁笼藏品;
        case 藏品Type.葬星塔:           return 葬星塔藏品;
        case 藏品Type.摄魄笛:           return 摄魄笛藏品;
        case 藏品Type.断岳魔纹戟:           return 断岳魔纹戟藏品;
        case 藏品Type.焚城赤火罐:           return 焚城赤火罐藏品;
        case 藏品Type.裂海白骨叉:           return 裂海白骨叉藏品;
        // ===== 洪24 =====
        case 藏品Type.镇魄幽印:           return 镇魄幽印藏品;
        case 藏品Type.吞灵血瓶:           return 吞灵血瓶藏品;
        case 藏品Type.斩劫雷刃:           return 斩劫雷刃藏品;
        case 藏品Type.殛劫裂锥:           return 殛劫裂锥藏品;
        case 藏品Type.囚道天枷:           return 囚道天枷藏品;
        case 藏品Type.血魂舟:           return 血魂舟藏品;
        case 藏品Type.照心鉴:           return 照心鉴藏品;
        case 藏品Type.血河噬魂舟:           return 血河噬魂舟藏品;
        // ===== 洪42 =====
        case 藏品Type.孽镜照魂:           return 孽镜照魂藏品;
        case 藏品Type.血莲法台:           return 血莲法台藏品;
        case 藏品Type.万骨枯幡:           return 万骨枯幡藏品;
        case 藏品Type.噬魂血罐:           return 噬魂血罐藏品;
        case 藏品Type.镇魄冥玺:           return 镇魄冥玺藏品;
        case 藏品Type.断头斧:           return 断头斧藏品;
        case 藏品Type.裂魂钉:           return 裂魂钉藏品;
        case 藏品Type.饮血魔纹盏:           return 饮血魔纹盏藏品;
        // ===== 洪25 =====
        case 藏品Type.饮煞血镰:           return 饮煞血镰藏品;
        case 藏品Type.破煞黑盖:           return 破煞黑盖藏品;
        case 藏品Type.囚天血笼:           return 囚天血笼藏品;
        case 藏品Type.葬星骨塔:           return 葬星骨塔藏品;
        case 藏品Type.断岳魔戟:           return 断岳魔戟藏品;
        case 藏品Type.蚀魂铃:           return 蚀魂铃藏品;
        case 藏品Type.镇魄幽河印:           return 镇魄幽河印藏品;
        case 藏品Type.削运金纹刀:           return 削运金纹刀藏品;
        case 藏品Type.斩劫雷文剑:           return 斩劫雷文剑藏品;
        case 藏品Type.殛劫裂岳锤:           return 殛劫裂岳锤藏品;
        // ===== 洪52 =====
        case 藏品Type.吞星骨瓮:           return 吞星骨瓮藏品;
        case 藏品Type.镇狱血牌:           return 镇狱血牌藏品;
        case 藏品Type.裂命血匣:           return 裂命血匣藏品;
        case 藏品Type.焚魂血杯:           return 焚魂血杯藏品;
        case 藏品Type.锁星寒匣:           return 锁星寒匣藏品;
        case 藏品Type.屠厄旗:           return 屠厄旗藏品;
        case 藏品Type.血煞葬魂棺:           return 血煞葬魂棺藏品;
        case 藏品Type.蚀运夺星冕:           return 蚀运夺星冕藏品;
        case 藏品Type.斩劫焚天台:           return 斩劫焚天台藏品;
        case 藏品Type.吞星蚀月瓮:           return 吞星蚀月瓮藏品;
        // ===== 荒11 =====
        case 藏品Type.鸿蒙晶:           return 鸿蒙晶藏品;
        case 藏品Type.混沌珠:           return 混沌珠藏品;
        case 藏品Type.开天髓:           return 开天髓藏品;
        case 藏品Type.造化玉核:           return 造化玉核藏品;
        case 藏品Type.轮回命晶:           return 轮回命晶藏品;
        case 藏品Type.因果线珠:           return 因果线珠藏品;
        case 藏品Type.鸿蒙未判珠:           return 鸿蒙未判珠藏品;
        case 藏品Type.混沌未开匣:           return 混沌未开匣藏品;
        case 藏品Type.万界源核晶:           return 万界源核晶藏品;
        // ===== 荒12 =====
        case 藏品Type.终焉锁:           return 终焉锁藏品;
        case 藏品Type.起源钥:           return 起源钥藏品;
        case 藏品Type.虚空之眼:           return 虚空之眼藏品;
        case 藏品Type.寂灭之瞳:           return 寂灭之瞳藏品;
        case 藏品Type.永恒之灯:           return 永恒之灯藏品;
        case 藏品Type.万道归源盘:           return 万道归源盘藏品;
        case 藏品Type.诸天寂灭轮:           return 诸天寂灭轮藏品;
        case 藏品Type.纪元葬地碑:           return 纪元葬地碑藏品;
        // ===== 荒21 =====
        case 藏品Type.大道眼:           return 大道眼藏品;
        case 藏品Type.虚无门:           return 虚无门藏品;
        case 藏品Type.不朽座:           return 不朽座藏品;
        case 藏品Type.时空尽头:           return 时空尽头藏品;
        case 藏品Type.因果裂痕:           return 因果裂痕藏品;
        case 藏品Type.命运星轨:           return 命运星轨藏品;
        case 藏品Type.永寂沉眠棺:           return 永寂沉眠棺藏品;
        case 藏品Type.万劫不复塔:           return 万劫不复塔藏品;
        // ===== 荒13 =====
        case 藏品Type.魔祖心:           return 魔祖心藏品;
        case 藏品Type.神皇血:           return 神皇血藏品;
        case 藏品Type.仙帝骨:           return 仙帝骨藏品;
        case 藏品Type.圣人泪:           return 圣人泪藏品;
        case 藏品Type.天道之轮:           return 天道之轮藏品;
        case 藏品Type.大道之碑:           return 大道之碑藏品;
        case 藏品Type.鸿蒙之树:           return 鸿蒙之树藏品;
        case 藏品Type.混沌之卵:           return 混沌之卵藏品;
        case 藏品Type.开天第一痕:           return 开天第一痕藏品;
        case 藏品Type.辟地第一痕:           return 辟地第一痕藏品;
        case 藏品Type.补天五彩石:           return 补天五彩石藏品;
        case 藏品Type.镇天不朽柱:           return 镇天不朽柱藏品;
        // ===== 荒31 =====
        case 藏品Type.道祖影:           return 道祖影藏品;
        case 藏品Type.圣人心:           return 圣人心藏品;
        case 藏品Type.天道锁:           return 天道锁藏品;
        case 藏品Type.寂灭海:           return 寂灭海藏品;
        case 藏品Type.诸天葬歌:           return 诸天葬歌藏品;
        case 藏品Type.万界坟场:           return 万界坟场藏品;
        case 藏品Type.永恒神座:           return 永恒神座藏品;
        case 藏品Type.不朽王座:           return 不朽王座藏品;
        case 藏品Type.万界起源井:           return 万界起源井藏品;
        case 藏品Type.诸天终焉渊:           return 诸天终焉渊藏品;
        case 藏品Type.因果轮回剪:           return 因果轮回剪藏品;
        case 藏品Type.命运葬星笔:           return 命运葬星笔藏品;
        // ===== 荒22 =====
        case 藏品Type.九幽心:           return 九幽心藏品;
        case 藏品Type.黄泉眼:           return 黄泉眼藏品;
        case 藏品Type.忘川源:           return 忘川源藏品;
        case 藏品Type.彼岸之舟:           return 彼岸之舟藏品;
        case 藏品Type.尸山骨王:           return 尸山骨王藏品;
        case 藏品Type.魔渊之主:           return 魔渊之主藏品;
        case 藏品Type.血海噬魂源:           return 血海噬魂源藏品;
        case 藏品Type.幽冥不闭门:           return 幽冥不闭门藏品;
        case 藏品Type.万劫不朽母:           return 万劫不朽母藏品;
        // ===== 荒33 =====
        case 藏品Type.葬星井:           return 葬星井藏品;
        case 藏品Type.渡厄舟:           return 渡厄舟藏品;
        case 藏品Type.噬道剑:           return 噬道剑藏品;
        case 藏品Type.万灵归墟:           return 万灵归墟藏品;
        case 藏品Type.星墟葬道:           return 星墟葬道藏品;
        case 藏品Type.混沌魔莲:           return 混沌魔莲藏品;
        case 藏品Type.诸天葬星塔:           return 诸天葬星塔藏品;
        case 藏品Type.万界归墟图:           return 万界归墟图藏品;
        case 藏品Type.永恒寂灭灯:           return 永恒寂灭灯藏品;
        // ===== 荒24 =====
        case 藏品Type.时之沙:           return 时之沙藏品;
        case 藏品Type.空之尺:           return 空之尺藏品;
        case 藏品Type.星穹罗盘:           return 星穹罗盘藏品;
        case 藏品Type.月魄银镜:           return 月魄银镜藏品;
        case 藏品Type.日精金轮:           return 日精金轮藏品;
        case 藏品Type.雷池灭世壶:           return 雷池灭世壶藏品;
        case 藏品Type.风眼吞天囊:           return 风眼吞天囊藏品;
        case 藏品Type.雨师泣血瓶:           return 雨师泣血瓶藏品;
        // ===== 荒42 =====
        case 藏品Type.三生石:           return 三生石藏品;
        case 藏品Type.彼岸花:           return 彼岸花藏品;
        case 藏品Type.孟婆汤:           return 孟婆汤藏品;
        case 藏品Type.忘川水盂:           return 忘川水盂藏品;
        case 藏品Type.黄泉引灯:           return 黄泉引灯藏品;
        case 藏品Type.奈何桥石:           return 奈何桥石藏品;
        case 藏品Type.轮回生死簿:           return 轮回生死簿藏品;
        case 藏品Type.因果命运线:           return 因果命运线藏品;
        // ===== 荒25 =====
        case 藏品Type.阴阳轮:           return 阴阳轮藏品;
        case 藏品Type.五行轮:           return 五行轮藏品;
        case 藏品Type.六道盘:           return 六道盘藏品;
        case 藏品Type.八卦玄图:           return 八卦玄图藏品;
        case 藏品Type.九宫星盘:           return 九宫星盘藏品;
        case 藏品Type.周天星盘:           return 周天星盘藏品;
        case 藏品Type.河洛玉书:           return 河洛玉书藏品;
        case 藏品Type.七星命灯盏:           return 七星命灯盏藏品;
        case 藏品Type.混元一气珠:           return 混元一气珠藏品;
        case 藏品Type.鸿蒙紫气瓶:           return 鸿蒙紫气瓶藏品;
        // ===== 荒52 =====
        case 藏品Type.望乡台:           return 望乡台藏品;
        case 藏品Type.黄泉路:           return 黄泉路藏品;
        case 藏品Type.三途灯:           return 三途灯藏品;
        case 藏品Type.血海沉舟:           return 血海沉舟藏品;
        case 藏品Type.尸山白骨:           return 尸山白骨藏品;
        case 藏品Type.幽冥渡口:           return 幽冥渡口藏品;
        case 藏品Type.忘川渡口:           return 忘川渡口藏品;
        case 藏品Type.冥河渡魂舟:           return 冥河渡魂舟藏品;
        case 藏品Type.白骨葬星塔:           return 白骨葬星塔藏品;
        case 藏品Type.九幽引魂灯:           return 九幽引魂灯藏品;

        default:                          return null;
    }
}
	public static Sprite Get赌坊Icon(赌坊Type 赌坊Type)
	{
		switch (赌坊Type)
		{
			case 赌坊Type.铜钱巷: return 铜钱巷;
			case 赌坊Type.骰子坊: return 骰子坊;
			case 赌坊Type.聚宝斋: return 聚宝斋;
			case 赌坊Type.千金楼: return 千金楼;
			case 赌坊Type.灵石台: return 灵石台;
			case 赌坊Type.风云阁: return 风云阁;
			case 赌坊Type.万象庄: return 万象庄;
			case 赌坊Type.天机局: return 天机局;
			case 赌坊Type.玲珑幻境: return 玲珑幻境;
			case 赌坊Type.九幽赌窟: return 九幽赌窟;
			case 赌坊Type.星河赌坊: return 星河赌坊;
			case 赌坊Type.轮回台: return 轮回台;
			default: return null;
		}
	}
	
	public static Sprite Get赌坊Icon亮(赌坊Type 赌坊Type)
	{
		switch (赌坊Type)
		{
			case 赌坊Type.铜钱巷: return 铜钱巷亮;
			case 赌坊Type.骰子坊: return 骰子坊亮;
			case 赌坊Type.聚宝斋: return 聚宝斋亮;
			case 赌坊Type.千金楼: return 千金楼亮;
			case 赌坊Type.灵石台: return 灵石台亮;
			case 赌坊Type.风云阁: return 风云阁亮;
			case 赌坊Type.万象庄: return 万象庄亮;
			case 赌坊Type.天机局: return 天机局亮;
			case 赌坊Type.玲珑幻境: return 玲珑幻境亮;
			case 赌坊Type.九幽赌窟: return 九幽赌窟亮;
			case 赌坊Type.星河赌坊: return 星河赌坊亮;
			case 赌坊Type.轮回台: return 轮回台亮;
			default: return null;
		}
	}
	public static void Init()
	{
		// sync-compatible entry: runs all chunked load steps in one go, same behavior as the old Init
		IEnumerator e = InitAsync(null);
		while (e.MoveNext()) { }
	}

	private static Sprite 取秘宝等级Sprite(Sprite 一级, Sprite 二级, Sprite 三级, Sprite 四级, int 等级)
	{
		switch (等级)
		{
			case 1: return 一级;
			case 2: return 二级;
			case 3: return 三级;
			case 4: return 四级;
			default: return null;
		}
	}

	public static Sprite Get秘宝Sprite(秘宝地点 秘宝地点, 秘宝Type 秘宝Type, int 等级)
	{
		if (秘宝Type == 秘宝Type.暴击次数)
		{
			switch (秘宝地点)
			{
				case 秘宝地点.须弥宫:
					return 须弥陨圣晶;
				case 秘宝地点.八景宫:
					return 八景陨圣晶;
				case 秘宝地点.碧游宫:
					return 碧游陨圣晶;
				case 秘宝地点.玉虚宫:
					return 玉虚陨圣晶;
				case 秘宝地点.娲皇宫:
					return 娲皇陨圣晶;
			}
		}
		switch (秘宝地点)
		{
			case 秘宝地点.须弥宫:
				switch (秘宝Type)
				{
					case 秘宝Type.加全职业伤害: return 取秘宝等级Sprite(须弥通神玉1, 须弥通神玉2, 须弥通神玉3, 须弥通神玉4, 等级);
					case 秘宝Type.加全元素伤害: return 取秘宝等级Sprite(须弥五色石1, 须弥五色石2, 须弥五色石3, 须弥五色石4, 等级);
					case 秘宝Type.加暴击率: return 取秘宝等级Sprite(须弥洞玄石1, 须弥洞玄石2, 须弥洞玄石3, 须弥洞玄石4, 等级);
					case 秘宝Type.加暴击伤害: return 取秘宝等级Sprite(须弥崩天印1, 须弥崩天印2, 须弥崩天印3, 须弥崩天印4, 等级);
					case 秘宝Type.加最终伤害: return 取秘宝等级Sprite(须弥寂灭轮1, 须弥寂灭轮2, 须弥寂灭轮3, 须弥寂灭轮4, 等级);
					case 秘宝Type.加掉宝: return 取秘宝等级Sprite(须弥福缘石1, 须弥福缘石2, 须弥福缘石3, 须弥福缘石4, 等级);
					case 秘宝Type.加跟脚: return 取秘宝等级Sprite(须弥造化根1, 须弥造化根2, 须弥造化根3, 须弥造化根4, 等级);
					case 秘宝Type.加真灵: return 取秘宝等级Sprite(须弥真灵种1, 须弥真灵种2, 须弥真灵种3, 须弥真灵种4, 等级);
					case 秘宝Type.加轮回系数: return 取秘宝等级Sprite(须弥转生珠1, 须弥转生珠2, 须弥转生珠3, 须弥转生珠4, 等级);
				}
				break;

			case 秘宝地点.娲皇宫:
				switch (秘宝Type)
				{
					case 秘宝Type.加全职业伤害: return 取秘宝等级Sprite(娲皇通神玉1, 娲皇通神玉2, 娲皇通神玉3, 娲皇通神玉4, 等级);
					case 秘宝Type.加全元素伤害: return 取秘宝等级Sprite(娲皇五色石1, 娲皇五色石2, 娲皇五色石3, 娲皇五色石4, 等级);
					case 秘宝Type.加暴击率: return 取秘宝等级Sprite(娲皇洞玄石1, 娲皇洞玄石2, 娲皇洞玄石3, 娲皇洞玄石4, 等级);
					case 秘宝Type.加暴击伤害: return 取秘宝等级Sprite(娲皇崩天印1, 娲皇崩天印2, 娲皇崩天印3, 娲皇崩天印4, 等级);
					case 秘宝Type.加最终伤害: return 取秘宝等级Sprite(娲皇寂灭轮1, 娲皇寂灭轮2, 娲皇寂灭轮3, 娲皇寂灭轮4, 等级);
					case 秘宝Type.加掉宝: return 取秘宝等级Sprite(娲皇福缘石1, 娲皇福缘石2, 娲皇福缘石3, 娲皇福缘石4, 等级);
					case 秘宝Type.加跟脚: return 取秘宝等级Sprite(娲皇造化根1, 娲皇造化根2, 娲皇造化根3, 娲皇造化根4, 等级);
					case 秘宝Type.加真灵: return 取秘宝等级Sprite(娲皇真灵种1, 娲皇真灵种2, 娲皇真灵种3, 娲皇真灵种4, 等级);
					case 秘宝Type.加轮回系数: return 取秘宝等级Sprite(娲皇转生珠1, 娲皇转生珠2, 娲皇转生珠3, 娲皇转生珠4, 等级);
				}
				break;

			case 秘宝地点.碧游宫:
				switch (秘宝Type)
				{
					case 秘宝Type.加全职业伤害: return 取秘宝等级Sprite(碧游通神玉1, 碧游通神玉2, 碧游通神玉3, 碧游通神玉4, 等级);
					case 秘宝Type.加全元素伤害: return 取秘宝等级Sprite(碧游五色石1, 碧游五色石2, 碧游五色石3, 碧游五色石4, 等级);
					case 秘宝Type.加暴击率: return 取秘宝等级Sprite(碧游洞玄石1, 碧游洞玄石2, 碧游洞玄石3, 碧游洞玄石4, 等级);
					case 秘宝Type.加暴击伤害: return 取秘宝等级Sprite(碧游崩天印1, 碧游崩天印2, 碧游崩天印3, 碧游崩天印4, 等级);
					case 秘宝Type.加最终伤害: return 取秘宝等级Sprite(碧游寂灭轮1, 碧游寂灭轮2, 碧游寂灭轮3, 碧游寂灭轮4, 等级);
					case 秘宝Type.加掉宝: return 取秘宝等级Sprite(碧游福缘石1, 碧游福缘石2, 碧游福缘石3, 碧游福缘石4, 等级);
					case 秘宝Type.加跟脚: return 取秘宝等级Sprite(碧游造化根1, 碧游造化根2, 碧游造化根3, 碧游造化根4, 等级);
					case 秘宝Type.加真灵: return 取秘宝等级Sprite(碧游真灵种1, 碧游真灵种2, 碧游真灵种3, 碧游真灵种4, 等级);
					case 秘宝Type.加轮回系数: return 取秘宝等级Sprite(碧游转生珠1, 碧游转生珠2, 碧游转生珠3, 碧游转生珠4, 等级);
				}
				break;

			case 秘宝地点.玉虚宫:
				switch (秘宝Type)
				{
					case 秘宝Type.加全职业伤害: return 取秘宝等级Sprite(玉虚通神玉1, 玉虚通神玉2, 玉虚通神玉3, 玉虚通神玉4, 等级);
					case 秘宝Type.加全元素伤害: return 取秘宝等级Sprite(玉虚五色石1, 玉虚五色石2, 玉虚五色石3, 玉虚五色石4, 等级);
					case 秘宝Type.加暴击率: return 取秘宝等级Sprite(玉虚洞玄石1, 玉虚洞玄石2, 玉虚洞玄石3, 玉虚洞玄石4, 等级);
					case 秘宝Type.加暴击伤害: return 取秘宝等级Sprite(玉虚崩天印1, 玉虚崩天印2, 玉虚崩天印3, 玉虚崩天印4, 等级);
					case 秘宝Type.加最终伤害: return 取秘宝等级Sprite(玉虚寂灭轮1, 玉虚寂灭轮2, 玉虚寂灭轮3, 玉虚寂灭轮4, 等级);
					case 秘宝Type.加掉宝: return 取秘宝等级Sprite(玉虚福缘石1, 玉虚福缘石2, 玉虚福缘石3, 玉虚福缘石4, 等级);
					case 秘宝Type.加跟脚: return 取秘宝等级Sprite(玉虚造化根1, 玉虚造化根2, 玉虚造化根3, 玉虚造化根4, 等级);
					case 秘宝Type.加真灵: return 取秘宝等级Sprite(玉虚真灵种1, 玉虚真灵种2, 玉虚真灵种3, 玉虚真灵种4, 等级);
					case 秘宝Type.加轮回系数: return 取秘宝等级Sprite(玉虚转生珠1, 玉虚转生珠2, 玉虚转生珠3, 玉虚转生珠4, 等级);
				}
				break;

			case 秘宝地点.八景宫:
				switch (秘宝Type)
				{
					case 秘宝Type.加全职业伤害: return 取秘宝等级Sprite(八景通神玉1, 八景通神玉2, 八景通神玉3, 八景通神玉4, 等级);
					case 秘宝Type.加全元素伤害: return 取秘宝等级Sprite(八景五色石1, 八景五色石2, 八景五色石3, 八景五色石4, 等级);
					case 秘宝Type.加暴击率: return 取秘宝等级Sprite(八景洞玄石1, 八景洞玄石2, 八景洞玄石3, 八景洞玄石4, 等级);
					case 秘宝Type.加暴击伤害: return 取秘宝等级Sprite(八景崩天印1, 八景崩天印2, 八景崩天印3, 八景崩天印4, 等级);
					case 秘宝Type.加最终伤害: return 取秘宝等级Sprite(八景寂灭轮1, 八景寂灭轮2, 八景寂灭轮3, 八景寂灭轮4, 等级);
					case 秘宝Type.加掉宝: return 取秘宝等级Sprite(八景福缘石1, 八景福缘石2, 八景福缘石3, 八景福缘石4, 等级);
					case 秘宝Type.加跟脚: return 取秘宝等级Sprite(八景造化根1, 八景造化根2, 八景造化根3, 八景造化根4, 等级);
					case 秘宝Type.加真灵: return 取秘宝等级Sprite(八景真灵种1, 八景真灵种2, 八景真灵种3, 八景真灵种4, 等级);
					case 秘宝Type.加轮回系数: return 取秘宝等级Sprite(八景转生珠1, 八景转生珠2, 八景转生珠3, 八景转生珠4, 等级);
				}
				break;
		}

		return null;
	}

	public static Sprite Get气运icon(秘宝地点 地点)
	{
		switch (地点)
		{
			case 秘宝地点.须弥宫:
				return 须弥气运;
			case 秘宝地点.碧游宫:
				return 碧游气运;
			case 秘宝地点.娲皇宫:
				return 娲皇气运;
			case 秘宝地点.玉虚宫:
				return 玉虚气运;
			case 秘宝地点.八景宫:
				return 八景气运;
		}

		return null;
	}

	public static Sprite Get通用法器材料(int 阶数)
	{
		switch (阶数)
		{
			case 1:
				return 通用法器材料1;
			case 2:
				return 通用法器材料2;
			case 3:
				return 通用法器材料3;
			case 4:
				return 通用法器材料4;
			case 5:
				return 通用法器材料5;
			case 6:
				return 通用法器材料6;
			case 7:
				return 通用法器材料7;
			case 8:
				return 通用法器材料8;
			case 9:
				return 通用法器材料9;
			case 10:
				return 通用法器材料10;
			case 11:
				return 通用法器材料11;
			case 12:
				return 通用法器材料12;
			case 13:
				return 通用法器材料13;
			case 14:
				return 通用法器材料14;
			case 15:
				return 通用法器材料15;
			case 16:
				return 通用法器材料16;
		}

		return null;
	}
	
	
	public static Sprite Get通用仙石(int 阶数)
	{
		switch (阶数)
		{
			case 1:
				return 通用仙石1;
			case 2:
				return 通用仙石2;
			case 3:
				return 通用仙石3;
			case 4:
				return 通用仙石4;
			case 5:
				return 通用仙石5;
			case 6:
				return 通用仙石6;
			case 7:
				return 通用仙石7;
			case 8:
				return 通用仙石8;
			case 9:
				return 通用仙石9;
			case 10:
				return 通用仙石10;
			case 11:
				return 通用仙石11;
			case 12:
				return 通用仙石12;
			case 13:
				return 通用仙石13;
			case 14:
				return 通用仙石14;
			case 15:
				return 通用仙石15;
			case 16:
				return 通用仙石16;
		}

		return null;
	}

	public static Sprite Get灵矿场招募卡片(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品:
				return 灵矿场招募卡片白;
			case QualityType.地品:
				return 灵矿场招募卡片蓝;
			case QualityType.宇品:
				return 灵矿场招募卡片橙;
			case QualityType.洪品:
				return 灵矿场招募卡片红;
			case QualityType.荒品:
				return 灵矿场招募卡片彩;
		}

		return null;
	}

	public static Sprite Get灵矿场名册条目(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品:
				return 灵矿场名册条目白;
			case QualityType.地品:
				return 灵矿场名册条目蓝;
			case QualityType.宇品:
				return 灵矿场名册条目橙;
			case QualityType.洪品:
				return 灵矿场名册条目红;
			case QualityType.荒品:
				return 灵矿场名册条目彩;
		}

		return null;
	}

	public static Sprite Get灵矿场装备格(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场装备格白;
			case QualityType.地品: return 灵矿场装备格蓝;
			case QualityType.宇品: return 灵矿场装备格橙;
			case QualityType.洪品: return 灵矿场装备格红;
			case QualityType.荒品: return 灵矿场装备格彩;
		}
		return 灵矿场装备格白;
	}

	public static Sprite Get灵矿场物品底框(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场物品底框白;
			case QualityType.地品: return 灵矿场物品底框蓝;
			case QualityType.宇品: return 灵矿场物品底框橙;
			case QualityType.洪品: return 灵矿场物品底框红;
			case QualityType.荒品: return 灵矿场物品底框彩;
		}
		return 灵矿场物品底框白;
	}

	public static Sprite Get灵矿场物品品质图框(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场物品品质图框白;
			case QualityType.地品: return 灵矿场物品品质图框蓝;
			case QualityType.宇品: return 灵矿场物品品质图框橙;
			case QualityType.洪品: return 灵矿场物品品质图框红;
			case QualityType.荒品: return 灵矿场物品品质图框彩;
		}
		return 灵矿场物品品质图框白;
	}

	public static Sprite Get灵矿场物品名称条(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场物品名称条白;
			case QualityType.地品: return 灵矿场物品名称条蓝;
			case QualityType.宇品: return 灵矿场物品名称条橙;
			case QualityType.洪品: return 灵矿场物品名称条红;
			case QualityType.荒品: return 灵矿场物品名称条彩;
		}
		return 灵矿场物品名称条白;
	}

	public static Sprite Get灵矿场宝物品质底(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物品质底白;
			case QualityType.地品: return 灵矿场宝物品质底蓝;
			case QualityType.宇品: return 灵矿场宝物品质底橙;
			case QualityType.洪品: return 灵矿场宝物品质底红;
			case QualityType.荒品: return 灵矿场宝物品质底彩;
		}
		return 灵矿场宝物品质底白;
	}

	public static Sprite Get灵矿场宝物品质角标(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物品质角标白;
			case QualityType.地品: return 灵矿场宝物品质角标蓝;
			case QualityType.宇品: return 灵矿场宝物品质角标橙;
			case QualityType.洪品: return 灵矿场宝物品质角标红;
			case QualityType.荒品: return 灵矿场宝物品质角标彩;
		}
		return 灵矿场宝物品质角标白;
	}

	public static Sprite Get灵矿场宝物佩戴圆托(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物佩戴圆托白;
			case QualityType.地品: return 灵矿场宝物佩戴圆托蓝;
			case QualityType.宇品: return 灵矿场宝物佩戴圆托橙;
			case QualityType.洪品: return 灵矿场宝物佩戴圆托红;
			case QualityType.荒品: return 灵矿场宝物佩戴圆托彩;
		}
		return 灵矿场宝物佩戴圆托白;
	}

	public static Sprite Get灵矿场宝物等级牌(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物等级牌白;
			case QualityType.地品: return 灵矿场宝物等级牌蓝;
			case QualityType.宇品: return 灵矿场宝物等级牌橙;
			case QualityType.洪品: return 灵矿场宝物等级牌红;
			case QualityType.荒品: return 灵矿场宝物等级牌彩;
		}
		return 灵矿场宝物等级牌白;
	}

	public static Sprite Get灵矿场宝物品质底选中(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物品质底选中白;
			case QualityType.地品: return 灵矿场宝物品质底选中蓝;
			case QualityType.宇品: return 灵矿场宝物品质底选中橙;
			case QualityType.洪品: return 灵矿场宝物品质底选中红;
			case QualityType.荒品: return 灵矿场宝物品质底选中彩;
		}
		return 灵矿场宝物品质底选中白;
	}

	public static Sprite Get灵矿场宝物详情圆托(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物详情圆托白;
			case QualityType.地品: return 灵矿场宝物详情圆托蓝;
			case QualityType.宇品: return 灵矿场宝物详情圆托橙;
			case QualityType.洪品: return 灵矿场宝物详情圆托红;
			case QualityType.荒品: return 灵矿场宝物详情圆托彩;
		}
		return 灵矿场宝物详情圆托白;
	}

	public static Sprite Get灵矿场宝物详情品级签(QualityType quality)
	{
		switch (quality)
		{
			case QualityType.黄品: return 灵矿场宝物详情品级签白;
			case QualityType.地品: return 灵矿场宝物详情品级签蓝;
			case QualityType.宇品: return 灵矿场宝物详情品级签橙;
			case QualityType.洪品: return 灵矿场宝物详情品级签红;
			case QualityType.荒品: return 灵矿场宝物详情品级签彩;
		}
		return 灵矿场宝物详情品级签白;
	}

	public static Sprite Get英雄列表行框常态(QualityType quality)
	{
		int index = (int)quality;
		if (index > 0 && index < 英雄列表行框常态.Length && 英雄列表行框常态[index] != null) return 英雄列表行框常态[index];
		return 英雄列表行框常态[1];
	}

	public static Sprite Get英雄列表行框选中(QualityType quality)
	{
		int index = (int)quality;
		if (index > 0 && index < 英雄列表行框选中.Length && 英雄列表行框选中[index] != null) return 英雄列表行框选中[index];
		return 英雄列表行框选中[1];
	}

	private static Sprite[] 灵矿Sprites;
	private static Sprite[] 宝箱Sprites;
	private static Sprite[] 宝物Sprites;

	// 灵矿图标：Sprite/灵矿场/灵矿 图集，1-10阶分别对应 灵矿_0 ~ 灵矿_9
	public static Sprite Get灵矿Sprite(int 阶数, QualityType quality)
	{
		if (阶数 < 1 || 阶数 > 10) return null;

		if (灵矿Sprites == null) 灵矿Sprites = LoadSprites按编号("Sprite/灵矿场/灵矿");

		int index = 阶数 - 1;
		if (index < 0 || index >= 灵矿Sprites.Length) return null;
		return 灵矿Sprites[index];
	}

	// 宝箱图标：Sprite/灵矿场/宝箱 图集，普通_0、卓越_1、至尊_2
	public static Sprite Get宝箱Sprite(宝箱品质 quality)
	{
		if (宝箱Sprites == null) 宝箱Sprites = LoadSprites按编号("Sprite/灵矿场/宝箱");

		int index = (int)quality;
		if (index < 0 || index >= 宝箱Sprites.Length) return null;
		return 宝箱Sprites[index];
	}

	// 宝物图标：宝物1 的 0~11 加宝物2 的 0~4，按宝物类型顺序排列
	public static Sprite Get宝物Sprite(宝物Type type)
	{
		if (宝物Sprites == null)
		{
			Sprite[] 第一组 = LoadSprites按编号("Sprite/灵矿场/宝物1");
			Sprite[] 第二组 = LoadSprites按编号("Sprite/灵矿场/宝物2");
			宝物Sprites = new Sprite[第一组.Length + 第二组.Length];
			Array.Copy(第一组, 0, 宝物Sprites, 0, 第一组.Length);
			Array.Copy(第二组, 0, 宝物Sprites, 第一组.Length, 第二组.Length);
		}

		int index = (int)type - 1;
		if (index < 0 || index >= 宝物Sprites.Length) return null;
		return 宝物Sprites[index];
	}

	// 按资源名末尾的编号排序，保证 宝箱_0、宝箱_1 ... 的顺序
	private static Sprite[] LoadSprites按编号(string path)
	{
		Sprite[] sprites = Resources.LoadAll<Sprite>(path);
		Array.Sort(sprites, (a, b) => Get编号(a.name).CompareTo(Get编号(b.name)));
		return sprites;
	}

	private static int Get编号(string name)
	{
		int index = name.LastIndexOf('_');
		if (index < 0) return 0;
		return int.TryParse(name.Substring(index + 1), out int number) ? number : 0;
	}

	public static Sprite Get矿工装备Sprite(矿工装备Type type, int 阶数)
	{
		if (阶数 < 1 || 阶数 > 10) return null;

		Sprite[] sprites = null;
		switch (type)
		{
			case 矿工装备Type.稿子:
				sprites = 矿工装备稿子;
				break;
			case 矿工装备Type.衣服:
				sprites = 矿工装备衣服;
				break;
			case 矿工装备Type.护手:
				sprites = 矿工装备护手;
				break;
			case 矿工装备Type.罗盘:
				sprites = 矿工装备罗盘;
				break;
		}

		if (sprites == null || sprites.Length < 阶数) return null;
		return sprites[阶数 - 1];
	}

	private static Sprite[] Load矿工装备Sprites(string 资源名称)
	{
		Sprite[] 全部Sprites = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/" + 资源名称);
		Sprite[] 阶数Sprites = new Sprite[10];
		for (int i = 0; i < 阶数Sprites.Length && i < 全部Sprites.Length; i++)
		{
			阶数Sprites[i] = 全部Sprites[i];
		}
		return 阶数Sprites;
	}

	public static Sprite Get矿工头像(矿工类型 type, int 阶数, QualityType quality)
	{
		return Get矿工Sprite(矿工头像SpriteCache, type, 阶数, quality);
	}

	public static Sprite Get矿工立绘(矿工类型 type, int 阶数, QualityType quality)
	{
		return Get矿工Sprite(矿工立绘SpriteCache, type, 阶数, quality);
	}

	/// <summary>
	/// 按新结构加载矿工头像/立绘：每个"矿工类型+品质"对应一张 SpriteSheet，
	/// SpriteSheet 内含 10 个切图，索引 0~9 依次对应 1~10 阶。
	/// 资源路径模板：Sprite/灵矿场/{资源目录}/{minerName}{品质后缀}
	/// </summary>
	private static Dictionary<矿工类型, Sprite[,]> Load矿工Sprites(string 资源目录)
	{
		Dictionary<矿工类型, Sprite[,]> cache = new Dictionary<矿工类型, Sprite[,]>();
		for (int typeIndex = 1; typeIndex <= 5; typeIndex++)
		{
			矿工类型 type = (矿工类型)typeIndex;
			string minerName = type.ToString();
			Sprite[,] sprites = new Sprite[10, 矿工品质后缀.Length];
			for (int qualityIndex = 0; qualityIndex < 矿工品质后缀.Length; qualityIndex++)
			{
				// 新路径：Sprite/灵矿场/{资源目录}/疾行矿工白  (Resources 会自动匹配同名 SpriteSheet)
				Sprite[] 切图 = Resources.LoadAll<Sprite>($"Sprite/灵矿场/{资源目录}/{minerName}{矿工品质后缀[qualityIndex]}");
				for (int 阶数 = 1; 阶数 <= 10 && 阶数 - 1 < 切图.Length; 阶数++)
				{
					sprites[阶数 - 1, qualityIndex] = 切图[阶数 - 1];
				}
			}
			cache[type] = sprites;
		}
		return cache;
	}

	private static Sprite Get矿工Sprite(Dictionary<矿工类型, Sprite[,]> cache, 矿工类型 type, int 阶数, QualityType quality)
	{
		int qualityIndex = Array.IndexOf(矿工品质Types, quality);
		if (阶数 < 1 || 阶数 > 10 || qualityIndex < 0 || !cache.TryGetValue(type, out Sprite[,] sprites))
		{
			return null;
		}
		return sprites[阶数 - 1, qualityIndex];
	}

	public static Sprite Get词条标签(QualityType qualityType)
	{
		switch (qualityType)
		{
			case QualityType.黄品:
				return 词条标签白;
			case QualityType.玄品:
				return 词条标签绿;
			case QualityType.地品:
				return 词条标签蓝;
			case QualityType.天品:
				return 词条标签紫;
			case QualityType.宇品:
				return 词条标签橙;
			case QualityType.宙品:
				return 词条标签粉;
			case QualityType.洪品:
				return 词条标签红;
			case QualityType.荒品:
				return 词条标签彩;
		}
		return 词条标签白;
	}
	/// <summary>
	/// Chunked loading of all Resources assets: yields a frame every <c>chunk</c> load
	/// statements and reports progress (0~1) via onProgress. Driven by StartLoadWindow
	/// after the player clicks Start, so the loading UI keeps rendering smoothly.
	/// </summary>
	public static IEnumerator InitAsync(System.Action<float> onProgress)
	{
		const float totalItems = 2586f;
		词条标签白=Resources.Load<Sprite>("Sprite/词条标签/白");
		词条标签绿=Resources.Load<Sprite>("Sprite/词条标签/绿");
		词条标签蓝=Resources.Load<Sprite>("Sprite/词条标签/蓝");
		词条标签紫=Resources.Load<Sprite>("Sprite/词条标签/紫");
		词条标签橙=Resources.Load<Sprite>("Sprite/词条标签/橙");
		词条标签粉=Resources.Load<Sprite>("Sprite/词条标签/粉");
		词条标签红=Resources.Load<Sprite>("Sprite/词条标签/红");
		词条标签彩=Resources.Load<Sprite>("Sprite/词条标签/彩");

		
		主线任务=Resources.Load<Sprite>("Sprite/道场/主线");
		支线任务=Resources.Load<Sprite>("Sprite/道场/支线");

		灵矿场锁=Resources.Load<Sprite>("Sprite/灵矿场/锁");
		灵矿场解锁=Resources.Load<Sprite>("Sprite/灵矿场/解锁");
		
		破限按钮亮=Resources.LoadAll<Sprite>("Sprite/DaoJu/破限境界按钮")[0];
		破限按钮暗=Resources.LoadAll<Sprite>("Sprite/DaoJu/破限境界按钮")[1];

			破限境界条亮=Resources.Load<Sprite>("Sprite/储物袋新/境界条底_选中");
			破限境界条暗=Resources.Load<Sprite>("Sprite/储物袋新/境界条底_普通");
			string[] 储物袋新品质名 = { "", "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };
			for (int i = 1; i < 储物袋新品质名.Length; i++)
			{
				突破卡底列表[i] = Resources.Load<Sprite>("Sprite/储物袋新/突破卡底_" + 储物袋新品质名[i]);
				灵果品质框列表[i] = Resources.Load<Sprite>("Sprite/储物袋新/灵果品质框_" + 储物袋新品质名[i]);
				突破按钮底列表[i] = Resources.Load<Sprite>("Sprite/储物袋新/突破按钮底_" + 储物袋新品质名[i]);
			}

		灵矿场招募卡片白=Resources.Load<Sprite>("Sprite/灵矿场/招募卡片白");
		灵矿场招募卡片蓝=Resources.Load<Sprite>("Sprite/灵矿场/招募卡片蓝");
		灵矿场招募卡片橙=Resources.Load<Sprite>("Sprite/灵矿场/招募卡片橙");
		灵矿场招募卡片红=Resources.Load<Sprite>("Sprite/灵矿场/招募卡片红");
		灵矿场招募卡片彩=Resources.Load<Sprite>("Sprite/灵矿场/招募卡片彩");
		灵矿场名册条目白=Resources.Load<Sprite>("Sprite/灵矿场/名册条目白");
		灵矿场名册条目蓝=Resources.Load<Sprite>("Sprite/灵矿场/名册条目蓝");
		灵矿场名册条目橙=Resources.Load<Sprite>("Sprite/灵矿场/名册条目橙");
		灵矿场名册条目红=Resources.Load<Sprite>("Sprite/灵矿场/名册条目红");
		灵矿场名册条目彩=Resources.Load<Sprite>("Sprite/灵矿场/名册条目彩");
		矿工装备稿子=Load矿工装备Sprites("稿子");
		矿工装备衣服=Load矿工装备Sprites("衣服");
		矿工装备护手=Load矿工装备Sprites("护手");
		矿工装备罗盘=Load矿工装备Sprites("罗盘");
		矿工头像SpriteCache = Load矿工Sprites("矿工头像");
		矿工立绘SpriteCache = Load矿工Sprites("矿工立绘");

		灵矿场页签灵矿=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0102_页签_143x71");
		灵矿场页签装备=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0094_页签_143x71");
		灵矿场页签宝箱=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0105_页签_143x71");
		灵矿场页签宝物=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0106_页签_143x71");
		灵矿场悬停=Resources.Load<Sprite>("Sprite/灵矿场新/08_通用交互/悬停");
		灵矿场按下=Resources.Load<Sprite>("Sprite/灵矿场新/08_通用交互/按下");
		灵矿场勾选框亮=Resources.Load<Sprite>("Sprite/灵矿场/勾选框亮");
		灵矿场勾选框暗=Resources.Load<Sprite>("Sprite/灵矿场/勾选框暗");
		灵矿场分解复选行亮=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0064_复选行_196x54");
		灵矿场分解复选行暗=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0051_复选行_196x54");
		灵矿场分解勾选框亮=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0055_勾选方框_27x27");
		灵矿场分解勾选框暗=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0052_勾选方框_27x27");
		灵矿场洗炼锁定底=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0109_已锁定底_131x48");
		灵矿场洗炼未锁定底=Resources.Load<Sprite>("Sprite/灵矿场新/03_按钮与状态/0111_未锁定底_131x48");
		灵矿场开关亮=Resources.Load<Sprite>("Sprite/灵矿场/开关亮");
		灵矿场开关暗=Resources.Load<Sprite>("Sprite/灵矿场/开关暗");
		灵矿场阶位亮=Resources.Load<Sprite>("Sprite/灵矿场/阶位亮");
		灵矿场阶位暗=Resources.Load<Sprite>("Sprite/灵矿场/阶位暗");
		灵矿场词条签=Resources.Load<Sprite>("Sprite/灵矿场/词条签");
		灵矿场删除亮=Resources.Load<Sprite>("Sprite/灵矿场/删除底亮");
		灵矿场删除暗=Resources.Load<Sprite>("Sprite/灵矿场/删除底暗");
		灵矿场装备格白=Resources.Load<Sprite>("Sprite/灵矿场/装备格白");
		灵矿场装备格蓝=Resources.Load<Sprite>("Sprite/灵矿场/装备格蓝");
		灵矿场装备格橙=Resources.Load<Sprite>("Sprite/灵矿场/装备格橙");
		灵矿场装备格红=Resources.Load<Sprite>("Sprite/灵矿场/装备格红");
		灵矿场装备格彩=Resources.Load<Sprite>("Sprite/灵矿场/装备格彩");
		灵矿场装备格空=Resources.Load<Sprite>("Sprite/灵矿场/装备格空");
		灵矿场物品底框白=Resources.Load<Sprite>("Sprite/灵矿场/物品底框白");
		灵矿场物品底框蓝=Resources.Load<Sprite>("Sprite/灵矿场/物品底框蓝");
		灵矿场物品底框橙=Resources.Load<Sprite>("Sprite/灵矿场/物品底框橙");
		灵矿场物品底框红=Resources.Load<Sprite>("Sprite/灵矿场/物品底框红");
		灵矿场物品底框彩=Resources.Load<Sprite>("Sprite/灵矿场/物品底框彩");
		灵矿场物品品质图框白=Resources.Load<Sprite>("Sprite/灵矿场/物品品质图框白");
		灵矿场物品品质图框蓝=Resources.Load<Sprite>("Sprite/灵矿场/物品品质图框蓝");
		灵矿场物品品质图框橙=Resources.Load<Sprite>("Sprite/灵矿场/物品品质图框橙");
		灵矿场物品品质图框红=Resources.Load<Sprite>("Sprite/灵矿场/物品品质图框红");
		灵矿场物品品质图框彩=Resources.Load<Sprite>("Sprite/灵矿场/物品品质图框彩");
		灵矿场物品名称条白=Resources.Load<Sprite>("Sprite/灵矿场/物品名称条白");
		灵矿场物品名称条蓝=Resources.Load<Sprite>("Sprite/灵矿场/物品名称条蓝");
		灵矿场物品名称条橙=Resources.Load<Sprite>("Sprite/灵矿场/物品名称条橙");
		灵矿场物品名称条红=Resources.Load<Sprite>("Sprite/灵矿场/物品名称条红");
		灵矿场物品名称条彩=Resources.Load<Sprite>("Sprite/灵矿场/物品名称条彩");
		灵矿场宝物品质底白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/02_宝物品质底/01_白_宝物品质底_147x147");
		灵矿场宝物品质底蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/02_宝物品质底/02_蓝_宝物品质底_147x147");
		灵矿场宝物品质底橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/02_宝物品质底/03_橙_宝物品质底_147x147");
		灵矿场宝物品质底红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/02_宝物品质底/04_红_宝物品质底_147x147");
		灵矿场宝物品质底彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/02_宝物品质底/05_彩_宝物品质底_147x147");
		灵矿场宝物品质角标白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/06_品质角标/01_白_品质角标_52x26");
		灵矿场宝物品质角标蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/06_品质角标/02_蓝_品质角标_52x26");
		灵矿场宝物品质角标橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/06_品质角标/03_橙_品质角标_52x26");
		灵矿场宝物品质角标红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/06_品质角标/04_红_品质角标_52x26");
		灵矿场宝物品质角标彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/06_品质角标/05_彩_品质角标_52x26");
		灵矿场宝物佩戴圆托白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/01_佩戴圆托/01_白_佩戴圆托_138x138");
		灵矿场宝物佩戴圆托蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/01_佩戴圆托/02_蓝_佩戴圆托_138x138");
		灵矿场宝物佩戴圆托橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/01_佩戴圆托/03_橙_佩戴圆托_138x138");
		灵矿场宝物佩戴圆托红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/01_佩戴圆托/04_红_佩戴圆托_138x138");
		灵矿场宝物佩戴圆托彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/01_佩戴圆托/05_彩_佩戴圆托_138x138");
		灵矿场宝物等级牌白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/05_等级牌/01_白_等级牌_119x29");
		灵矿场宝物等级牌蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/05_等级牌/02_蓝_等级牌_119x29");
		灵矿场宝物等级牌橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/05_等级牌/03_橙_等级牌_119x29");
		灵矿场宝物等级牌红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/05_等级牌/04_红_等级牌_119x29");
		灵矿场宝物等级牌彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/05_等级牌/05_彩_等级牌_119x29");
		灵矿场宝物品质底选中白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/04_宝物品质底选中/01_白_宝物品质底选中_161x161");
		灵矿场宝物品质底选中蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/04_宝物品质底选中/02_蓝_宝物品质底选中_161x161");
		灵矿场宝物品质底选中橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/04_宝物品质底选中/03_橙_宝物品质底选中_161x161");
		灵矿场宝物品质底选中红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/04_宝物品质底选中/04_红_宝物品质底选中_161x161");
		灵矿场宝物品质底选中彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/04_宝物品质底选中/05_彩_宝物品质底选中_161x161");
		灵矿场宝物详情圆托白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/03_详情圆托/01_白_详情圆托_168x168");
		灵矿场宝物详情圆托蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/03_详情圆托/02_蓝_详情圆托_168x168");
		灵矿场宝物详情圆托橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/03_详情圆托/03_橙_详情圆托_168x168");
		灵矿场宝物详情圆托红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/03_详情圆托/04_红_详情圆托_168x168");
		灵矿场宝物详情圆托彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/03_详情圆托/05_彩_详情圆托_168x168");
		灵矿场宝物详情品级签白=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/07_详情品级签/01_白_详情品级签_62x30");
		灵矿场宝物详情品级签蓝=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/07_详情品级签/02_蓝_详情品级签_62x30");
		灵矿场宝物详情品级签橙=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/07_详情品级签/03_橙_详情品级签_62x30");
		灵矿场宝物详情品级签红=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/07_详情品级签/04_红_详情品级签_62x30");
		灵矿场宝物详情品级签彩=Resources.Load<Sprite>("Sprite/灵矿场新/品质背景框/07_详情品级签/05_彩_详情品级签_62x30");
		string[] 英雄列表品质名 = { "", "黄品_白", "玄品_绿", "地品_蓝", "天品_紫", "宇品_橙", "宙品_粉", "洪品_红", "荒品_彩" };
		for (int i = 1; i < 英雄列表品质名.Length; i++)
		{
			string 英雄列表行框名 = "0" + i + "_" + 英雄列表品质名[i];
			英雄列表行框常态[i] = Resources.Load<Sprite>("Sprite/英雄详情新/英雄详情_V06_英雄列表八品框/01_常态/" + 英雄列表行框名);
			英雄列表行框选中[i] = Resources.Load<Sprite>("Sprite/英雄详情新/英雄详情_V06_英雄列表八品框/03_选中/" + 英雄列表行框名);
		}

		锻造石=Get道具2Sprite(14);
		职业经验=Get道具Sprite(12);
		通用仙石1=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[0];
		通用仙石2=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[1];
		通用仙石3=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[2];
		通用仙石4=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[3];
		通用仙石5=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[4];
		通用仙石6=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[5];
		通用仙石7=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[6];
		通用仙石8=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[7];
		通用仙石9=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[8];
		通用仙石10=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[9];
		通用仙石11=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[10];
		通用仙石12=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[11];
		通用仙石13=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[12];
		通用仙石14=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[13];
		通用仙石15=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[14];
		通用仙石16=Resources.LoadAll<Sprite>("Sprite/仙石/仙石")[15];
		
		通用法器材料1=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[0];
		通用法器材料2=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[1];
		通用法器材料3=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[2];
		通用法器材料4=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[3];
		通用法器材料5=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[4];
		通用法器材料6=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[5];
		通用法器材料7=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[6];
		通用法器材料8=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[7];
		通用法器材料9=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[8];
		通用法器材料10=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[9];
		通用法器材料11=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[10];
		通用法器材料12=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[11];
		通用法器材料13=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[12];
		通用法器材料14=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[13];
		通用法器材料15=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[14];
		通用法器材料16=Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料")[15];
		
		须弥气运=Get道具2Sprite(9);
		碧游气运=Get道具2Sprite(10);
		娲皇气运=Get道具2Sprite(11);
		玉虚气运=Get道具2Sprite(12);
		八景气运=Get道具2Sprite(13);
		
		须弥陨圣晶=Resources.LoadAll<Sprite>("Sprite/天外天/陨圣晶")[3];
		碧游陨圣晶=Resources.LoadAll<Sprite>("Sprite/天外天/陨圣晶")[6];
		娲皇陨圣晶=Resources.LoadAll<Sprite>("Sprite/天外天/陨圣晶")[9];
		玉虚陨圣晶=Resources.LoadAll<Sprite>("Sprite/天外天/陨圣晶")[11];
		八景陨圣晶=Resources.LoadAll<Sprite>("Sprite/天外天/陨圣晶")[13];

		须弥通神玉1= Resources.LoadAll<Sprite>("Sprite/天外天/3")[0];
		须弥通神玉2= Resources.LoadAll<Sprite>("Sprite/天外天/3")[1];
		须弥通神玉3= Resources.LoadAll<Sprite>("Sprite/天外天/3")[2];
		须弥通神玉4= Resources.LoadAll<Sprite>("Sprite/天外天/3")[3];
		
		娲皇通神玉1= Resources.LoadAll<Sprite>("Sprite/天外天/1")[0];
		娲皇通神玉2= Resources.LoadAll<Sprite>("Sprite/天外天/1")[1];
		娲皇通神玉3= Resources.LoadAll<Sprite>("Sprite/天外天/1")[2];
		娲皇通神玉4= Resources.LoadAll<Sprite>("Sprite/天外天/1")[3];
		
		八景通神玉1= Resources.LoadAll<Sprite>("Sprite/天外天/7")[8];
		八景通神玉2= Resources.LoadAll<Sprite>("Sprite/天外天/7")[9];
		八景通神玉3= Resources.LoadAll<Sprite>("Sprite/天外天/7")[10];
		八景通神玉4= Resources.LoadAll<Sprite>("Sprite/天外天/7")[11];
		
		玉虚通神玉1= Resources.LoadAll<Sprite>("Sprite/天外天/9")[12];
		玉虚通神玉2= Resources.LoadAll<Sprite>("Sprite/天外天/9")[13];
		玉虚通神玉3= Resources.LoadAll<Sprite>("Sprite/天外天/9")[14];
		玉虚通神玉4= Resources.LoadAll<Sprite>("Sprite/天外天/9")[15];
		
		碧游通神玉1= Resources.LoadAll<Sprite>("Sprite/天外天/5")[4];
		碧游通神玉2= Resources.LoadAll<Sprite>("Sprite/天外天/5")[5];
		碧游通神玉3= Resources.LoadAll<Sprite>("Sprite/天外天/5")[6];
		碧游通神玉4= Resources.LoadAll<Sprite>("Sprite/天外天/5")[7];
		
		须弥五色石1= Resources.LoadAll<Sprite>("Sprite/天外天/3")[4];
		须弥五色石2= Resources.LoadAll<Sprite>("Sprite/天外天/3")[5];
		须弥五色石3= Resources.LoadAll<Sprite>("Sprite/天外天/3")[6];
		须弥五色石4= Resources.LoadAll<Sprite>("Sprite/天外天/3")[7];
		
		娲皇五色石1= Resources.LoadAll<Sprite>("Sprite/天外天/1")[4];
		娲皇五色石2= Resources.LoadAll<Sprite>("Sprite/天外天/1")[5];
		娲皇五色石3= Resources.LoadAll<Sprite>("Sprite/天外天/1")[6];
		娲皇五色石4= Resources.LoadAll<Sprite>("Sprite/天外天/1")[7];
		
		八景五色石1= Resources.LoadAll<Sprite>("Sprite/天外天/7")[12];
		八景五色石2= Resources.LoadAll<Sprite>("Sprite/天外天/7")[13];
		八景五色石3= Resources.LoadAll<Sprite>("Sprite/天外天/7")[14];
		八景五色石4= Resources.LoadAll<Sprite>("Sprite/天外天/7")[15];
		
		玉虚五色石1= Resources.LoadAll<Sprite>("Sprite/天外天/10")[0];
		玉虚五色石2= Resources.LoadAll<Sprite>("Sprite/天外天/10")[1];
		玉虚五色石3= Resources.LoadAll<Sprite>("Sprite/天外天/10")[2];
		玉虚五色石4= Resources.LoadAll<Sprite>("Sprite/天外天/10")[3];
		
		碧游五色石1= Resources.LoadAll<Sprite>("Sprite/天外天/5")[8];
		碧游五色石2= Resources.LoadAll<Sprite>("Sprite/天外天/5")[9];
		碧游五色石3= Resources.LoadAll<Sprite>("Sprite/天外天/5")[10];
		碧游五色石4= Resources.LoadAll<Sprite>("Sprite/天外天/5")[11];
		
		须弥洞玄石1= Resources.LoadAll<Sprite>("Sprite/天外天/3")[8];
		须弥洞玄石2= Resources.LoadAll<Sprite>("Sprite/天外天/3")[9];
		须弥洞玄石3= Resources.LoadAll<Sprite>("Sprite/天外天/3")[10];
		须弥洞玄石4= Resources.LoadAll<Sprite>("Sprite/天外天/3")[11];
		
		
		娲皇洞玄石1= Resources.LoadAll<Sprite>("Sprite/天外天/1")[8];
		娲皇洞玄石2= Resources.LoadAll<Sprite>("Sprite/天外天/1")[9];
		娲皇洞玄石3= Resources.LoadAll<Sprite>("Sprite/天外天/1")[10];
		娲皇洞玄石4= Resources.LoadAll<Sprite>("Sprite/天外天/1")[11];
		
		八景洞玄石1= Resources.LoadAll<Sprite>("Sprite/天外天/8")[0];
		八景洞玄石2= Resources.LoadAll<Sprite>("Sprite/天外天/8")[1];
		八景洞玄石3= Resources.LoadAll<Sprite>("Sprite/天外天/8")[2];
		八景洞玄石4= Resources.LoadAll<Sprite>("Sprite/天外天/8")[3];
		
		玉虚洞玄石1= Resources.LoadAll<Sprite>("Sprite/天外天/10")[4];
		玉虚洞玄石2= Resources.LoadAll<Sprite>("Sprite/天外天/10")[5];
		玉虚洞玄石3= Resources.LoadAll<Sprite>("Sprite/天外天/10")[6];
		玉虚洞玄石4= Resources.LoadAll<Sprite>("Sprite/天外天/10")[7];
		
		碧游洞玄石1= Resources.LoadAll<Sprite>("Sprite/天外天/5")[12];
		碧游洞玄石2= Resources.LoadAll<Sprite>("Sprite/天外天/5")[13];
		碧游洞玄石3= Resources.LoadAll<Sprite>("Sprite/天外天/5")[14];
		碧游洞玄石4= Resources.LoadAll<Sprite>("Sprite/天外天/5")[15];
		
		须弥崩天印1= Resources.LoadAll<Sprite>("Sprite/天外天/3")[12];
		须弥崩天印2= Resources.LoadAll<Sprite>("Sprite/天外天/3")[13];
		须弥崩天印3= Resources.LoadAll<Sprite>("Sprite/天外天/3")[14];
		须弥崩天印4= Resources.LoadAll<Sprite>("Sprite/天外天/3")[15];
		
		娲皇崩天印1= Resources.LoadAll<Sprite>("Sprite/天外天/1")[12];
		娲皇崩天印2= Resources.LoadAll<Sprite>("Sprite/天外天/1")[13];
		娲皇崩天印3= Resources.LoadAll<Sprite>("Sprite/天外天/1")[14];
		娲皇崩天印4= Resources.LoadAll<Sprite>("Sprite/天外天/1")[15];
		
		八景崩天印1= Resources.LoadAll<Sprite>("Sprite/天外天/8")[4];
		八景崩天印2= Resources.LoadAll<Sprite>("Sprite/天外天/8")[5];
		八景崩天印3= Resources.LoadAll<Sprite>("Sprite/天外天/8")[6];
		八景崩天印4= Resources.LoadAll<Sprite>("Sprite/天外天/8")[7];
		
		玉虚崩天印1= Resources.LoadAll<Sprite>("Sprite/天外天/10")[8];
		玉虚崩天印2= Resources.LoadAll<Sprite>("Sprite/天外天/10")[9];
		玉虚崩天印3= Resources.LoadAll<Sprite>("Sprite/天外天/10")[10];
		玉虚崩天印4= Resources.LoadAll<Sprite>("Sprite/天外天/10")[11];
		
		碧游崩天印1= Resources.LoadAll<Sprite>("Sprite/天外天/6")[0];
		碧游崩天印2= Resources.LoadAll<Sprite>("Sprite/天外天/6")[1];
		碧游崩天印3= Resources.LoadAll<Sprite>("Sprite/天外天/6")[2];
		碧游崩天印4= Resources.LoadAll<Sprite>("Sprite/天外天/6")[3];
		
		须弥寂灭轮1= Resources.LoadAll<Sprite>("Sprite/天外天/4")[0];
		须弥寂灭轮2= Resources.LoadAll<Sprite>("Sprite/天外天/4")[1];
		须弥寂灭轮3= Resources.LoadAll<Sprite>("Sprite/天外天/4")[2];
		须弥寂灭轮4= Resources.LoadAll<Sprite>("Sprite/天外天/4")[3];
		
		娲皇寂灭轮1= Resources.LoadAll<Sprite>("Sprite/天外天/2")[0];
		娲皇寂灭轮2= Resources.LoadAll<Sprite>("Sprite/天外天/2")[1];
		娲皇寂灭轮3= Resources.LoadAll<Sprite>("Sprite/天外天/2")[2];
		娲皇寂灭轮4= Resources.LoadAll<Sprite>("Sprite/天外天/2")[3];
		
		八景寂灭轮1= Resources.LoadAll<Sprite>("Sprite/天外天/8")[8];
		八景寂灭轮2= Resources.LoadAll<Sprite>("Sprite/天外天/8")[9];
		八景寂灭轮3= Resources.LoadAll<Sprite>("Sprite/天外天/8")[10];
		八景寂灭轮4= Resources.LoadAll<Sprite>("Sprite/天外天/8")[11];
		
		玉虚寂灭轮1= Resources.LoadAll<Sprite>("Sprite/天外天/10")[12];
		玉虚寂灭轮2= Resources.LoadAll<Sprite>("Sprite/天外天/10")[13];
		玉虚寂灭轮3= Resources.LoadAll<Sprite>("Sprite/天外天/10")[14];
		玉虚寂灭轮4= Resources.LoadAll<Sprite>("Sprite/天外天/10")[15];
		
		碧游寂灭轮1= Resources.LoadAll<Sprite>("Sprite/天外天/6")[4];
		碧游寂灭轮2= Resources.LoadAll<Sprite>("Sprite/天外天/6")[5];
		碧游寂灭轮3= Resources.LoadAll<Sprite>("Sprite/天外天/6")[6];
		碧游寂灭轮4= Resources.LoadAll<Sprite>("Sprite/天外天/6")[7];
		
		须弥福缘石1= Resources.LoadAll<Sprite>("Sprite/天外天/4")[4];
		须弥福缘石2= Resources.LoadAll<Sprite>("Sprite/天外天/4")[5];
		须弥福缘石3= Resources.LoadAll<Sprite>("Sprite/天外天/4")[6];
		须弥福缘石4= Resources.LoadAll<Sprite>("Sprite/天外天/4")[7];
		
		娲皇福缘石1= Resources.LoadAll<Sprite>("Sprite/天外天/2")[4];
		娲皇福缘石2= Resources.LoadAll<Sprite>("Sprite/天外天/2")[5];
		娲皇福缘石3= Resources.LoadAll<Sprite>("Sprite/天外天/2")[6];
		娲皇福缘石4= Resources.LoadAll<Sprite>("Sprite/天外天/2")[7];
		
		八景福缘石1= Resources.LoadAll<Sprite>("Sprite/天外天/8")[12];
		八景福缘石2= Resources.LoadAll<Sprite>("Sprite/天外天/8")[13];
		八景福缘石3= Resources.LoadAll<Sprite>("Sprite/天外天/8")[14];
		八景福缘石4= Resources.LoadAll<Sprite>("Sprite/天外天/8")[15];
		
		玉虚福缘石1= Resources.LoadAll<Sprite>("Sprite/天外天/11")[0];
		玉虚福缘石2= Resources.LoadAll<Sprite>("Sprite/天外天/11")[1];
		玉虚福缘石3= Resources.LoadAll<Sprite>("Sprite/天外天/11")[2];
		玉虚福缘石4= Resources.LoadAll<Sprite>("Sprite/天外天/11")[3];
		
		碧游福缘石1= Resources.LoadAll<Sprite>("Sprite/天外天/6")[8];
		碧游福缘石2= Resources.LoadAll<Sprite>("Sprite/天外天/6")[9];
		碧游福缘石3= Resources.LoadAll<Sprite>("Sprite/天外天/6")[10];
		碧游福缘石4= Resources.LoadAll<Sprite>("Sprite/天外天/6")[11];
		
		须弥造化根1= Resources.LoadAll<Sprite>("Sprite/天外天/4")[8];
		须弥造化根2= Resources.LoadAll<Sprite>("Sprite/天外天/4")[9];
		须弥造化根3= Resources.LoadAll<Sprite>("Sprite/天外天/4")[10];
		须弥造化根4= Resources.LoadAll<Sprite>("Sprite/天外天/4")[11];
		
		娲皇造化根1= Resources.LoadAll<Sprite>("Sprite/天外天/2")[8];
		娲皇造化根2= Resources.LoadAll<Sprite>("Sprite/天外天/2")[9];
		娲皇造化根3= Resources.LoadAll<Sprite>("Sprite/天外天/2")[10];
		娲皇造化根4= Resources.LoadAll<Sprite>("Sprite/天外天/2")[11];
		
		八景造化根1= Resources.LoadAll<Sprite>("Sprite/天外天/9")[0];
		八景造化根2= Resources.LoadAll<Sprite>("Sprite/天外天/9")[1];
		八景造化根3= Resources.LoadAll<Sprite>("Sprite/天外天/9")[2];
		八景造化根4= Resources.LoadAll<Sprite>("Sprite/天外天/9")[3];
		
		玉虚造化根1= Resources.LoadAll<Sprite>("Sprite/天外天/11")[4];
		玉虚造化根2= Resources.LoadAll<Sprite>("Sprite/天外天/11")[5];
		玉虚造化根3= Resources.LoadAll<Sprite>("Sprite/天外天/11")[6];
		玉虚造化根4= Resources.LoadAll<Sprite>("Sprite/天外天/11")[7];
		
		碧游造化根1= Resources.LoadAll<Sprite>("Sprite/天外天/6")[12];
		碧游造化根2= Resources.LoadAll<Sprite>("Sprite/天外天/6")[13];
		碧游造化根3= Resources.LoadAll<Sprite>("Sprite/天外天/6")[14];
		碧游造化根4= Resources.LoadAll<Sprite>("Sprite/天外天/6")[15];
		
		须弥真灵种1= Resources.LoadAll<Sprite>("Sprite/天外天/4")[12];
		须弥真灵种2= Resources.LoadAll<Sprite>("Sprite/天外天/4")[13];
		须弥真灵种3= Resources.LoadAll<Sprite>("Sprite/天外天/4")[14];
		须弥真灵种4= Resources.LoadAll<Sprite>("Sprite/天外天/4")[15];
		
		娲皇真灵种1= Resources.LoadAll<Sprite>("Sprite/天外天/2")[12];
		娲皇真灵种2= Resources.LoadAll<Sprite>("Sprite/天外天/2")[13];
		娲皇真灵种3= Resources.LoadAll<Sprite>("Sprite/天外天/2")[14];
		娲皇真灵种4= Resources.LoadAll<Sprite>("Sprite/天外天/2")[15];
		
		八景真灵种1= Resources.LoadAll<Sprite>("Sprite/天外天/9")[4];
		八景真灵种2= Resources.LoadAll<Sprite>("Sprite/天外天/9")[5];
		八景真灵种3= Resources.LoadAll<Sprite>("Sprite/天外天/9")[6];
		八景真灵种4= Resources.LoadAll<Sprite>("Sprite/天外天/9")[7];
		
		玉虚真灵种1= Resources.LoadAll<Sprite>("Sprite/天外天/11")[8];
		玉虚真灵种2= Resources.LoadAll<Sprite>("Sprite/天外天/11")[9];
		玉虚真灵种3= Resources.LoadAll<Sprite>("Sprite/天外天/11")[10];
		玉虚真灵种4= Resources.LoadAll<Sprite>("Sprite/天外天/11")[11];
		
		碧游真灵种1= Resources.LoadAll<Sprite>("Sprite/天外天/7")[0];
		碧游真灵种2= Resources.LoadAll<Sprite>("Sprite/天外天/7")[1];
		碧游真灵种3= Resources.LoadAll<Sprite>("Sprite/天外天/7")[2];
		碧游真灵种4= Resources.LoadAll<Sprite>("Sprite/天外天/7")[3];
		
		须弥转生珠1= Resources.LoadAll<Sprite>("Sprite/天外天/5")[0];
		须弥转生珠2= Resources.LoadAll<Sprite>("Sprite/天外天/5")[1];
		须弥转生珠3= Resources.LoadAll<Sprite>("Sprite/天外天/5")[2];
		须弥转生珠4= Resources.LoadAll<Sprite>("Sprite/天外天/5")[3];
		
		娲皇转生珠1= Resources.LoadAll<Sprite>("Sprite/天外天/12")[0];
		娲皇转生珠2= Resources.LoadAll<Sprite>("Sprite/天外天/12")[1];
		娲皇转生珠3= Resources.LoadAll<Sprite>("Sprite/天外天/12")[2];
		娲皇转生珠4= Resources.LoadAll<Sprite>("Sprite/天外天/12")[3];
		
		八景转生珠1= Resources.LoadAll<Sprite>("Sprite/天外天/9")[8];
		八景转生珠2= Resources.LoadAll<Sprite>("Sprite/天外天/9")[9];
		八景转生珠3= Resources.LoadAll<Sprite>("Sprite/天外天/9")[10];
		八景转生珠4= Resources.LoadAll<Sprite>("Sprite/天外天/9")[11];
		
		玉虚转生珠1= Resources.LoadAll<Sprite>("Sprite/天外天/11")[12];
		玉虚转生珠2= Resources.LoadAll<Sprite>("Sprite/天外天/11")[13];
		玉虚转生珠3= Resources.LoadAll<Sprite>("Sprite/天外天/11")[14];
		玉虚转生珠4= Resources.LoadAll<Sprite>("Sprite/天外天/11")[15];
		
		碧游转生珠1= Resources.LoadAll<Sprite>("Sprite/天外天/7")[4];
		碧游转生珠2= Resources.LoadAll<Sprite>("Sprite/天外天/7")[5];
		碧游转生珠3= Resources.LoadAll<Sprite>("Sprite/天外天/7")[6];
		碧游转生珠4= Resources.LoadAll<Sprite>("Sprite/天外天/7")[7];

		int loadedCount = 0;
		大道背景框蓝= Resources.LoadAll<Sprite>("Sprite/悟道崖/大道背景框")[0];
		大道背景框橙= Resources.LoadAll<Sprite>("Sprite/悟道崖/大道背景框")[1];
		大道背景框红= Resources.LoadAll<Sprite>("Sprite/悟道崖/大道背景框")[2];
		大道背景框彩= Resources.LoadAll<Sprite>("Sprite/悟道崖/大道背景框")[3];

		
		铜钱巷 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[1];
		骰子坊 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[3];
		聚宝斋 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[5];
		千金楼 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[7];
		灵石台 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[1];
		风云阁 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[3];
		万象庄 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[5];
		天机局 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[7];
		玲珑幻境 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[1];
		九幽赌窟 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[3];
		星河赌坊 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[5];
		轮回台 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[7];	
		
		
		铜钱巷亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[0];
		骰子坊亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[2];
		聚宝斋亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[4];
		千金楼亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级1")[6];
		灵石台亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[0];
		风云阁亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[2];
		万象庄亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[4];
		天机局亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级2")[6];
		玲珑幻境亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[0];
		九幽赌窟亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[2];
		星河赌坊亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[4];
		轮回台亮 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/赌坊等级3")[6];
// Sprite/赌坊icon/11_1 —— 1×1 前 16 件
		青竹短匕藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[0];
		凡铁箭簇藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[1];
		苦竹笛藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[2];
		桐木简册藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[3];
		山涧石钵藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[4];
		粗麻灵袋藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[5];
		老藤酒瓢藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[6];
		寒溪卵石藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[7];
		土陶丹瓶藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[8];
		兽皮手札藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[9];
		凝露草藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[10];
		青纹石佩藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[11];
		松风笛藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[12];
		赤铜灵镜藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[13];
		云纹木簪藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[14];
		灵狐尾羽藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_1")[15];

// Sprite/赌坊icon/11_2 —— 1×1 后 10 件
		清泉玉珠藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[0];
		月华草根藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[1];
		流霞石灯藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[2];
		幽泉玉佩藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[3];
		灵犀角藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[4];
		幽溟珠藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[5];
		九幽罗幡藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[6];
		定风珠藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[7];
		二十四颗定海神珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[8];
		鸿蒙珠藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/11_2")[9];
		
		// Sprite/赌坊icon/12 —— 1×2 共 12 件
		灵鹿角屑藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[0];
		引风幡残片藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[1];
		玄铁短戈藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[2];
		聚灵瓦炉藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[3];
		沧澜舟桨藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[4];
		落霞琉璃瓶藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[5];
		玉荷盏藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[6];
		裂风枪藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[7];
		碧游简册藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[8];
		千丝缚仙索藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[9];
		镇水神碑藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[10];
		幽冥轮回简藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/12")[11];

// Sprite/赌坊icon/21 —— 2×1 共 10 件
		玄水玉璧藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[0];
		引星盘残片藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[1];
		青岚幡藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[2];
		吞灵玉蝉藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[3];
		玄岳印藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[4];
		惊雷钺藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[5];
		玄黄玉圭藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[6];
		素色云界旗藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[7];
		离地焰光旗藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[8];
		业火红莲藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/21")[9];
		
		
		// Sprite/赌坊icon/13 —— 1×3 共 8 件
		九叶凝芝藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[0];
		撼山钺藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[1];
		逐日离弓藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[2];
		镇岳神印藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[3];
		落宝金钱藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[4];
		青莲宝色旗藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[5];
		河图洛书藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[6];
		万道之源藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/13")[7];

// Sprite/赌坊icon/31 —— 3×1 共 8 件
		焚天蒲团藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[0];
		伏羲琴藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[1];
		灭世黑莲藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[2];
		诸天庆云藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[3];
		六道轮回盘藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[4];
		轮回核心藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[5];
		无始灵枢藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[6];
		太虚本源藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/31")[7];
		
		
		// Sprite/赌坊icon/2233 —— 2×2 共 10 件（索引 0–9）
		碧霞丹炉藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[0];
		紫纹鼎藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[1];
		聚灵青葫藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[2];
		万载灵根藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[3];
		云荒罗盘藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[4];
		赤霞鼎藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[5];
		焚天玄鼎藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[6];
		碧霞仙钟藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[7];
		混元金斗藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[8];
		天衍盘藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[9];

// Sprite/赌坊icon/2233 —— 3×3 共 6 件（索引 10–15）
		玄天宝鉴藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[10];
		太极图藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[11];
		loadedCount = 100;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		混沌钟藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[12];
		盘古幡藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[13];
		乾坤鼎藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[14];
		天外混沌鼎藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/2233")[15];
		
		// Sprite/赌坊icon/24 —— 2×4 共 6 件（索引 0–5）
		山海图残卷藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[0];
		流虹仙槎藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[1];
		苍澜战鼓藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[2];
		山河社稷图藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[3];
		诛仙四剑藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[4];
		七宝琉璃塔藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/24")[5];

// Sprite/赌坊icon/24 —— 4×2 共 5 件（索引 6–10）
		落星琉璃盏藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/42")[0];
		霜河玉璜藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/42")[1];
		金蛟剪藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/42")[2];
		混沌青莲藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/42")[3];
		开天斧藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/42")[4];
		
		// Sprite/赌坊icon/25 —— 2×5 共 4 件（索引 0–3）
		墨灵古琴藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/25")[0];
		万灵归墟盏藏品       = Resources.LoadAll<Sprite>("Sprite/赌坊icon/25")[1];
		崆峒印藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/25")[2];
		量天尺藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/25")[3];

// Sprite/赌坊icon/25 —— 5×2 共 5 件（索引 4–8）
		灵龟玄甲藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/52")[0];
		逐月弓藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/52")[1];
		灵犀玉藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/52")[2];
		造化玉牒藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/52")[3];

			// ===== 新文件夹 Sprite/赌坊icon/新 —— 新增藏品 =====
			// 1133：0 号不用，1–6 为 3×3，7 为 1×1
			赤霞珠藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[7];
			白玉蒲团藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[1];
			素纱灯罩藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[2];
			青木棋盘藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[3];
			碧水瑶琴藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[4];
			苍澜神鼎藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[5];
			赤霄玉磬藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/1133")[6];

			// Sprite/赌坊icon/新/12 —— 1×2 新增
			翠玉拂尘藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/12")[0];
			幽夜灯藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/12")[1];

			// Sprite/赌坊icon/新/21 —— 2×1 新增
			竹编鱼篓藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/21")[0];
			灰陶酒坛藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/21")[1];
			藤编提篮藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/21")[2];

			// Sprite/赌坊icon/新/13 —— 1×3 新增
			镇魔石碑藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/13")[0];
			山海玉简藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/13")[1];

			// Sprite/赌坊icon/新/31 —— 3×1 新增
			白石镇纸藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/31")[0];
			青玉卦签藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/31")[1];
			碧水砚台藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/31")[2];
			紫纹符牌藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/31")[3];

			// Sprite/赌坊icon/新/22 —— 2×2 新增
			老布背包藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[0];
			玄龟小盾藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[1];
			霜月寒镜藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[2];
			苍龙鳞甲藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[3];
			焚天罗盘藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[4];
			玄冥玉壶藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[5];
			星陨铁藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[6];
			紫云蒲扇藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/22")[7];

			// Sprite/赌坊icon/新/24 —— 2×4 新增
			麻布长卷藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/24")[0];
			竹节令牌藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/24")[1];
			青藤长鞭藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/24")[2];
			寒潭玉尺藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/24")[3];
			玄天战鼓藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/24")[4];

			// Sprite/赌坊icon/新/42 —— 4×2 新增
			粗木长案藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[0];
			石纹屏风藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[1];
			素麻挂毯藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[2];
			青竹长箫藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[3];
			藤纹盾藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[4];
			碧波长绫藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/42")[5];

			// Sprite/赌坊icon/新/25 —— 2×5 新增
			白木长匣藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[0];
			素绢画卷藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[1];
			青藤长索藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[2];
			翠竹令旗藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[3];
			木灵符牌藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[4];
			紫檀长匣藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/25")[5];

			// Sprite/赌坊icon/新/52 —— 5×2 新增
			白麻长幡藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[0];
			青木长戟藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[1];
			藤甲披风藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[2];
			碧海长绸藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[3];
			寒玉长笛藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[4];
			青墟灯藏品           = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[5];
			紫电长鞭藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[6];
			霞光长绫藏品         = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新/52")[7];
				旧麻囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[0];
				粗陶小盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[1];
				旧木药臼杵藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[2];
				石纹牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[3];
				草编蚱笼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[4];
				素麻拭尘巾藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[5];
				苔心石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[6];
				凝露灵芽藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[7];
				青藤缠脉腕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[8];
				青木种藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[9];
				篁风短笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[10];
				山花酿蜜囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[11];
				青鳞片藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[12];
				盘根灵须藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[13];
				寒渊听潮螺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[14];
				清溟珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_1")[15];
				漱月寒石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[0];
				玄水引灵印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[1];
				冰魄粒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[2];
				幽潭青苔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[3];
				碧落涵波粒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[4];
				凝霜珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[5];
				玉髓碎屑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[6];
				冥纹镇魂牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[7];
				幽篆囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[8];
				蚀月萤粉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[9];
		loadedCount = 200;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
				雷髓蕴电节藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[10];
				紫微芯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[11];
				玄昙幽花藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[12];
				劫灰锁魂壶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[13];
				夜灯芯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[14];
				熔星小铃藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_2")[15];
				熔星焚云石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[0];
				烈阳烬藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[1];
				曜金碎屑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[2];
				金乌焚天羽藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[3];
				焚霄珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[4];
				赤霄朱砂藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[5];
				坠日玄金羽藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[6];
				霞绮贝藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[7];
				幻月流尘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[8];
				烟霞映月贝藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[9];
				星墟砂藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[10];
				混沌灵石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[11];
				归墟渡虚尘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[12];
				青竹竿藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[0];
				木柄药铲藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[1];
				粗布束灵带藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[2];
				石纹棍藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[3];
				麻布短绳藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[4];
				木纹量灵尺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[5];
				石短砚藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[6];
				陶制小瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[7];
				粗陶纳露盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[8];
				藤心盾藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[9];
				青叶短笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[10];
				灵草安神囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_1")[11];
				草云席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[0];
				水纹短匕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[1];
				碧玉锁灵簪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[2];
				寒铁剑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[3];
				清心碧笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[4];
				紫藤缚灵鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[5];
				幽光杖藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[6];
				藏雷檀匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[7];
				震岳破云锤藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[8];
				流火矛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[9];
				拂月霞扇藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[10];
				拭心霞光帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/12_2")[11];
				麻长巾藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[0];
				木纹短案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[1];
				石臼碾药槽藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[2];
				陶长瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[3];
				草云长席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[4];
				青藤采霞篮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[5];
				蕴春匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[6];
				镇脉灵牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[7];
				青藤负山筐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[8];
				收露袋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[9];
				养魂木匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[10];
				碧水藏潮匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_1")[11];
				镇心牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[0];
				封雷檀盒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[1];
				雷纹引劫牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[2];
				锁幽牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[3];
				熔阳小匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[4];
				召焰焚霄幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[5];
				织梦帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[6];
				绕月霞带藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[7];
				焚天血魂枪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[8];
				敕令印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[9];
				镇魄血牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/21_2")[10];
				白木牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[0];
				麻布小幡_1x3藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[1];
				粗麻遮天幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[2];
				白石牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[3];
				素麻小卷_1x3藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[4];
				唤鹤青竹笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[5];
				缚妖鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[6];
				绕月青笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[7];
				裂云翠竹笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[8];
				引潮箫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_1")[9];
				量渊寒尺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[0];
				断流碧水尺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[1];
				藏海卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[2];
				破罡紫戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[3];
				镇岳紫雷戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[4];
				斩日戈藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[5];
				裂空金戈藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[6];
				缚仙霞光绫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[7];
				掩月帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[8];
				渡虚混沌梭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/13_2")[9];
				粗木案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[0];
				素麻小巾藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[1];
				白石映心屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[2];
				麻布案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[3];
				青竹云席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[4];
				青玉养灵案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[5];
				青藤席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[6];
				碧波小卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[7];
				碧水凝寒席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[8];
				听潮案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_1")[9];
				锁雷紫屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[0];
				遮月紫云帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[1];
				裂空屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[2];
				藏火小匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[3];
		loadedCount = 300;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
				穿云火金梭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[4];
				渡焰梭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[5];
				笼月霞帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[6];
				招鹤霞光旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/31_2")[7];
				粗布巾藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[13];
				木纹方匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[14];
				石纹镇基砖藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_3")[15];
				陶方瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[0];
				青石小砚藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[1];
				麻布收灵袋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[2];
				木方盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[3];
				粗陶小罐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[4];
				素麻眠云垫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[5];
				采月篮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[6];
				养元草囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[7];
				木灵护道牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[8];
				藤编席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[9];
				听风青席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[10];
				蕴春灵木匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[11];
				凝露盒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[12];
				锁灵青匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[13];
				研灵碧水砚藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[14];
				镇海印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_4")[15];
				照魂水镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[0];
				映月碧波镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[1];
				纳潮壶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[2];
				封幽檀盒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[3];
				敕令雷纹牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[4];
				炼阳鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[5];
				焚虚火炉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[6];
				麻布帐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[7];
				白石小屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[8];
				素麻隐月帐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[9];
				白玉案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[10];
				素纱小帐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[11];
				白木听风屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[12];
				铺云席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[13];
				聚灵青案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[14];
				养神翠竹案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_5")[15];
				听泉席藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[0];
				藏月藤帐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[1];
				潮生碧海屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[2];
				镇渊鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[3];
				映天碧屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[4];
				纳灵寒水案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[5];
				熔霞鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[6];
				烬空火炉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[7];
				照界焚天镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/123_6")[8];
				粗木匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[0];
				素绢小卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[1];
				白石听泉案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[2];
				麻布匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[3];
				白木小卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[4];
				素麻静心案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[5];
				引凤箫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[6];
				缠春藤卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[7];
				写云翠竹卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[8];
				承露案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[9];
				刻月竹卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[10];
				织雨碧波绫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_1")[11];
				漱玉琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[0];
				鸣潮碧琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[1];
				照心寒潭琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[2];
				镇雷琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[3];
				召魂紫旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[4];
				裂云焚空号藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[5];
				坠星烬天旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/24_2")[6];
				白木匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[0];
				麻布小幡_4x2藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[1];
				白石镇海屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[2];
				素麻屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[3];
				粗木小屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[4];
				白麻养灵案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[5];
				缚仙索藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[6];
				聚霞青案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[7];
				缠云翠竹案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[8];
				听月案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[9];
				渡厄青索藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[10];
				织潮碧海绸藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_1")[11];
				凝月绸藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[0];
				流云碧绸藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[1];
				锁魂寒玉绸藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[2];
				封雷屏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[3];
				射月紫弓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[4];
				破阵焚金戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[5];
				坠星焚天弓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/42_2")[6];
				白石案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[0];
				麻布小卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[1];
				素绢记尘卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[2];
				白木卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[3];
				素麻小卷_2x5藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[4];
				白麻含露案藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[5];
				写风卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[6];
				引鹤青琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[7];
				招云翠竹旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[8];
				缠月卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_1")[9];
				养心青琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[0];
				清心碧水琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[1];
				潮生琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[2];
				藏月碧卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[3];
		loadedCount = 400;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
				锁魂寒玉琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[4];
				录劫卷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[5];
				镇幽紫印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[6];
				敕雷紫云印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[7];
				烬天印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[8];
				耀日火旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/25_2")[9];
				白石碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[0];
				素麻小幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[1];
				聚魂白石幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[2];
				白麻碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[3];
				养灵青碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[4];
				缚龙青藤戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[5];
				打神鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[6];
				破云竹戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[7];
				断流碧水戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[8];
				镇海戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_1")[9];
				缚潮寒鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[0];
				驭雷紫云鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[1];
				镇幽幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[2];
				裂日金戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[3];
				烬空焚天幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[4];
				破军戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[5];
				震岳火鞭藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[6];
				缚霞流光绫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新1/52_2")[7];
			// 粉11 - 粉 1x1
			南离火枣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[0];
			戊土玄精藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[1];
			太阳金翎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[2];
			共工玄珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[3];
			厚坤晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[4];
			玄冥晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[5];
			共工珀藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[6];
			九凤衔珠簪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[7];
			雷祖震岳令藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉11")[8];
			// 粉12 - 粉 1x2
			玄穹星晷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[0];
			金阙云箓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[1];
			青华月佩藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[2];
			杳冥晷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[3];
			青琳佩藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[4];
			璇玑霞帔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[5];
			天孙云锦藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[6];
			东华紫敕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉12")[7];
			// 粉21 - 粉 2x1
			紫霄雷泽印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[0];
			玉清紫霞灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[1];
			斗枢盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[2];
			青华月露瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[3];
			西昆玉髓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[4];
			北冥玄鳍藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[5];
			东华紫府符藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[6];
			西昆玄玉壶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉21")[7];
			// 粉13 - 粉 1x3
			北冥鲲鳍甲藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[0];
			雷祖金锤藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[1];
			斗母星灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[2];
			太阴霜绡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[3];
			紫虚牒藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[4];
			玉晨诰藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[5];
			戊土厚德塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[6];
			螭吻砚藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[7];
			斗母璇光盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[8];
			太阴广寒帕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[9];
			太阳扶桑扇藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[10];
			勾陈玄甲胄藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉13")[11];
			// 粉31 - 粉 3x1
			囚牛瑟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[0];
			睚眦锋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[1];
			白泽册藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[2];
			重明鉴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[3];
			毕方翮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[4];
			九凤簪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[5];
			囚牛听琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[6];
			重明照镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[7];
			狻猊烟炉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[8];
			椒图衔环藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[9];
			勾陈镇甲藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[10];
			毕方焚羽藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉31")[11];
			// 粉22 - 粉 2x2
			太乙璋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[0];
			九凤鸣钗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[1];
			陆吾守印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[2];
			英招巡符藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[3];
			帝江空鼓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[4];
			烛龙衔烛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[5];
			蓐收金戈藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[6];
			句芒青令藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[7];
			玄冥寒髓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉22")[8];
			// 粉33 - 粉 3x3
			后土息盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[0];
			天吴水纹袍藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[1];
			九婴焚天瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[2];
			帝江囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[3];
			陆吾镇山玺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[4];
			英招巡天节藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[5];
			帝江混元鼓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[6];
			祝融火旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[7];
			璇光帔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉33")[8];
			// 粉24 - 粉 2x4
			紫垣星珪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[0];
			玉衡月璜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[1];
			丹枢霞璧藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[2];
			碧落云玦藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[3];
			角木剑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[4];
			亢金塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[5];
			氐土印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[6];
			房日镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉24")[7];
			// 粉42 - 粉 4x2
			昆仑玉虚钟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[0];
			蓬莱碧游鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[1];
			方丈瀛洲印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[2];
			心月琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[3];
			尾火旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[4];
			七杀金戈藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[5];
			紫微天钟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[6];
			天梁玉鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉42")[7];
			// 粉25 - 粉 2x5
			破军雷鼓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[0];
			贪狼火铃藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[1];
			文昌玉简藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[2];
			武曲金印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[3];
			巨门玄镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[4];
			虚日珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[5];
			危月佩藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[6];
			牛金锁藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[7];
			十洲三岛图藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[8];
			弱水三千舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉25")[9];
			// 粉52 - 粉 5x2
			若木扶桑灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[0];
			蟠桃瑶池盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[1];
			广寒桂魄琴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[2];
			扶桑金乌杖藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[3];
			太阴玄兔杵藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[4];
			星河鹊桥绫藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[5];
			雷泽华胥鼓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[6];
			解神玉钥藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[7];
			天马星鞍藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[8];
			天寿玄杖藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/粉52")[9];
			// 洪11 - 洪 1x1
			血煞魂珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[0];
			蚀运魔晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[1];
			劫灰灵珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[2];
			煞魂血晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[3];
			冥血魂珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[4];
			戮魂煞晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[5];
			孽煞劫珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[6];
			葬魂冥晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[7];
			焚劫血晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪11")[8];
			// 洪12 - 洪 1x2
			血魂骨幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[0];
			煞骨阴旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[1];
			劫运血锁藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[2];
			镇魂鬼铃藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[3];
			裂命血钉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[4];
			吞灵袋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[5];
			断运刀藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[6];
			蚀魂照骨镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪12")[7];
			// 洪21 - 洪 2x1
			焚城火罐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[0];
			裂海骨叉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[1];
			镇魂血印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[2];
			削运金刀藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[3];
			斩劫魔剑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[4];
			殛劫锤藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[5];
			囚道锁藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[6];
			吞灵血纹袋藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪21")[7];
			// 洪13 - 洪 1x3
			尸山骨塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[0];
			照魂血镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[1];
			血莲宝座藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[2];
			枯骨阴幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[3];
			噬魂血瓮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[4];
			镇魄阴玺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[5];
			断头血斧藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[6];
			裂魂钩藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[7];
			饮血钵藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[8];
			焚尸鉴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[9];
			锁魂寒铁匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[10];
			葬骨灰纹坛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪13")[11];
			// 洪31 - 洪 3x1
			灭运血尺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[0];
			吞劫雷囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[1];
			斩运骨刀藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[2];
			蚀魂黑镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[3];
			镇煞血碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[4];
			囚魂铁笼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[5];
			屠仙骨戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[6];
			戮神枪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[7];
			焚道炉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[8];
			裂天锥藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[9];
			吞月魔纹壶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[10];
			镇劫血纹鼎藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪31")[11];
			// 洪22 - 洪 2x2
			血煞魂棺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[0];
			蚀运魔冕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[1];
			雷罚血台藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[2];
			吞星血瓮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[3];
			镇狱血令藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[4];
			裂命匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[5];
			焚魂杯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[6];
			锁星玄铁匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[7];
			血煞镇魂棺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪22")[8];
			// 洪33 - 洪 3x3
			饮血魔镰藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[0];
			破煞黑伞藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[1];
			断运血幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[2];
			囚天铁笼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[3];
			葬星塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[4];
			摄魄笛藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[5];
			断岳魔纹戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[6];
			焚城赤火罐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[7];
			裂海白骨叉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪33")[8];
			// 洪24 - 洪 2x4
			镇魄幽印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[0];
			吞灵血瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[1];
			斩劫雷刃藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[2];
			殛劫裂锥藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[3];
			囚道天枷藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[4];
			血魂舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[5];
			照心鉴藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[6];
			血河噬魂舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪24")[7];
			// 洪42 - 洪 4x2
			孽镜照魂藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[0];
			血莲法台藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[1];
			万骨枯幡藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[2];
			噬魂血罐藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[3];
			镇魄冥玺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[4];
			断头斧藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[5];
			裂魂钉藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[6];
			饮血魔纹盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪42")[7];
			// 洪25 - 洪 2x5
			饮煞血镰藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[0];
			破煞黑盖藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[1];
			囚天血笼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[2];
			葬星骨塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[3];
			断岳魔戟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[4];
			蚀魂铃藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[5];
			镇魄幽河印藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[6];
			削运金纹刀藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[7];
			斩劫雷文剑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[8];
			殛劫裂岳锤藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪25")[9];
			// 洪52 - 洪 5x2
			吞星骨瓮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[0];
			镇狱血牌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[1];
			裂命血匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[2];
			焚魂血杯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[3];
			锁星寒匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[4];
			屠厄旗藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[5];
			血煞葬魂棺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[6];
			蚀运夺星冕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[7];
			斩劫焚天台藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[8];
			吞星蚀月瓮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/洪52")[9];
			// 荒11 - 荒 1x1
			鸿蒙晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[0];
			混沌珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[1];
			开天髓藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[2];
			造化玉核藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[3];
			轮回命晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[4];
			因果线珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[5];
			鸿蒙未判珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[6];
			混沌未开匣藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[7];
			万界源核晶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒11")[8];
			// 荒12 - 荒 1x2
			终焉锁藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[0];
			起源钥藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[1];
			虚空之眼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[2];
			寂灭之瞳藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[3];
			永恒之灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[4];
			万道归源盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[5];
			诸天寂灭轮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[6];
			纪元葬地碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒12")[7];
			// 荒21 - 荒 2x1
			大道眼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[0];
			虚无门藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[1];
			不朽座藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[2];
			时空尽头藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[3];
			因果裂痕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[4];
			命运星轨藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[5];
			永寂沉眠棺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[6];
			万劫不复塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒21")[7];
			// 荒13 - 荒 1x3
			魔祖心藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[0];
			神皇血藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[1];
			仙帝骨藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[2];
			圣人泪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[3];
			天道之轮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[4];
			大道之碑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[5];
			鸿蒙之树藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[6];
			混沌之卵藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[7];
			开天第一痕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[8];
			辟地第一痕藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[9];
			补天五彩石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[10];
			镇天不朽柱藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒13")[11];
			// 荒31 - 荒 3x1
			道祖影藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[0];
			圣人心藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[1];
			天道锁藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[2];
			寂灭海藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[3];
			诸天葬歌藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[4];
			万界坟场藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[5];
			永恒神座藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[6];
			不朽王座藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[7];
			万界起源井藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[8];
			诸天终焉渊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[9];
			因果轮回剪藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[10];
			命运葬星笔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒31")[11];
			// 荒22 - 荒 2x2
			九幽心藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[0];
			黄泉眼藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[1];
			忘川源藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[2];
			彼岸之舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[3];
			尸山骨王藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[4];
			魔渊之主藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[5];
			血海噬魂源藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[6];
			幽冥不闭门藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[7];
			万劫不朽母藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒22")[8];
			// 荒33 - 荒 3x3
			葬星井藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[0];
			渡厄舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[1];
			噬道剑藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[2];
			万灵归墟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[3];
			星墟葬道藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[4];
			混沌魔莲藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[5];
			诸天葬星塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[6];
			万界归墟图藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[7];
			永恒寂灭灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒33")[8];
			// 荒24 - 荒 2x4
			时之沙藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[0];
			空之尺藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[1];
			星穹罗盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[2];
			月魄银镜藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[3];
			日精金轮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[4];
			雷池灭世壶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[5];
			风眼吞天囊藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[6];
			雨师泣血瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒24")[7];
			// 荒42 - 荒 4x2
			三生石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[0];
			彼岸花藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[1];
			孟婆汤藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[2];
			忘川水盂藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[3];
			黄泉引灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[4];
			奈何桥石藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[5];
			轮回生死簿藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[6];
			因果命运线藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒42")[7];
			// 荒25 - 荒 2x5
			阴阳轮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[0];
			五行轮藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[1];
			六道盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[2];
			八卦玄图藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[3];
			九宫星盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[4];
			周天星盘藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[5];
			河洛玉书藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[6];
			七星命灯盏藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[7];
			混元一气珠藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[8];
			鸿蒙紫气瓶藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒25")[9];
			// 荒52 - 荒 5x2
			望乡台藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[0];
			黄泉路藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[1];
			三途灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[2];
			血海沉舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[3];
			尸山白骨藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[4];
			幽冥渡口藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[5];
			忘川渡口藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[6];
			冥河渡魂舟藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[7];
			白骨葬星塔藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[8];
			九幽引魂灯藏品 = Resources.LoadAll<Sprite>("Sprite/赌坊icon/新2/荒52")[9];

			灰标签=Resources.Load<Sprite>("Sprite/仙女殿/灰标签");
		红标签=Resources.Load<Sprite>("Sprite/仙女殿/红标签");

		
		仙子列表背景框=Resources.Load<Sprite>("Sprite/仙女殿新/仙女名录行_常态_345x103");
		仙子列表背景框亮=Resources.Load<Sprite>("Sprite/仙女殿新/仙女名录行_选中_345x103");
		好感加成达成=Resources.Load<Sprite>("Sprite/仙女殿新/好感加成_达成_577x41");
		好感加成未达成=Resources.Load<Sprite>("Sprite/仙女殿新/好感加成_未达成_577x41");
		上一页常态=Resources.Load<Sprite>("Sprite/仙女殿新/上一页_常态_51x42");
		上一页禁用=Resources.Load<Sprite>("Sprite/仙女殿新/赠送上一页_禁用_51x42");
		下一页常态=Resources.Load<Sprite>("Sprite/仙女殿新/下一页_常态_51x42");
		下一页禁用=Resources.Load<Sprite>("Sprite/仙女殿新/下一页_禁用_51x42");
		喜好灵植框缓存 = null;
		赠礼灵植框缓存 = null;

		铲除 = Resources.Load<Sprite>("Sprite/灵植icon/铲除");
		灵植背包格子空 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/空");
		灵植背包格子白 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/白");
		灵植背包格子绿 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/绿");
		灵植背包格子蓝 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/蓝");
		灵植背包格子紫 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/紫");
		灵植背包格子橙 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/橙");
		灵植背包格子粉 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/粉");
		灵植背包格子红 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/红");
		灵植背包格子彩 = Resources.Load<Sprite>("Sprite/灵植icon/背包格子/彩");
		提速肥料白 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[0];
		提速肥料绿 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[1];
		提速肥料蓝 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[2];
		提速肥料紫 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[3];
		提速肥料橙 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[4];
		提速肥料粉 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[5];
		提速肥料红 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[6];
		提速肥料彩 = Resources.LoadAll<Sprite>("Sprite/肥料icon/提速")[7];
		增产肥料白 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[0];
		增产肥料绿 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[1];
		增产肥料蓝 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[2];
		增产肥料紫 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[3];
		增产肥料橙 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[4];
		增产肥料粉 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[5];
		增产肥料红 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[6];
		增产肥料彩 = Resources.LoadAll<Sprite>("Sprite/肥料icon/增产")[7];
		延时肥料白 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[0];
		延时肥料绿 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[1];
		延时肥料蓝 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[2];
		延时肥料紫 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[3];
		延时肥料橙 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[4];
		延时肥料粉 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[5];
		延时肥料红 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[6];
		延时肥料彩 = Resources.LoadAll<Sprite>("Sprite/肥料icon/延时")[7];
		异化肥料白 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[0];
		异化肥料绿 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[1];
		异化肥料蓝 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[2];
		异化肥料紫 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[3];
		异化肥料橙 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[4];
		异化肥料粉 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[5];
		异化肥料红 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[6];
		异化肥料彩 = Resources.LoadAll<Sprite>("Sprite/肥料icon/异化")[7];
		作物品质背景框白 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/白");
		作物品质背景框绿 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/绿");
		作物品质背景框蓝 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/蓝");
		作物品质背景框紫 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/紫");
		作物品质背景框橙 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/橙");
		作物品质背景框粉 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/粉");
		作物品质背景框红 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/红");
		作物品质背景框彩 = Resources.Load<Sprite>("Sprite/灵植icon/作物品质框/彩");
		成熟icon = Resources.Load<Sprite>("Sprite/灵植icon/成熟");
		播种 = Resources.Load<Sprite>("Sprite/灵植icon/播种");
		土地默认 = Resources.Load<Sprite>("Sprite/灵植园新/土地/01_普通土地");
		黑土地 = Resources.Load<Sprite>("Sprite/灵植园新/土地/02_黑土地");
		紫土地 = Resources.Load<Sprite>("Sprite/灵植园新/土地/03_紫土地");
		金土地 = Resources.Load<Sprite>("Sprite/灵植园新/土地/04_金土地");
		红土地 = Resources.Load<Sprite>("Sprite/灵植园新/土地/05_红土地");
		土地默认亮 = Resources.Load<Sprite>("Sprite/灵植icon/土地选中/普通土地_选中");
		黑土地亮 = Resources.Load<Sprite>("Sprite/灵植icon/土地选中/黑土地_选中");
		紫土地亮 = Resources.Load<Sprite>("Sprite/灵植icon/土地选中/紫土地_选中");
		金土地亮 = Resources.Load<Sprite>("Sprite/灵植icon/土地选中/金土地_选中");
		红土地亮 = Resources.Load<Sprite>("Sprite/灵植icon/土地选中/红土地_选中");
		土地禁用 = Resources.Load<Sprite>("Sprite/灵植园新/土地/10_锁定底色");
		紫云英幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[0];
		紫云英成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[1];
		紫云英成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[2];
		紫云英变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[3];
		紫云英种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[0];
		紫云英收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[4];
		紫云英变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[8];
		曜日葵幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[4];
		曜日葵成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[5];
		loadedCount = 500;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		曜日葵成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[6];
		曜日葵变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[7];
		曜日葵种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[1];
		曜日葵收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[5];
		曜日葵变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[9];
		幻音铃幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[8];
		幻音铃成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[9];
		幻音铃成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[10];
		幻音铃变异 = Resources.Load<Sprite>("Sprite/灵植icon/image");
		幻音铃种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[2];
		幻音铃收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[6];
		幻音铃变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[10];
		幻紫玫幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[12];
		幻紫玫成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[13];
		幻紫玫成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[14];
		幻紫玫变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/1")[15];
		幻紫玫种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[3];
		幻紫玫收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[7];
		幻紫玫变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子1")[11];
		九幽紫幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[0];
		九幽紫成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[1];
		九幽紫成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[2];
		九幽紫变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[3];
		九幽紫种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[0];
		九幽紫收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[4];
		九幽紫变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[8];
		赤焰百合幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[4];
		赤焰百合成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[5];
		赤焰百合成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[6];
		赤焰百合变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[7];
		赤焰百合种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[1];
		赤焰百合收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[5];
		赤焰百合变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[9];
		碧海螺幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[8];
		碧海螺成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[9];
		碧海螺成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[10];
		碧海螺变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[11];
		碧海螺种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[2];
		碧海螺收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[6];
		碧海螺变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[10];
		粉面佛莲幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[12];
		粉面佛莲成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[13];
		粉面佛莲成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[14];
		粉面佛莲变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/2")[15];
		粉面佛莲种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[3];
		粉面佛莲收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[7];
		粉面佛莲变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子2")[11];
		紫幽草幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[8];
		紫幽草成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[9];
		紫幽草成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[10];
		紫幽草变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[11];
		紫幽草种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[2];
		紫幽草收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[6];
		紫幽草变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[10];
		三生花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[12];
		三生花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[13];
		三生花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[14];
		三生花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/3")[15];
		三生花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[3];
		三生花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[7];
		三生花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子3")[11];
		向阳花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[0];
		向阳花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[1];
		向阳花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[2];
		向阳花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[3];
		向阳花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[0];
		向阳花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[4];
		向阳花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[8];
		白玉玲幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[8];
		白玉玲成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[9];
		白玉玲成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[10];
		白玉玲变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[11];
		白玉玲种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[2];
		白玉玲收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[6];
		白玉玲变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[10];
		赤阳花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[12];
		赤阳花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[13];
		赤阳花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[14];
		赤阳花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/4")[15];
		赤阳花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[3];
		赤阳花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[7];
		赤阳花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子4")[11];
		寒星兰幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[0];
		寒星兰成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[1];
		寒星兰成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[2];
		寒星兰变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[3];
		寒星兰种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[0];
		寒星兰收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[4];
		寒星兰变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[8];
		赤霞花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[4];
		赤霞花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[5];
		赤霞花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[6];
		赤霞花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[7];
		赤霞花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[1];
		赤霞花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[5];
		赤霞花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[9];
		惊雷子幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[8];
		惊雷子成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[9];
		惊雷子成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[10];
		惊雷子变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[11];
		loadedCount = 600;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		惊雷子种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[2];
		惊雷子收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[6];
		惊雷子变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[10];
		幽兰铃幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[12];
		幽兰铃成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[13];
		幽兰铃成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[14];
		幽兰铃变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/5")[15];
		幽兰铃种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[3];
		幽兰铃收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[7];
		幽兰铃变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子5")[11];
		空谷幽兰幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[0];
		空谷幽兰成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[1];
		空谷幽兰成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[2];
		空谷幽兰变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[3];
		空谷幽兰种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[0];
		空谷幽兰收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[4];
		空谷幽兰变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[8];
		醉仙球幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[4];
		醉仙球成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[5];
		醉仙球成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[6];
		醉仙球变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[7];
		醉仙球种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[1];
		醉仙球收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[5];
		醉仙球变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[9];
		醉仙菌幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[8];
		醉仙菌成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[9];
		醉仙菌成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[10];
		醉仙菌变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[11];
		醉仙菌种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[2];
		醉仙菌收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[6];
		醉仙菌变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[10];
		太素花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[12];
		太素花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[13];
		太素花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[14];
		太素花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/6")[15];
		太素花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[3];
		太素花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[7];
		太素花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子6")[11];
		灵犀铃幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[0];
		灵犀铃成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[1];
		灵犀铃成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[2];
		灵犀铃变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[3];
		灵犀铃种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[0];
		灵犀铃收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[4];
		灵犀铃变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[8];
		血菩提幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[4];
		血菩提成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[5];
		血菩提成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[6];
		血菩提变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[7];
		血菩提种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[1];
		血菩提收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[5];
		血菩提变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[9];
		紫晶铃幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[8];
		紫晶铃成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[9];
		紫晶铃成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[10];
		紫晶铃变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[11];
		紫晶铃种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[2];
		紫晶铃收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[6];
		紫晶铃变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[10];
		招财草幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[12];
		招财草成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[13];
		招财草成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[14];
		招财草变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/7")[15];
		招财草种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[3];
		招财草收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[7];
		招财草变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子7")[11];
		粉霞仙幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[0];
		粉霞仙成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[1];
		粉霞仙成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[2];
		粉霞仙变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[3];
		粉霞仙种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[0];
		粉霞仙收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[4];
		粉霞仙变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[8];
		黄龙掌幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[4];
		黄龙掌成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[5];
		黄龙掌成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[6];
		黄龙掌变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[7];
		黄龙掌种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[1];
		黄龙掌收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[5];
		黄龙掌变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[9];
		玄冰魄幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[8];
		玄冰魄成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[9];
		玄冰魄成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[10];
		玄冰魄变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[11];
		玄冰魄种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[2];
		玄冰魄收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[6];
		玄冰魄变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[10];
		修罗花幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[12];
		修罗花成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[13];
		修罗花成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[14];
		修罗花变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/8")[15];
		修罗花种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[3];
		修罗花收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[7];
		修罗花变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子8")[11];
		金乌葵幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[0];
		金乌葵成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[1];
		金乌葵成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[2];
		金乌葵变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[3];
		金乌葵种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[0];
		金乌葵收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[4];
		loadedCount = 700;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		金乌葵变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[8];
		幻樱木幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[4];
		幻樱木成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[5];
		幻樱木成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[6];
		幻樱木变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[7];
		幻樱木种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[1];
		幻樱木收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[5];
		幻樱木变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[9];
		白玉莲幼苗 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[8];
		白玉莲成长 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[9];
		白玉莲成熟 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[10];
		白玉莲变异 = Resources.LoadAll<Sprite>("Sprite/灵植icon/9")[11];
		白玉莲种子 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[2];
		白玉莲收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[6];
		白玉莲变异收获 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子9")[10];
		仙子icon1 = Resources.Load<Sprite>("Sprite/仙子icon/1");
		仙子icon2 = Resources.Load<Sprite>("Sprite/仙子icon/2");
		仙子icon3 = Resources.Load<Sprite>("Sprite/仙子icon/3");
		仙子icon4 = Resources.Load<Sprite>("Sprite/仙子icon/4");
		仙子icon5 = Resources.Load<Sprite>("Sprite/仙子icon/5");
		仙子icon6 = Resources.Load<Sprite>("Sprite/仙子icon/6");
		仙子icon7 = Resources.Load<Sprite>("Sprite/仙子icon/7");
		仙子icon8 = Resources.Load<Sprite>("Sprite/仙子icon/8");
		仙子icon9 = Resources.Load<Sprite>("Sprite/仙子icon/9");
		仙子icon10 = Resources.Load<Sprite>("Sprite/仙子icon/10");
		仙子icon11 = Resources.Load<Sprite>("Sprite/仙子icon/11");
		仙子icon12 = Resources.Load<Sprite>("Sprite/仙子icon/12");
		仙子icon13 = Resources.Load<Sprite>("Sprite/仙子icon/13");
		仙子icon14 = Resources.Load<Sprite>("Sprite/仙子icon/14");
		仙子头像1 = Resources.Load<Sprite>("Sprite/仙子头像/1");
		仙子头像2 = Resources.Load<Sprite>("Sprite/仙子头像/2");
		仙子头像3 = Resources.Load<Sprite>("Sprite/仙子头像/3");
		仙子头像4 = Resources.Load<Sprite>("Sprite/仙子头像/4");
		仙子头像5 = Resources.Load<Sprite>("Sprite/仙子头像/5");
		仙子头像6 = Resources.Load<Sprite>("Sprite/仙子头像/6");
		仙子头像7 = Resources.Load<Sprite>("Sprite/仙子头像/7");
		仙子头像8 = Resources.Load<Sprite>("Sprite/仙子头像/8");
		仙子头像9 = Resources.Load<Sprite>("Sprite/仙子头像/9");
		仙子头像10 = Resources.Load<Sprite>("Sprite/仙子头像/10");
		仙子头像11 = Resources.Load<Sprite>("Sprite/仙子头像/11");
		仙子头像12 = Resources.Load<Sprite>("Sprite/仙子头像/12");
		仙子头像13 = Resources.Load<Sprite>("Sprite/仙子头像/13");
		仙子头像14 = Resources.Load<Sprite>("Sprite/仙子头像/14");
		火1 = Resources.Load<Sprite>("Sprite/灵兽icon/火1");
		火2 = Resources.Load<Sprite>("Sprite/灵兽icon/火2");
		火3 = Resources.Load<Sprite>("Sprite/灵兽icon/火3");
		火4 = Resources.Load<Sprite>("Sprite/灵兽icon/火4");
		火5 = Resources.Load<Sprite>("Sprite/灵兽icon/火5");
		火6 = Resources.Load<Sprite>("Sprite/灵兽icon/火6");
		火7 = Resources.Load<Sprite>("Sprite/灵兽icon/火7");
		火8 = Resources.Load<Sprite>("Sprite/灵兽icon/火8");
		冰1 = Resources.Load<Sprite>("Sprite/灵兽icon/冰1");
		冰2 = Resources.Load<Sprite>("Sprite/灵兽icon/冰2");
		冰3 = Resources.Load<Sprite>("Sprite/灵兽icon/冰3");
		冰4 = Resources.Load<Sprite>("Sprite/灵兽icon/冰4");
		冰5 = Resources.Load<Sprite>("Sprite/灵兽icon/冰5");
		冰6 = Resources.Load<Sprite>("Sprite/灵兽icon/冰6");
		冰7 = Resources.Load<Sprite>("Sprite/灵兽icon/冰7");
		冰8 = Resources.Load<Sprite>("Sprite/灵兽icon/冰8");
		物1 = Resources.Load<Sprite>("Sprite/灵兽icon/物1");
		物2 = Resources.Load<Sprite>("Sprite/灵兽icon/物2");
		物3 = Resources.Load<Sprite>("Sprite/灵兽icon/物3");
		物4 = Resources.Load<Sprite>("Sprite/灵兽icon/物4");
		物5 = Resources.Load<Sprite>("Sprite/灵兽icon/物5");
		物6 = Resources.Load<Sprite>("Sprite/灵兽icon/物6");
		物7 = Resources.Load<Sprite>("Sprite/灵兽icon/物7");
		物8 = Resources.Load<Sprite>("Sprite/灵兽icon/物8");
		暗1 = Resources.Load<Sprite>("Sprite/灵兽icon/暗1");
		暗2 = Resources.Load<Sprite>("Sprite/灵兽icon/暗2");
		暗3 = Resources.Load<Sprite>("Sprite/灵兽icon/暗3");
		暗4 = Resources.Load<Sprite>("Sprite/灵兽icon/暗4");
		暗5 = Resources.Load<Sprite>("Sprite/灵兽icon/暗5");
		暗6 = Resources.Load<Sprite>("Sprite/灵兽icon/暗6");
		暗7 = Resources.Load<Sprite>("Sprite/灵兽icon/暗7");
		暗8 = Resources.Load<Sprite>("Sprite/灵兽icon/暗8");
		电1 = Resources.Load<Sprite>("Sprite/灵兽icon/电1");
		电2 = Resources.Load<Sprite>("Sprite/灵兽icon/电2");
		电3 = Resources.Load<Sprite>("Sprite/灵兽icon/电3");
		电4 = Resources.Load<Sprite>("Sprite/灵兽icon/电4");
		电5 = Resources.Load<Sprite>("Sprite/灵兽icon/电5");
		电6 = Resources.Load<Sprite>("Sprite/灵兽icon/电6");
		电7 = Resources.Load<Sprite>("Sprite/灵兽icon/电7");
		电8 = Resources.Load<Sprite>("Sprite/灵兽icon/电8");
		公 = Resources.Load<Sprite>("Sprite/灵兽icon/公");
		母 = Resources.Load<Sprite>("Sprite/灵兽icon/母");
		星星 = Resources.Load<Sprite>("Sprite/星级icon/星星");
		月亮 = Resources.Load<Sprite>("Sprite/星级icon/月亮");
		太阳 = Resources.Load<Sprite>("Sprite/星级icon/太阳");
		钻石 = Resources.Load<Sprite>("Sprite/星级icon/钻石");
		轮回石 = Get道具2Sprite(7);
		血晶 = Get道具2Sprite(8);
		材料SpriteCache[法器材料Type.铁] = Load阶数Sprites("Sprite/法器材料/铁");
		材料SpriteCache[法器材料Type.石] = Load阶数Sprites("Sprite/法器材料/石");
		材料SpriteCache[法器材料Type.羽] = Load阶数Sprites("Sprite/法器材料/羽");
		材料SpriteCache[法器材料Type.砂] = Load阶数Sprites("Sprite/法器材料/砂");
		玄铁 = Get道具2Sprite(5);
		矿石 = Get道具2Sprite(4);
		玉髓 = Get道具2Sprite(6);
		建筑item暗 = Resources.Load<Sprite>("Sprite/领主府/建筑item暗");
		建筑item亮 = Resources.Load<Sprite>("Sprite/领主府/建筑item亮");
		领主府建筑item暗 = Resources.Load<Sprite>("Sprite/领主府新/0199_建筑选项_常态_369x156");
		领主府建筑item亮 = Resources.Load<Sprite>("Sprite/领主府新/0204_建筑选项_选中_389x176");
		领主府建筑底图 = Resources.Load<Sprite>("Sprite/领主府新/027a_建筑底图_1890x983");
		领主府建筑选项常态 = Resources.Load<Sprite>("Sprite/领主府新/030_建筑选项_常态_341x115");
		领主府建筑选项选中 = Resources.Load<Sprite>("Sprite/领主府新/033_建筑选项_选中_361x135");
		领主府升级表聚贤阁 = Resources.Load<Sprite>("Sprite/领主府新/042_升级表_聚贤阁_1391x289");
		领主府升级表领主府 = Resources.Load<Sprite>("Sprite/领主府新/146_升级表_领主府_1391x289");
		领主府升级表灵植园 = Resources.Load<Sprite>("Sprite/领主府新/153_升级表_灵植园_1391x289");
			领主府升级表单行产出 = Resources.Load<Sprite>("Sprite/领主府新/154_升级表_单行产出_1391x153");
			领主府升级表双行 = Resources.Load<Sprite>("Sprite/领主府新/155_升级表_双行_1391x214");
		领主府按钮金色224 = Resources.Load<Sprite>("Sprite/领主府新/046_按钮_金色_224x64");
		领主府按钮金色199 = Resources.Load<Sprite>("Sprite/领主府新/150_按钮_金色_199x64");
		领主府材料矿石 = Resources.Load<Sprite>("Sprite/领主府新/043_材料_矿石_43x38");
		领主府材料玄铁 = Resources.Load<Sprite>("Sprite/领主府新/044_材料_玄铁_41x39");
		领主府材料玉髓 = Resources.Load<Sprite>("Sprite/领主府新/045_材料_玉髓_41x38");
		领主府材料灵石 = Resources.Load<Sprite>("Sprite/领主府新/147_材料_灵石_39x41");
		领主府等级印底 = Resources.Load<Sprite>("Sprite/领主府新/041_建筑等级印底_81x38");
			领主府建筑缩略图.Clear();
			领主府建筑缩略图[建筑Type.领主府] = Resources.Load<Sprite>("Sprite/领主府新/031_缩略图_领主府_161x95");
			领主府建筑缩略图[建筑Type.炼器室] = Resources.Load<Sprite>("Sprite/领主府新/032_缩略图_炼器室_164x112");
			领主府建筑缩略图[建筑Type.聚贤阁] = Resources.Load<Sprite>("Sprite/领主府新/034_缩略图_聚贤阁_154x118");
			领主府建筑缩略图[建筑Type.坊市] = Resources.Load<Sprite>("Sprite/领主府新/035_缩略图_坊市_164x93");
			领主府建筑缩略图[建筑Type.灵兽坊] = Resources.Load<Sprite>("Sprite/领主府新/036_缩略图_灵兽坊_161x97");
			领主府建筑缩略图[建筑Type.仙女阁] = Resources.Load<Sprite>("Sprite/领主府新/037_缩略图_仙女殿_164x82");
			领主府建筑缩略图[建筑Type.灵植园] = Resources.Load<Sprite>("Sprite/领主府新/038_缩略图_灵植园_164x95");
			领主府建筑大图.Clear();
			领主府建筑大图[建筑Type.聚贤阁] = Resources.Load<Sprite>("Sprite/领主府新/039_建筑_聚贤阁_455x331");
			领主府建筑大图[建筑Type.炼器室] = Resources.Load<Sprite>("Sprite/领主府新/132_建筑_炼器室_587x384");
			领主府建筑大图[建筑Type.坊市] = Resources.Load<Sprite>("Sprite/领主府新/134_建筑_坊市_587x312");
			领主府建筑大图[建筑Type.灵兽坊] = Resources.Load<Sprite>("Sprite/领主府新/138_建筑_灵兽坊_584x329");
			领主府建筑大图[建筑Type.仙女阁] = Resources.Load<Sprite>("Sprite/领主府新/140_建筑_仙女殿_588x273");
			领主府建筑大图[建筑Type.领主府] = Resources.Load<Sprite>("Sprite/领主府新/144_建筑_领主府_555x308");
			领主府建筑大图[建筑Type.灵植园] = Resources.Load<Sprite>("Sprite/领主府新/151_建筑_灵植园_555x298");
		坊市按钮底金色 = Resources.Load<Sprite>("Sprite/坊市新/0572_按钮底_金色_172x51");
		坊市按钮底禁用 = Resources.Load<Sprite>("Sprite/坊市新/0549_按钮底_禁用_164x43");
		loadedCount = 800;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		道场矿场 = Resources.Load<Sprite>("Sprite/道场/矿场");
		道场玄铁洞 = Resources.Load<Sprite>("Sprite/道场/玄铁洞");
		道场聚贤阁 = Resources.Load<Sprite>("Sprite/道场/聚贤阁");
		道场仙女阁 = Resources.Load<Sprite>("Sprite/道场/仙女阁");
		道场灵兽坊 = Resources.Load<Sprite>("Sprite/道场/灵兽坊");
		道场灵植园 = Resources.Load<Sprite>("Sprite/道场/灵植园");
		道场功德碑 = Resources.Load<Sprite>("Sprite/道场/功德碑");
		道场地脉 = Resources.Load<Sprite>("Sprite/道场/地脉");
		道场领主府 = Resources.Load<Sprite>("Sprite/道场/领主府");
		道场炼丹室 = Resources.Load<Sprite>("Sprite/道场/炼丹室");
		道场炼器室 = Resources.Load<Sprite>("Sprite/道场/炼器室");
		道场坊市 = Resources.Load<Sprite>("Sprite/道场/坊市");
		红按钮 = Resources.Load<Sprite>("Sprite/按钮/红按钮");
		黑按钮 = Resources.Load<Sprite>("Sprite/按钮/黑按钮");
		toggle亮 = Resources.Load<Sprite>("Sprite/按钮/toggle亮");
		toggle暗 = Resources.Load<Sprite>("Sprite/按钮/toggle暗");
		供奉特性标签彩 = Resources.Load<Sprite>("Sprite/领主府新/0017_技能底框_彩色_88x31");
		供奉特性标签红 = Resources.Load<Sprite>("Sprite/领主府新/0044_技能底框_红色_88x31");
		供奉特性标签粉 = Resources.Load<Sprite>("Sprite/领主府/供奉特性标签/标签粉");
		供奉特性标签橙 = Resources.Load<Sprite>("Sprite/领主府新/0015_技能底框_橙色_88x31");
		供奉特性标签紫 = Resources.Load<Sprite>("Sprite/领主府/供奉特性标签/标签紫");
		供奉特性标签蓝 = Resources.Load<Sprite>("Sprite/领主府新/0040_技能底框_蓝色_88x31");
		供奉特性标签绿 = Resources.Load<Sprite>("Sprite/领主府/供奉特性标签/标签绿");
		供奉特性标签白 = Resources.Load<Sprite>("Sprite/领主府新/0042_技能底框_白色_88x31");
		供奉品质标签彩 = Resources.Load<Sprite>("Sprite/领主府新/0013_品质标签_52x29");
		供奉品质标签红 = Resources.Load<Sprite>("Sprite/领主府新/0013_品质标签_52x29");
		供奉品质标签粉 = Resources.Load<Sprite>("Sprite/领主府/供奉品质标签/标签粉");
		供奉品质标签橙 = Resources.Load<Sprite>("Sprite/领主府新/0013_品质标签_52x29");
		供奉品质标签紫 = Resources.Load<Sprite>("Sprite/领主府/供奉品质标签/标签紫");
		供奉品质标签蓝 = Resources.Load<Sprite>("Sprite/领主府新/0013_品质标签_52x29");
		供奉品质标签绿 = Resources.Load<Sprite>("Sprite/领主府/供奉品质标签/标签绿");
		供奉品质标签白 = Resources.Load<Sprite>("Sprite/领主府新/0013_品质标签_52x29");
		矿 = Resources.Load<Sprite>("Sprite/领主府/数值icon/矿");
		丹 = Resources.Load<Sprite>("Sprite/领主府/数值icon/丹");
		器 = Resources.Load<Sprite>("Sprite/领主府/数值icon/器");
		德 = Resources.Load<Sprite>("Sprite/领主府/数值icon/德");
		玉 = Resources.Load<Sprite>("Sprite/领主府/数值icon/玉");
		贤 = Resources.Load<Sprite>("Sprite/领主府/数值icon/贤");
		铁 = Resources.Load<Sprite>("Sprite/领主府/数值icon/铁");
		坊 = Resources.Load<Sprite>("Sprite/领主府/数值icon/坊");
		仙 = Resources.Load<Sprite>("Sprite/领主府/数值icon/仙");
		兽 = Resources.Load<Sprite>("Sprite/领主府/数值icon/兽");
		女供奉1 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/1");
		女供奉2 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/2");
		女供奉3 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/3");
		女供奉4 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/4");
		女供奉5 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/5");
		女供奉6 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/6");
		女供奉7 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/7");
		女供奉8 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/8");
		女供奉9 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/9");
		女供奉10 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/10");
		女供奉11 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/11");
		女供奉12 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/12");
		女供奉13 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/13");
		女供奉14 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/14");
		女供奉15 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/15");
		女供奉16 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/16");
		女供奉17 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/17");
		女供奉18 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/18");
		女供奉19 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/19");
		女供奉20 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/20");
		女供奉21 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/21");
		女供奉22 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/22");
		女供奉23 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/23");
		女供奉24 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/24");
		女供奉25 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/25");
		女供奉26 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/26");
		女供奉27 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/27");
		女供奉28 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/28");
		女供奉29 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/29");
		女供奉30 = Resources.Load<Sprite>("Sprite/RenWu/供奉/女/30");
		Dictionary<string, Sprite[]> 已载入符文图集 = new Dictionary<string, Sprite[]>();
		foreach (var kv in 符文图集索引)
		{
			if (!已载入符文图集.TryGetValue(kv.Value.图名, out Sprite[] 图集))
			{
				图集 = Load阶数Sprites("Sprite/符文/" + kv.Value.图名);
				已载入符文图集[kv.Value.图名] = 图集;
			}
			符文SpriteCache[kv.Key] = 取品质子图(图集, kv.Value.起点);
		}
		编队界面英雄背景框白 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/白");
		编队界面英雄背景框绿 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/绿");
		编队界面英雄背景框蓝 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/蓝");
		编队界面英雄背景框紫 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/紫");
		编队界面英雄背景框橙 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/橙");
		编队界面英雄背景框粉 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/粉");
		编队界面英雄背景框红 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/红");
		编队界面英雄背景框彩 = Resources.Load<Sprite>("Sprite/编队界面英雄背景框/彩");
		装备背景框 = Resources.Load<Sprite>("Sprite/技能树图标/装备背景框");
		标签亮 = Resources.Load<Sprite>("Sprite/技能树图标/标签亮");
		标签暗 = Resources.Load<Sprite>("Sprite/技能树图标/标签暗");
		英雄背景框白 = Resources.Load<Sprite>("Sprite/英雄背景框/白");
		英雄背景框绿 = Resources.Load<Sprite>("Sprite/英雄背景框/绿");
		英雄背景框蓝 = Resources.Load<Sprite>("Sprite/英雄背景框/蓝");
		英雄背景框紫 = Resources.Load<Sprite>("Sprite/英雄背景框/紫");
		英雄背景框橙 = Resources.Load<Sprite>("Sprite/英雄背景框/橙");
		英雄背景框粉 = Resources.Load<Sprite>("Sprite/英雄背景框/粉");
		英雄背景框红 = Resources.Load<Sprite>("Sprite/英雄背景框/红");
		英雄背景框彩 = Resources.Load<Sprite>("Sprite/英雄背景框/彩");
		圆环暗 = Resources.Load<Sprite>("Sprite/技能树图标/圆环暗");
		圆环亮 = Resources.Load<Sprite>("Sprite/技能树图标/圆环亮");
		英雄伤害 = Resources.Load<Sprite>("Sprite/技能树图标/英雄伤害");
		技能冷却缩减 = Resources.Load<Sprite>("Sprite/技能树图标/技能冷却缩减");
		击退距离 = Resources.Load<Sprite>("Sprite/技能树图标/击退距离");
		loadedCount = 900;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		效果范围 = Resources.Load<Sprite>("Sprite/技能树图标/效果范围");
		瑶池减速效果 = Resources.Load<Sprite>("Sprite/技能树图标/瑶池减速效果");
		瑶池持续时间 = Resources.Load<Sprite>("Sprite/技能树图标/瑶池持续时间");
		龟丞相减速 = Resources.Load<Sprite>("Sprite/技能树图标/龟丞相减速");
		妲己效果 = Resources.Load<Sprite>("Sprite/技能树图标/妲己效果");
		妲己持续时间 = Resources.Load<Sprite>("Sprite/技能树图标/妲己持续时间");
		孙悟空挥棒次数 = Resources.Load<Sprite>("Sprite/技能树图标/孙悟空挥棒次数");
		琼霄控制时长 = Resources.Load<Sprite>("Sprite/技能树图标/琼霄控制时长");
		女娲效果 = Resources.Load<Sprite>("Sprite/技能树图标/女娲效果");
		女娲持续时间 = Resources.Load<Sprite>("Sprite/技能树图标/女娲持续时间");
		元始火种个数 = Resources.Load<Sprite>("Sprite/技能树图标/元始火种个数");
		火种旋转速度 = Resources.Load<Sprite>("Sprite/技能树图标/火种旋转速度");
		元始下场时间 = Resources.Load<Sprite>("Sprite/技能树图标/元始下场时间");
		玄冰风弹道速度减少 = Resources.Load<Sprite>("Sprite/技能树图标/玄冰风弹道速度减少");
		玄冰风每秒增长速度增加 = Resources.Load<Sprite>("Sprite/技能树图标/玄冰风每秒增长速度增加");
		无极天火数量 = Resources.Load<Sprite>("Sprite/技能树图标/无极天火数量");
		混沌开天拳出拳数量增加 = Resources.Load<Sprite>("Sprite/技能树图标/混沌开天拳出拳数量增加");
		神通冷却时间 = Resources.Load<Sprite>("Sprite/技能树图标/神通冷却时间");
		神通伤害1 = Resources.Load<Sprite>("Sprite/技能树图标/神通伤害1");
		神通伤害2 = Resources.Load<Sprite>("Sprite/技能树图标/神通伤害2");
		神通能量 = Resources.Load<Sprite>("Sprite/技能树图标/神通能量");
		被辅助英雄伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄伤害");
		被辅助英雄暴击率 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄暴击率");
		被辅助英雄暴击伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄暴击伤害");
		技能伤害1 = Resources.Load<Sprite>("Sprite/技能树图标/技能伤害1");
		技能伤害2 = Resources.Load<Sprite>("Sprite/技能树图标/技能伤害2");
		射手分裂 = Resources.Load<Sprite>("Sprite/技能树图标/射手分裂");
		射手穿透 = Resources.Load<Sprite>("Sprite/技能树图标/射手穿透");
		物理伤害 = Resources.Load<Sprite>("Sprite/技能树图标/物理伤害");
		雷电伤害 = Resources.Load<Sprite>("Sprite/技能树图标/雷电伤害");
		黑暗伤害 = Resources.Load<Sprite>("Sprite/技能树图标/黑暗伤害");
		火焰伤害 = Resources.Load<Sprite>("Sprite/技能树图标/火焰伤害");
		冰霜伤害 = Resources.Load<Sprite>("Sprite/技能树图标/冰霜伤害");
		火焰灼烧伤害 = Resources.Load<Sprite>("Sprite/技能树图标/火焰灼烧伤害");
		火焰灼烧时间 = Resources.Load<Sprite>("Sprite/技能树图标/火焰灼烧时间");
		火焰灼烧最大层数 = Resources.Load<Sprite>("Sprite/技能树图标/火焰灼烧最大层数");
		冰减速 = Resources.Load<Sprite>("Sprite/技能树图标/冰减速");
		冰概率冰冻 = Resources.Load<Sprite>("Sprite/技能树图标/冰概率冰冻");
		冰冻时间 = Resources.Load<Sprite>("Sprite/技能树图标/冰冻时间");
		冰冻增伤 = Resources.Load<Sprite>("Sprite/技能树图标/冰冻增伤");
		易电状态概率 = Resources.Load<Sprite>("Sprite/技能树图标/易电状态概率");
		易电状态时间 = Resources.Load<Sprite>("Sprite/技能树图标/易电状态时间");
		易电状态伤害 = Resources.Load<Sprite>("Sprite/技能树图标/易电状态伤害");
		黑暗印记储存伤害 = Resources.Load<Sprite>("Sprite/技能树图标/黑暗印记储存伤害");
		黑暗印记减少引爆层数 = Resources.Load<Sprite>("Sprite/技能树图标/黑暗印记减少引爆层数");
		黑暗印记增加引爆层数 = Resources.Load<Sprite>("Sprite/技能树图标/黑暗印记增加引爆层数");
		物理碎甲怪物百分比 = Resources.Load<Sprite>("Sprite/技能树图标/物理碎甲怪物百分比");
		物理碎甲领主攻击百分比 = Resources.Load<Sprite>("Sprite/技能树图标/物理碎甲领主攻击百分比");
		物理无抗性加伤害 = Resources.Load<Sprite>("Sprite/技能树图标/物理无抗性加伤害");
		增加所有英雄伤害 = Resources.Load<Sprite>("Sprite/技能树图标/增加所有英雄伤害");
		寻宝速度 = Resources.Load<Sprite>("Sprite/技能树图标/寻宝速度");
		概率紫变橙 = Resources.Load<Sprite>("Sprite/技能树图标/概率紫变橙");
		概率橙变粉 = Resources.Load<Sprite>("Sprite/技能树图标/概率橙变粉");
		概率粉变红 = Resources.Load<Sprite>("Sprite/技能树图标/概率粉变红");
		概率红变彩 = Resources.Load<Sprite>("Sprite/技能树图标/概率红变彩");
		概率提升数量 = Resources.Load<Sprite>("Sprite/技能树图标/概率提升数量");
		暴击率 = Resources.Load<Sprite>("Sprite/技能树图标/暴击率");
		暴击伤害 = Resources.Load<Sprite>("Sprite/技能树图标/暴击伤害");
		普通怪增伤 = Resources.Load<Sprite>("Sprite/技能树图标/普通怪增伤");
		精英怪增伤 = Resources.Load<Sprite>("Sprite/技能树图标/精英怪增伤");
		首领怪增伤 = Resources.Load<Sprite>("Sprite/技能树图标/首领怪增伤");
		石敢当锤子速度 = Resources.Load<Sprite>("Sprite/技能树图标/石敢当锤子速度");
		被辅助英雄普通怪伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄普通怪伤害");
		被辅助英雄精英怪伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄精英怪伤害");
		被辅助英雄首领怪伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄首领怪伤害");
		被辅助元素伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助元素伤害");
		哪吒神通数量 = Resources.Load<Sprite>("Sprite/技能树图标/哪吒神通数量");
		碧霄神通数量 = Resources.Load<Sprite>("Sprite/技能树图标/碧霄神通数量");
		羲和神通数量 = Resources.Load<Sprite>("Sprite/技能树图标/羲和神通数量");
		被辅助英雄技能伤害 = Resources.Load<Sprite>("Sprite/技能树图标/被辅助英雄技能伤害");
		女娲神通效果 = Resources.Load<Sprite>("Sprite/技能树图标/女娲神通效果");
		丹童平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/丹童");
		土地平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/土地");
		河伯平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/河伯");
		瑶池仙女平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/瑶池仙女");
		石敢当平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/石敢当");
		玄女平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/玄女");
		龟丞相平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/龟丞相");
		太白金星平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/太白金星");
		多闻天王平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/多闻天王");
		广目天王平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/广木天王");
		雷震子平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/雷震子");
		月老平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/月老");
		嫦娥平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/嫦娥");
		杨戬平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/杨戬");
		妲己平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/妲己");
		牛魔王平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/牛魔王");
		哪吒平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/哪吒");
		孙悟空平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/孙悟空");
		碧霄平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/碧霄");
		琼霄平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/琼霄");
		羲和平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/羲和");
		常羲平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/常羲");
		后羿平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/后羿");
		云霄平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/云霄");
		女娲平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/女娲");
		老子平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/老子");
		通天平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/通天");
		元始平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/元始");
		鸿钧平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/鸿钧");
		loadedCount = 1000;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		盘古平台 = Resources.Load<Sprite>("Sprite/RenWu/平台/盘古");
		丹童头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/丹童");
		土地头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/土地");
		河伯头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/河伯");
		瑶池仙女头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/瑶池仙女");
		石敢当头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/石敢当");
		玄女头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/玄女");
		龟丞相头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/龟丞相");
		太白金星头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/太白金星");
		多闻天王头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/多闻天王");
		广目天王头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/广木天王");
		雷震子头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/雷震子");
		月老头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/月老");
		嫦娥头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/嫦娥");
		杨戬头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/杨戬");
		妲己头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/妲己");
		牛魔王头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/牛魔王");
		哪吒头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/哪吒");
		孙悟空头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/孙悟空");
		碧霄头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/碧霄");
		琼霄头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/琼霄");
		羲和头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/羲和");
		常羲头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/常羲");
		后羿头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/后羿");
		云霄头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/云霄");
		女娲头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/女娲");
		老子头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/老子");
		通天头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/通天");
		元始头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/元始");
		鸿钧头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/鸿钧");
		盘古头像 = Resources.Load<Sprite>("Sprite/RenWu/头像/盘古");
		丹童神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/丹童");
		土地神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/土地");
		河伯神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/河伯");
		瑶池仙女神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/瑶池");
		石敢当神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/石敢当");
		玄女神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/玄女");
		龟丞相神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/龟丞相");
		太白金星神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/太白金星");
		多闻天王神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/多闻天王");
		广目天王神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/广目天王");
		雷震子神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/雷震子");
		月老神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/月老");
		嫦娥神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/嫦娥");
		杨戬神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/杨戬");
		妲己神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/妲己");
		牛魔王神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/牛魔王");
		哪吒神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/哪吒");
		孙悟空神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/孙悟空");
		碧霄神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/碧霄");
		琼霄神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/琼霄");
		羲和神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/羲和");
		常羲神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/常羲");
		后羿神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/后羿");
		云霄神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/云霄");
		女娲神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/女娲");
		老子神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/老子");
		通天神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/通天");
		元始神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/元始");
		鸿钧神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/鸿钧");
		盘古神通icon = Resources.Load<Sprite>("Sprite/英雄神通icon/盘古");
		Buff修炼速度白 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度白");
		丹童神通配音 = Resources.Load<AudioClip>("音效/神通配音/丹童");
		丹童神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/丹童");
		土地神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/土地");
		河伯神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/河伯");
		瑶池仙女神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/瑶池");
		石敢当神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/石敢当");
		玄女神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/玄女");
		龟丞相神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/龟丞相");
		太白金星神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/太白金星");
		多闻天王神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/多闻天王");
		广目天王神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/广目天王");
		雷震子神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/雷震子");
		月老神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/月老");
		嫦娥神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/嫦娥");
		杨戬神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/杨戬");
		妲己神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/妲己");
		牛魔王神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/牛魔王");
		哪吒神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/哪吒");
		孙悟空神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/孙悟空");
		碧霄神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/碧霄");
		琼霄神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/琼霄");
		羲和神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/羲和");
		常羲神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/常羲");
		后羿神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/后羿");
		云霄神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/云霄");
		女娲神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/女娲");
		老子神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/老子");
		通天神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/通天");
		元始神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/元始");
		鸿钧神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/鸿钧");
		盘古神通横幅 = Resources.Load<Sprite>("Sprite/英雄神通横幅/盘古");
		Buff修炼速度白 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度白");
		Buff修炼速度绿 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度绿");
		Buff修炼速度蓝 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度蓝");
		Buff修炼速度紫 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度紫");
		Buff修炼速度橙 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度橙");
		Buff修炼速度粉 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度粉");
		Buff修炼速度红 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度红");
		loadedCount = 1100;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		Buff修炼速度彩 = Resources.Load<Sprite>("Sprite/BuffIcon/修炼速度彩");
		Buff掉宝率白 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率白");
		Buff掉宝率绿 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率绿");
		Buff掉宝率蓝 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率蓝");
		Buff掉宝率紫 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率紫");
		Buff掉宝率橙 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率橙");
		Buff掉宝率粉 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率粉");
		Buff掉宝率红 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率红");
		Buff掉宝率彩 = Resources.Load<Sprite>("Sprite/BuffIcon/掉宝率彩");
		加号背景框1 = Resources.Load<Sprite>("Sprite/按钮/加号背景框");
		金银花蕊白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[8];
		金银花蕊绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[9];
		金银花蕊蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[10];
		金银花蕊紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[11];
		金银花蕊橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[12];
		金银花蕊粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[13];
		金银花蕊红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[14];
		金银花蕊彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[15];
		马兜铃果白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[0];
		马兜铃果绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[1];
		马兜铃果蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[2];
		马兜铃果紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[3];
		马兜铃果橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[4];
		马兜铃果粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[5];
		马兜铃果红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[6];
		马兜铃果彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[7];
		四叶参根白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[8];
		四叶参根绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[9];
		四叶参根蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[10];
		四叶参根紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[11];
		四叶参根橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[12];
		四叶参根粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[13];
		四叶参根红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[14];
		四叶参根彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[15];
		千年雪莲白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[8];
		千年雪莲绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[9];
		千年雪莲蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[10];
		千年雪莲紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[11];
		千年雪莲橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[12];
		千年雪莲粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[13];
		千年雪莲红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[14];
		千年雪莲彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[15];
		回春草白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[0];
		回春草绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[1];
		回春草蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[2];
		回春草紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[3];
		回春草橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[4];
		回春草粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[5];
		回春草红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[6];
		回春草彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[7];
		补血花白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[0];
		补血花绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[1];
		补血花蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[2];
		补血花紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[3];
		补血花橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[4];
		补血花粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[5];
		补血花红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[6];
		补血花彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/4")[7];
		龙纹草白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[8];
		龙纹草绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[9];
		龙纹草蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[10];
		龙纹草紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[11];
		龙纹草橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[12];
		龙纹草粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[13];
		龙纹草红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[14];
		龙纹草彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/5")[15];
		九曲黄泉草白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[0];
		九曲黄泉草绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[1];
		九曲黄泉草蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[2];
		九曲黄泉草紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[3];
		九曲黄泉草橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[4];
		九曲黄泉草粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[5];
		九曲黄泉草红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[6];
		九曲黄泉草彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/1")[7];
		千幻蝶恋花白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[0];
		千幻蝶恋花绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[1];
		千幻蝶恋花蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[2];
		千幻蝶恋花紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[3];
		千幻蝶恋花橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[4];
		千幻蝶恋花粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[5];
		千幻蝶恋花红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[6];
		千幻蝶恋花彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/2")[7];
		聚灵凝神叶白 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[8];
		聚灵凝神叶绿 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[9];
		loadedCount = 1600;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		聚灵凝神叶蓝 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[10];
		聚灵凝神叶紫 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[11];
		聚灵凝神叶橙 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[12];
		聚灵凝神叶粉 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[13];
		聚灵凝神叶红 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[14];
		聚灵凝神叶彩 = Resources.LoadAll<Sprite>("Sprite/灵药icon/3")[15];
		最终伤害 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[0];
		冷却缩减 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[1];
		全元素增伤 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[2];
		元素人人为我 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[3];
		元素我为人人 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[4];
		全职业增伤 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[5];
		职业人人为我 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[6];
		职业我为人人 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[7];
		暴击爆伤 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[8];
		二次暴击 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[9];
		轮回次数加伤 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[15];
		轮回系数 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[14];
		时间流速加快 = Resources.LoadAll<Sprite>("Sprite/神物icon/1")[12];
		练气 = Resources.Load<Sprite>("Sprite/境界/练气");
		筑基 = Resources.Load<Sprite>("Sprite/境界/筑基");
		金丹 = Resources.Load<Sprite>("Sprite/境界/金丹");
		元婴 = Resources.Load<Sprite>("Sprite/境界/元婴");
		化神 = Resources.Load<Sprite>("Sprite/境界/化神");
		合体 = Resources.Load<Sprite>("Sprite/境界/合体");
		大乘 = Resources.Load<Sprite>("Sprite/境界/大乘");
		天仙 = Resources.Load<Sprite>("Sprite/境界/天仙");
		玄仙 = Resources.Load<Sprite>("Sprite/境界/玄仙");
		金仙 = Resources.Load<Sprite>("Sprite/境界/金仙");
		太乙金仙 = Resources.Load<Sprite>("Sprite/境界/太乙金仙");
		大罗金仙 = Resources.Load<Sprite>("Sprite/境界/大罗金仙");
		准圣 = Resources.Load<Sprite>("Sprite/境界/准圣");
		圣人 = Resources.Load<Sprite>("Sprite/境界/圣人");
		天道圣人 = Resources.Load<Sprite>("Sprite/境界/天道圣人");
		大道圣人 = Resources.Load<Sprite>("Sprite/境界/大道圣人");
		混元圣人 = Resources.Load<Sprite>("Sprite/境界/混元圣人");
		法器粉尘 = Get道具2Sprite(1);
		法器精华 = Get道具2Sprite(15);
		仙石精华 = Get道具2Sprite(2);
		符箓 = Get道具2Sprite(3);
		古朴按钮亮 = Resources.Load<Sprite>("Sprite/按钮/古朴按钮亮");
		古朴按钮暗 = Resources.Load<Sprite>("Sprite/按钮/古朴按钮暗");
		孔背景框 = Resources.Load<Sprite>("Sprite/按钮/孔背景框");
		按钮黑 = Resources.LoadAll<Sprite>("Sprite/按钮/黑白按钮")[0];
		按钮白 = Resources.LoadAll<Sprite>("Sprite/按钮/黑白按钮")[1];
		仙石SpriteCache[仙石Type.赤阳石] = Load阶数Sprites("Sprite/仙石/赤阳石");
		仙石SpriteCache[仙石Type.太虚石] = Load阶数Sprites("Sprite/仙石/太虚石");
		仙石SpriteCache[仙石Type.清心玉] = Load阶数Sprites("Sprite/仙石/清心玉");
		仙石SpriteCache[仙石Type.玄冥石] = Load阶数Sprites("Sprite/仙石/玄冥石");
		仙石SpriteCache[仙石Type.玄灵晶] = Load阶数Sprites("Sprite/仙石/玄灵晶");
		仙石SpriteCache[仙石Type.天罡石] = Load阶数Sprites("Sprite/仙石/天罡石");
		法器SpriteCache[法器Type.战士衣服] = Load阶数Sprites("Sprite/法器/战士衣服");
		法器SpriteCache[法器Type.战士武器] = Load阶数Sprites("Sprite/法器/战士武器");
		法器SpriteCache[法器Type.战士头盔] = Load阶数Sprites("Sprite/法器/战士头盔");
		法器SpriteCache[法器Type.战士鞋子] = Load阶数Sprites("Sprite/法器/战士鞋子");
		法器SpriteCache[法器Type.控制衣服] = Load阶数Sprites("Sprite/法器/控制衣服");
		法器SpriteCache[法器Type.控制武器] = Load阶数Sprites("Sprite/法器/控制武器");
		法器SpriteCache[法器Type.控制头盔] = Load阶数Sprites("Sprite/法器/控制头盔");
		法器SpriteCache[法器Type.控制鞋子] = Load阶数Sprites("Sprite/法器/控制鞋子");
		法器SpriteCache[法器Type.辅助衣服] = Load阶数Sprites("Sprite/法器/辅助衣服");
		法器SpriteCache[法器Type.辅助武器] = Load阶数Sprites("Sprite/法器/辅助武器");
		法器SpriteCache[法器Type.辅助头盔] = Load阶数Sprites("Sprite/法器/辅助头盔");
		法器SpriteCache[法器Type.辅助鞋子] = Load阶数Sprites("Sprite/法器/辅助鞋子");
		法器SpriteCache[法器Type.射手衣服] = Load阶数Sprites("Sprite/法器/射手衣服");
		法器SpriteCache[法器Type.射手武器] = Load阶数Sprites("Sprite/法器/射手武器");
		法器SpriteCache[法器Type.射手头盔] = Load阶数Sprites("Sprite/法器/射手头盔");
		法器SpriteCache[法器Type.射手鞋子] = Load阶数Sprites("Sprite/法器/射手鞋子");
		法器SpriteCache[法器Type.法师衣服] = Load阶数Sprites("Sprite/法器/法师衣服");
		法器SpriteCache[法器Type.法师武器] = Load阶数Sprites("Sprite/法器/法师武器");
		法器SpriteCache[法器Type.法师头盔] = Load阶数Sprites("Sprite/法器/法师头盔");
		法器SpriteCache[法器Type.法师鞋子] = Load阶数Sprites("Sprite/法器/法师鞋子");
		青木狼 = Resources.Load<Sprite>("Sprite/洞天怪物icon/青木狼");
		铁背龟 = Resources.Load<Sprite>("Sprite/洞天怪物icon/铁背龟");
		荆棘猿 = Resources.Load<Sprite>("Sprite/洞天怪物icon/荆棘猿");
		千年树精 = Resources.Load<Sprite>("Sprite/洞天怪物icon/千年树精");
		熔岩蜥 = Resources.Load<Sprite>("Sprite/洞天怪物icon/熔岩蜥");
		火鸦 = Resources.Load<Sprite>("Sprite/洞天怪物icon/火鸦");
		炎晶巨人 = Resources.Load<Sprite>("Sprite/洞天怪物icon/炎晶巨人");
		地火蛟 = Resources.Load<Sprite>("Sprite/洞天怪物icon/地火蛟");
		怨魂蝶 = Resources.Load<Sprite>("Sprite/洞天怪物icon/怨魂蝶");
		食骨鳄 = Resources.Load<Sprite>("Sprite/洞天怪物icon/食骨鳄");
		无面鬼 = Resources.Load<Sprite>("Sprite/洞天怪物icon/无面鬼");
		九幽尸王 = Resources.Load<Sprite>("Sprite/洞天怪物icon/九幽尸王");
		罡风鹫 = Resources.Load<Sprite>("Sprite/洞天怪物icon/罡风鹫");
		裂空蝎 = Resources.Load<Sprite>("Sprite/洞天怪物icon/裂空蝎");
		虚影兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/虚影兽");
		双首海蛇 = Resources.Load<Sprite>("Sprite/洞天怪物icon/双首海蛇");
		幻鳞鱼 = Resources.Load<Sprite>("Sprite/洞天怪物icon/幻鳞鱼");
		铁钳蟹 = Resources.Load<Sprite>("Sprite/洞天怪物icon/铁钳蟹");
		万象鲸 = Resources.Load<Sprite>("Sprite/洞天怪物icon/万象鲸");
		饕餮 = Resources.Load<Sprite>("Sprite/洞天怪物icon/饕餮");
		云纹兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/云纹兽");
		星光蝶 = Resources.Load<Sprite>("Sprite/洞天怪物icon/星光蝶");
		朱雀 = Resources.Load<Sprite>("Sprite/洞天怪物icon/朱雀");
		白虎 = Resources.Load<Sprite>("Sprite/洞天怪物icon/白虎");
		仙灵鹤 = Resources.Load<Sprite>("Sprite/洞天怪物icon/仙灵鹤");
		玉兔精 = Resources.Load<Sprite>("Sprite/洞天怪物icon/玉兔精");
		朱厌 = Resources.Load<Sprite>("Sprite/洞天怪物icon/朱厌");
		应龙 = Resources.Load<Sprite>("Sprite/洞天怪物icon/应龙");
		虚空兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/虚空兽");
		混沌兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混沌兽");
		loadedCount = 1700;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		归墟古凤 = Resources.Load<Sprite>("Sprite/洞天怪物icon/归墟古凤");
		归墟古龙 = Resources.Load<Sprite>("Sprite/洞天怪物icon/归墟古龙");
		道纹甲虫 = Resources.Load<Sprite>("Sprite/洞天怪物icon/道纹甲虫");
		混沌蝠 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混沌蝠");
		梼杌 = Resources.Load<Sprite>("Sprite/洞天怪物icon/梼杌");
		霸下 = Resources.Load<Sprite>("Sprite/洞天怪物icon/霸下");
		玄黄蜉蝣 = Resources.Load<Sprite>("Sprite/洞天怪物icon/玄黄蜉蝣");
		剑齿虎 = Resources.Load<Sprite>("Sprite/洞天怪物icon/剑齿虎");
		混元兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混元兽");
		道胎灵童 = Resources.Load<Sprite>("Sprite/洞天怪物icon/道胎灵童");
		青丘白狐 = Resources.Load<Sprite>("Sprite/洞天怪物icon/青丘白狐");
		青丘黑狐 = Resources.Load<Sprite>("Sprite/洞天怪物icon/青丘黑狐");
		白泽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/白泽");
		九尾狐 = Resources.Load<Sprite>("Sprite/洞天怪物icon/九尾狐");
		远古巨兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/远古巨兽");
		法则之兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/法则之兽");
		凤凰 = Resources.Load<Sprite>("Sprite/洞天怪物icon/凤凰");
		真龙 = Resources.Load<Sprite>("Sprite/洞天怪物icon/真龙");
		远古凶兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/远古凶兽");
		远古大蛇 = Resources.Load<Sprite>("Sprite/洞天怪物icon/远古大蛇");
		穷奇 = Resources.Load<Sprite>("Sprite/洞天怪物icon/穷奇");
		麒麟 = Resources.Load<Sprite>("Sprite/洞天怪物icon/麒麟");
		先天魔神 = Resources.Load<Sprite>("Sprite/洞天怪物icon/先天魔神");
		混沌巨兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混沌巨兽");
		劫兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/劫兽");
		混沌之眼 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混沌之眼");
		归墟古兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/归墟古兽");
		时空扭曲者 = Resources.Load<Sprite>("Sprite/洞天怪物icon/时空扭曲者");
		混沌古兽 = Resources.Load<Sprite>("Sprite/洞天怪物icon/混沌古兽");
		永恒之门 = Resources.Load<Sprite>("Sprite/洞天怪物icon/永恒之门");
		石皮野猪 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/石皮野猪");
		铁羽麻雀 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/铁羽麻雀");
		裂蹄蛮牛 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/裂蹄蛮牛");
		风吼应龙 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/风吼应龙");
		棘背豪猪 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/棘背豪猪");
		赤眼乌鸦 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/赤眼乌鸦");
		碎岩巨蜥 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/碎岩巨蜥");
		雷翼飞廉 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/雷翼飞廉");
		甲壳穿山 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/甲壳穿山");
		毒牙田鼠 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/毒牙田鼠");
		震地巨蟾 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/震地巨蟾");
		冰晶玄龟 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/冰晶玄龟");
		骨刺刺猬 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/骨刺刺猬");
		火羽雉鸡 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/火羽雉鸡");
		熔岩巨蟒 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/熔岩巨蟒");
		双首炎蟒 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/双首炎蟒");
		铜鳞鲤鱼 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/铜鳞鲤鱼");
		铁爪鹰隼 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/铁爪鹰隼");
		金刚巨猿 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/金刚巨猿");
		紫电麒麟 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/紫电麒麟");
		青面狼妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/青面狼妖");
		赤尾狐精 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/赤尾狐精");
		三眼毒蟾 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/三眼毒蟾");
		九尾天狐 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/九尾天狐");
		黑风蛇妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/黑风蛇妖");
		金瞳猫妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/金瞳猫妖");
		四臂魔猿 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/四臂魔猿");
		七首蛟龙 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/七首蛟龙");
		碧磷蝎精 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/碧磷蝎精");
		霜白蛛妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/霜白蛛妖");
		六翼蜈蚣 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/六翼蜈蚣");
		八足火蛛 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/八足火蛛");
		黄沙鼠妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/黄沙鼠妖");
		紫电貂精 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/紫电貂精");
		双头狼王 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/双头狼王");
		金翅大鹏 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/金翅大鹏");
		赤焰蚁精 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/赤焰蚁精");
		寒冰蝶妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/寒冰蝶妖");
		五色毒蟾 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/五色毒蟾");
		玄冥巨蟒 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/玄冥巨蟒");
		噬骨秃鹫 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/噬骨秃鹫");
		腐肉豺狼 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/腐肉豺狼");
		血瞳巨人 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/血瞳巨人");
		三头地狱犬 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/三头地狱犬");
		丧魂幽灵 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/丧魂幽灵");
		碎骨骷髅 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/碎骨骷髅");
		尸煞尸王 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/尸煞尸王");
		六臂夜叉 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/六臂夜叉");
		怨气怨灵 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/怨气怨灵");
		诅咒木偶 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/诅咒木偶");
		嗜血蝠王 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/嗜血蝠王");
		九婴凶蛇 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/九婴凶蛇");
		毒雾瘴精 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/毒雾瘴精");
		枯木树妖 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/枯木树妖");
		熔岩巨人 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/熔岩巨人");
		赤地旱魃 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/赤地旱魃");
		暗影影魔 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/暗影影魔");
		蚀金蚁群 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/蚀金蚁群");
		暴风巨鹏 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/暴风巨鹏");
		吞天朱厌 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/吞天朱厌");
		雷霆石像 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/雷霆石像");
		寒冰雕像 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/寒冰雕像");
		烈焰守护者 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/烈焰守护者");
		混沌饕餮 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/混沌饕餮");
		黄金剑狮 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/黄金剑狮");
		月影毒狼 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/月影毒狼");
		星辰守护者 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/星辰守护者");
		太极鲲鹏 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/太极鲲鹏");
		地脉石灵 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/地脉石灵");
		天罡星傀 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/天罡星傀");
		loadedCount = 1800;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		时空撕裂者 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/时空撕裂者");
		烛龙九阴 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/烛龙九阴");
		虚无吞噬兽 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/虚无吞噬兽");
		混沌畸变体 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/混沌畸变体");
		轮回审判官 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/轮回审判官");
		魔化盘古 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/魔化盘古");
		因果裁决者 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/因果裁决者");
		终末湮灭虫 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/终末湮灭虫");
		命运编织者 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/命运编织者");
		混沌道尊 = Resources.Load<Sprite>("Sprite/遗迹怪物icon/混沌道尊");
		藤蔓猴 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/藤蔓猴");
		木灵蝶 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/木灵蝶");
		千年树妖 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/千年树妖");
		青木蛟 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/青木蛟");
		火岩虫 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/火岩虫");
		熔岩火蜥 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/熔岩火蜥");
		炎髓魔猿 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/炎髓魔猿");
		火山兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/火山兽");
		黑风貂 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/黑风貂");
		浮空水母 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/浮空水母");
		黑风双煞 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/黑风双煞");
		黑风老妖 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/黑风老妖");
		水形怪 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/水形怪");
		深渊鮟鱇 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/深渊鮟鱇");
		玄水毒蛟 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/玄水毒蛟");
		玄水兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/玄水兽");
		雷纹蛛 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/雷纹蛛");
		雷灵球 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/雷灵球");
		紫雷夔牛 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/紫雷夔牛");
		紫雷兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/紫雷兽");
		白骨兵 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/白骨兵");
		噬魂鸦 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/噬魂鸦");
		白骨将 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/白骨将");
		白骨兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/白骨兽");
		金甲傀 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/金甲傀");
		戈刃灵 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/戈刃灵");
		金戈将 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/金戈将");
		金戈兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/金戈兽");
		幻梦蝶 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/幻梦蝶");
		幻梦虫 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/幻梦虫");
		幻梦妖 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/幻梦妖");
		幻梦兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/幻梦兽");
		混沌虫 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/混沌虫");
		吞噬兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/吞噬兽");
		混沌魔将 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/混沌魔将");
		混沌兽王 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/混沌兽王");
		天道卫 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/天道卫");
		造化灵 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/造化灵");
		天道将 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/天道将");
		天道兽 = Resources.Load<Sprite>("Sprite/符文之地怪物icon/天道兽");
		筑基白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[8];
		筑基绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[9];
		筑基蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[10];
		筑基紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[11];
		筑基橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[12];
		筑基粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[13];
		筑基红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[14];
		筑基彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[15];
		练气白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[0];
		练气绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[1];
		练气蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[2];
		练气紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[3];
		练气橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[4];
		练气粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[5];
		练气红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[6];
		练气彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/1")[7];
		金丹白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[0];
		金丹绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[1];
		金丹蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[2];
		金丹紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[3];
		金丹橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[4];
		金丹粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[5];
		金丹红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[6];
		金丹彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[7];
		元婴白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[8];
		元婴绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[9];
		元婴蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[10];
		元婴紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[11];
		元婴橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[12];
		元婴粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[13];
		元婴红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[14];
		元婴彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/2")[15];
		化神白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[0];
		化神绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[1];
		化神蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[2];
		化神紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[3];
		化神橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[4];
		化神粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[5];
		化神红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[6];
		化神彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[7];
		合体白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[8];
		合体绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[9];
		合体蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[10];
		合体紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[11];
		合体橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[12];
		合体粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[13];
		合体红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[14];
		合体彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/3")[15];
		大乘白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[0];
		大乘绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[1];
		loadedCount = 1900;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		大乘蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[2];
		大乘紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[3];
		大乘橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[4];
		大乘粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[5];
		大乘红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[6];
		大乘彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/4")[7];
		天仙白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[0];
		天仙绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[1];
		天仙蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[2];
		天仙紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[3];
		天仙橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[4];
		天仙粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[5];
		天仙红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[6];
		天仙彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[7];
		玄仙白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[8];
		玄仙绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[9];
		玄仙蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[10];
		玄仙紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[11];
		玄仙橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[12];
		玄仙粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[13];
		玄仙红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[14];
		玄仙彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/5")[15];
		金仙白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[0];
		金仙绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[1];
		金仙蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[2];
		金仙紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[3];
		金仙橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[4];
		金仙粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[5];
		金仙红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[6];
		金仙彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[7];
		太乙金仙白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[8];
		太乙金仙绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[9];
		太乙金仙蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[10];
		太乙金仙紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[11];
		太乙金仙橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[12];
		太乙金仙粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[13];
		太乙金仙红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[14];
		太乙金仙彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/6")[15];
		大罗金仙白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[0];
		大罗金仙绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[1];
		大罗金仙蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[2];
		大罗金仙紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[3];
		大罗金仙橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[4];
		大罗金仙粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[5];
		大罗金仙红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[6];
		大罗金仙彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[7];
		准圣白 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[8];
		准圣绿 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[9];
		准圣蓝 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[10];
		准圣紫 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[11];
		准圣橙 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[12];
		准圣粉 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[13];
		准圣红 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[14];
		准圣彩 = Resources.LoadAll<Sprite>("Sprite/突破灵物/7")[15];
		圣人白 = Resources.Load<Sprite>("Sprite/突破灵物/圣人白");
		圣人绿 = Resources.Load<Sprite>("Sprite/突破灵物/圣人绿");
		圣人蓝 = Resources.Load<Sprite>("Sprite/突破灵物/圣人蓝");
		圣人紫 = Resources.Load<Sprite>("Sprite/突破灵物/圣人紫");
		圣人橙 = Resources.Load<Sprite>("Sprite/突破灵物/圣人橙");
		圣人粉 = Resources.Load<Sprite>("Sprite/突破灵物/圣人粉");
		圣人红 = Resources.Load<Sprite>("Sprite/突破灵物/圣人红");
		圣人彩 = Resources.Load<Sprite>("Sprite/突破灵物/圣人彩");
		天道圣人白 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人白");
		天道圣人绿 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人绿");
		天道圣人蓝 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人蓝");
		天道圣人紫 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人紫");
		天道圣人橙 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人橙");
		天道圣人粉 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人粉");
		天道圣人红 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人红");
		天道圣人彩 = Resources.Load<Sprite>("Sprite/突破灵物/天道圣人彩");
		大道圣人白 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人白");
		大道圣人绿 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人绿");
		大道圣人蓝 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人蓝");
		大道圣人紫 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人紫");
		大道圣人橙 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人橙");
		大道圣人粉 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人粉");
		大道圣人红 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人红");
		大道圣人彩 = Resources.Load<Sprite>("Sprite/突破灵物/大道圣人彩");
		混元圣人白 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人白");
		混元圣人绿 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人绿");
		混元圣人蓝 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人蓝");
		混元圣人紫 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人紫");
		混元圣人橙 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人橙");
		混元圣人粉 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人粉");
		混元圣人红 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人红");
		混元圣人彩 = Resources.Load<Sprite>("Sprite/突破灵物/混元圣人彩");
		功法经验 = Get道具2Sprite(0);
		传道背景框彩 = Resources.Load<Sprite>("Sprite/传道/背景框彩");
		传道背景框橙 = Resources.Load<Sprite>("Sprite/传道/背景框橙");
		传道背景框白 = Resources.Load<Sprite>("Sprite/传道/背景框白");
		传道背景框粉 = Resources.Load<Sprite>("Sprite/传道/背景框粉");
		传道背景框紫 = Resources.Load<Sprite>("Sprite/传道/背景框紫");
		传道背景框红 = Resources.Load<Sprite>("Sprite/传道/背景框红");
		传道背景框绿 = Resources.Load<Sprite>("Sprite/传道/背景框绿");
		传道背景框蓝 = Resources.Load<Sprite>("Sprite/传道/背景框蓝");
		传道icon彩 = Resources.Load<Sprite>("Sprite/传道/icon彩");
		传道icon橙 = Resources.Load<Sprite>("Sprite/传道/icon橙");
		传道icon白 = Resources.Load<Sprite>("Sprite/传道/icon白");
		传道icon粉 = Resources.Load<Sprite>("Sprite/传道/icon粉");
		传道icon紫 = Resources.Load<Sprite>("Sprite/传道/icon紫");
		loadedCount = 2000;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		传道icon红 = Resources.Load<Sprite>("Sprite/传道/icon红");
		传道icon绿 = Resources.Load<Sprite>("Sprite/传道/icon绿");
		传道icon蓝 = Resources.Load<Sprite>("Sprite/传道/icon蓝");
		传道按钮彩 = Resources.Load<Sprite>("Sprite/传道/按钮彩");
		传道按钮橙 = Resources.Load<Sprite>("Sprite/传道/按钮橙");
		传道按钮白 = Resources.Load<Sprite>("Sprite/传道/按钮白");
		传道按钮粉 = Resources.Load<Sprite>("Sprite/传道/按钮粉");
		传道按钮紫 = Resources.Load<Sprite>("Sprite/传道/按钮紫");
		传道按钮红 = Resources.Load<Sprite>("Sprite/传道/按钮红");
		传道按钮绿 = Resources.Load<Sprite>("Sprite/传道/按钮绿");
		传道按钮蓝 = Resources.Load<Sprite>("Sprite/传道/按钮蓝");
		射手白 = Resources.LoadAll<Sprite>("Sprite/功法/2")[0];
		射手绿 = Resources.LoadAll<Sprite>("Sprite/功法/2")[1];
		射手蓝 = Resources.LoadAll<Sprite>("Sprite/功法/2")[2];
		射手紫 = Resources.LoadAll<Sprite>("Sprite/功法/2")[3];
		射手橙 = Resources.LoadAll<Sprite>("Sprite/功法/2")[4];
		射手粉 = Resources.LoadAll<Sprite>("Sprite/功法/2")[5];
		射手红 = Resources.LoadAll<Sprite>("Sprite/功法/2")[6];
		射手彩 = Resources.LoadAll<Sprite>("Sprite/功法/2")[7];
		
		
		
		辅助白 = Resources.LoadAll<Sprite>("Sprite/功法/3")[8];
		辅助绿 = Resources.LoadAll<Sprite>("Sprite/功法/3")[9];
		辅助蓝 = Resources.LoadAll<Sprite>("Sprite/功法/3")[10];
		辅助紫 = Resources.LoadAll<Sprite>("Sprite/功法/3")[11];
		辅助橙 = Resources.LoadAll<Sprite>("Sprite/功法/3")[12];
		辅助粉 = Resources.LoadAll<Sprite>("Sprite/功法/3")[13];
		辅助红 = Resources.LoadAll<Sprite>("Sprite/功法/3")[14];
		辅助彩 = Resources.LoadAll<Sprite>("Sprite/功法/3")[15];
		
		战士白 = Resources.LoadAll<Sprite>("Sprite/功法/1")[0];
		战士绿 = Resources.LoadAll<Sprite>("Sprite/功法/1")[1];
		战士蓝 = Resources.LoadAll<Sprite>("Sprite/功法/1")[2];
		战士紫 = Resources.LoadAll<Sprite>("Sprite/功法/1")[3];
		战士橙 = Resources.LoadAll<Sprite>("Sprite/功法/1")[4];
		战士粉 = Resources.LoadAll<Sprite>("Sprite/功法/1")[5];
		战士红 = Resources.LoadAll<Sprite>("Sprite/功法/1")[6];
		战士彩 = Resources.LoadAll<Sprite>("Sprite/功法/1")[7];
		
		法师白 = Resources.LoadAll<Sprite>("Sprite/功法/2")[8];
		法师绿 = Resources.LoadAll<Sprite>("Sprite/功法/2")[9];
		法师蓝 = Resources.LoadAll<Sprite>("Sprite/功法/2")[10];
		法师紫 = Resources.LoadAll<Sprite>("Sprite/功法/2")[11];
		法师橙 = Resources.LoadAll<Sprite>("Sprite/功法/2")[12];
		法师粉 = Resources.LoadAll<Sprite>("Sprite/功法/2")[13];
		法师红 = Resources.LoadAll<Sprite>("Sprite/功法/2")[14];
		法师彩 = Resources.LoadAll<Sprite>("Sprite/功法/2")[15];
		
		控制白 = Resources.LoadAll<Sprite>("Sprite/功法/1")[8];
		控制绿 = Resources.LoadAll<Sprite>("Sprite/功法/1")[9];
		控制蓝 = Resources.LoadAll<Sprite>("Sprite/功法/1")[10];
		控制紫 = Resources.LoadAll<Sprite>("Sprite/功法/1")[11];
		控制橙 = Resources.LoadAll<Sprite>("Sprite/功法/1")[12];
		控制粉 = Resources.LoadAll<Sprite>("Sprite/功法/1")[13];
		控制红 = Resources.LoadAll<Sprite>("Sprite/功法/1")[14];
		控制彩 = Resources.LoadAll<Sprite>("Sprite/功法/1")[15];
		
		丹童 = Resources.Load<AudioClip>("音效/丹童");
		土地 = Resources.Load<AudioClip>("音效/土地");
		河伯1 = Resources.Load<AudioClip>("音效/河伯1");
		河伯2 = Resources.Load<AudioClip>("音效/河伯2");
		瑶池 = Resources.Load<AudioClip>("音效/瑶池");
		首领出现 = Resources.Load<AudioClip>("音效/首领出现");
		怪物死亡 = Resources.Load<AudioClip>("音效/怪物死亡");
		太白金星 = Resources.Load<AudioClip>("音效/太白金星");
		石敢当 = Resources.Load<AudioClip>("音效/石敢当");
		玄女 = Resources.Load<AudioClip>("音效/玄女");
		龟丞相audio = Resources.Load<AudioClip>("音效/龟丞相");
		多闻天王 = Resources.Load<AudioClip>("音效/多闻天王");
		广目天王 = Resources.Load<AudioClip>("音效/广目天王");
		雷震子 = Resources.Load<AudioClip>("音效/雷震子");
		月老 = Resources.Load<AudioClip>("音效/月老");
		嫦娥 = Resources.Load<AudioClip>("音效/嫦娥");
		杨戬 = Resources.Load<AudioClip>("音效/杨戬");
		妲己 = Resources.Load<AudioClip>("音效/妲己");
		牛魔王audio = Resources.Load<AudioClip>("音效/牛魔王");
		哪吒 = Resources.Load<AudioClip>("音效/哪吒");
		孙悟空 = Resources.Load<AudioClip>("音效/孙悟空");
		碧霄 = Resources.Load<AudioClip>("音效/碧霄");
		琼霄 = Resources.Load<AudioClip>("音效/琼霄");
		羲和 = Resources.Load<AudioClip>("音效/羲和");
		常羲 = Resources.Load<AudioClip>("音效/常羲");
		后羿 = Resources.Load<AudioClip>("音效/后羿");
		云霄 = Resources.Load<AudioClip>("音效/云霄");
		女娲 = Resources.Load<AudioClip>("音效/女娲");
		老子 = Resources.Load<AudioClip>("音效/老子");
		元始 = Resources.Load<AudioClip>("音效/元始");
		通天 = Resources.Load<AudioClip>("音效/通天");
		鸿钧audio = Resources.Load<AudioClip>("音效/鸿钧");
		盘古audio = Resources.Load<AudioClip>("音效/盘古");
		按钮进入 = Resources.Load<AudioClip>("音效/按钮进入");
		按钮点击 = Resources.Load<AudioClip>("音效/按钮点击");
		错误 = Resources.Load<AudioClip>("音效/错误");
		Toggle = Resources.Load<AudioClip>("音效/Toggle");
		招募 = Resources.Load<AudioClip>("音效/招募");
		成功 = Resources.Load<AudioClip>("音效/成功");
		问号 = Resources.Load<Sprite>("Sprite/问号");
		开始按钮亮 = Resources.Load<Sprite>("Sprite/战斗界面/开始按钮亮");
		开始按钮暗 = Resources.Load<Sprite>("Sprite/战斗界面/开始按钮暗");
		倍速按钮亮 = Resources.Load<Sprite>("Sprite/战斗界面/倍速按钮亮");
		倍速按钮暗 = Resources.Load<Sprite>("Sprite/战斗界面/倍速按钮暗");
		羁绊背景框紫 = Resources.Load<Sprite>("Sprite/羁绊图标/紫");
		羁绊背景框橙 = Resources.Load<Sprite>("Sprite/羁绊图标/橙");
		羁绊背景框粉 = Resources.Load<Sprite>("Sprite/羁绊图标/粉");
		羁绊背景框红 = Resources.Load<Sprite>("Sprite/羁绊图标/红");
		羁绊背景框彩 = Resources.Load<Sprite>("Sprite/羁绊图标/彩");
		loadedCount = 2100;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		混沌归元 = Resources.Load<Sprite>("Sprite/羁绊图标/混沌归元");
		诛仙剑阵 = Resources.Load<Sprite>("Sprite/羁绊图标/诛仙剑阵");
		开天辟地 = Resources.Load<Sprite>("Sprite/羁绊图标/开天辟地");
		圣德光辉 = Resources.Load<Sprite>("Sprite/羁绊图标/圣德光辉");
		造化乾坤 = Resources.Load<Sprite>("Sprite/羁绊图标/造化乾坤");
		菩提风火 = Resources.Load<Sprite>("Sprite/羁绊图标/菩提风火");
		天地人 = Resources.Load<Sprite>("Sprite/羁绊图标/天地人");
		山河七宝 = Resources.Load<Sprite>("Sprite/羁绊图标/山河七宝");
		弑神定海 = Resources.Load<Sprite>("Sprite/羁绊图标/弑神定海");
		翻海断岳 = Resources.Load<Sprite>("Sprite/羁绊图标/翻海断岳");
		五行飞仙斩 = Resources.Load<Sprite>("Sprite/羁绊图标/五行飞仙斩");
		照落金莲 = Resources.Load<Sprite>("Sprite/羁绊图标/照落金莲");
		紫金断岳 = Resources.Load<Sprite>("Sprite/羁绊图标/紫金断岳");
		五方照落 = Resources.Load<Sprite>("Sprite/羁绊图标/五方照落");
		加号背景框 = Resources.Load<Sprite>("Sprite/地图界面UI/加号背景框");
		城墙icon白 = Resources.Load<Sprite>("Sprite/城墙icon/白");
		城墙icon绿 = Resources.Load<Sprite>("Sprite/城墙icon/绿");
		城墙icon蓝 = Resources.Load<Sprite>("Sprite/城墙icon/蓝");
		城墙icon紫 = Resources.Load<Sprite>("Sprite/城墙icon/紫");
		城墙icon橙 = Resources.Load<Sprite>("Sprite/城墙icon/橙");
		城墙icon粉 = Resources.Load<Sprite>("Sprite/城墙icon/粉");
		城墙icon红 = Resources.Load<Sprite>("Sprite/城墙icon/红");
		城墙icon彩 = Resources.Load<Sprite>("Sprite/城墙icon/彩");
		城墙装备背景框白 = Resources.Load<Sprite>("Sprite/城墙icon/背景框白");
		城墙装备背景框绿 = Resources.Load<Sprite>("Sprite/城墙icon/背景框绿");
		城墙装备背景框蓝 = Resources.Load<Sprite>("Sprite/城墙icon/背景框蓝");
		城墙装备背景框紫 = Resources.Load<Sprite>("Sprite/城墙icon/背景框紫");
		城墙装备背景框橙 = Resources.Load<Sprite>("Sprite/城墙icon/背景框橙");
		城墙装备背景框粉 = Resources.Load<Sprite>("Sprite/城墙icon/背景框粉");
		城墙装备背景框红 = Resources.Load<Sprite>("Sprite/城墙icon/背景框红");
		城墙装备背景框彩 = Resources.Load<Sprite>("Sprite/城墙icon/背景框彩");
		不动明王阵 = Resources.Load<Sprite>("Sprite/城墙icon/不动明王阵");
		不周山柱 = Resources.Load<Sprite>("Sprite/城墙icon/不周山柱");
		不朽魂晶 = Resources.Load<Sprite>("Sprite/城墙icon/不朽魂晶");
		不死木 = Resources.Load<Sprite>("Sprite/城墙icon/不死木");
		不灭玄石 = Resources.Load<Sprite>("Sprite/城墙icon/不灭玄石");
		九曲黄河阵 = Resources.Load<Sprite>("Sprite/城墙icon/九曲黄河阵");
		初源露 = Resources.Load<Sprite>("Sprite/城墙icon/初源露");
		厚土珠 = Resources.Load<Sprite>("Sprite/城墙icon/厚土珠");
		反伤岩 = Resources.Load<Sprite>("Sprite/城墙icon/反伤岩");
		周天星斗大阵 = Resources.Load<Sprite>("Sprite/城墙icon/周天星斗大阵");
		土灵珠 = Resources.Load<Sprite>("Sprite/城墙icon/土灵珠");
		地髓晶 = Resources.Load<Sprite>("Sprite/城墙icon/地髓晶");
		大道本源 = Resources.Load<Sprite>("Sprite/城墙icon/大道本源");
		天命罗盘 = Resources.Load<Sprite>("Sprite/城墙icon/天命罗盘");
		天机石 = Resources.Load<Sprite>("Sprite/城墙icon/天机石");
		天罡石 = Resources.Load<Sprite>("Sprite/城墙icon/天罡石");
		山河阵盘 = Resources.Load<Sprite>("Sprite/城墙icon/山河阵盘");
		星辰沙 = Resources.Load<Sprite>("Sprite/城墙icon/星辰沙");
		星辰铁 = Resources.Load<Sprite>("Sprite/城墙icon/星辰铁");
		永恒之火 = Resources.Load<Sprite>("Sprite/城墙icon/永恒之火");
		混沌磐石 = Resources.Load<Sprite>("Sprite/城墙icon/混沌磐石");
		灵兽骨粉 = Resources.Load<Sprite>("Sprite/城墙icon/灵兽骨粉");
		灵石尘 = Resources.Load<Sprite>("Sprite/城墙icon/灵石尘");
		灵藤蔓 = Resources.Load<Sprite>("Sprite/城墙icon/灵藤蔓");
		玄武石 = Resources.Load<Sprite>("Sprite/城墙icon/玄武石");
		玄黄之气 = Resources.Load<Sprite>("Sprite/城墙icon/玄黄之气");
		百年桃木 = Resources.Load<Sprite>("Sprite/城墙icon/百年桃木");
		蛟龙骨 = Resources.Load<Sprite>("Sprite/城墙icon/蛟龙骨");
		血琥珀 = Resources.Load<Sprite>("Sprite/城墙icon/血琥珀");
		轮回印记 = Resources.Load<Sprite>("Sprite/城墙icon/轮回印记");
		雷击木 = Resources.Load<Sprite>("Sprite/城墙icon/雷击木");
		鸿蒙灵根 = Resources.Load<Sprite>("Sprite/城墙icon/鸿蒙灵根");
		凌霄宝殿按钮 = Resources.Load<Sprite>("Sprite/地图界面UI/按钮");
		凌霄宝殿按钮暗 = Resources.Load<Sprite>("Sprite/地图界面UI/按钮暗");
		凌霄宝殿按钮亮 = Resources.Load<Sprite>("Sprite/地图界面UI/按钮亮");
		混沌虚空格子亮 = Resources.Load<Sprite>("Sprite/地图界面UI/格子亮");
		混沌虚空格子暗 = Resources.Load<Sprite>("Sprite/地图界面UI/格子暗");
		道宝标签紫 = Resources.Load<Sprite>("Sprite/道宝标签/道宝标签紫");
		道宝标签橙 = Resources.Load<Sprite>("Sprite/道宝标签/道宝标签橙");
		道宝标签粉 = Resources.Load<Sprite>("Sprite/道宝标签/道宝标签粉");
		道宝标签红 = Resources.Load<Sprite>("Sprite/道宝标签/道宝标签红");
		道宝标签彩 = Resources.Load<Sprite>("Sprite/道宝标签/道宝标签彩");
		山河社稷图 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[0];
		七宝妙树 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[1];
		天书 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[2];
		地书 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[3];
		弑神枪 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[4];
		冥书 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[5];
		定海神珠 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[6];
		河图洛书 = Resources.LoadAll<Sprite>("Sprite/道宝/天地人")[7];
		翻天印 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[0];
		紫金葫芦 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[1];
		金蛟剪 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[2];
		斩仙飞刀 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[3];
		五色神光 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[4];
		宝莲灯 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[5];
		落宝金钱 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[6];
		先天五方旗 = Resources.LoadAll<Sprite>("Sprite/道宝/翻天印")[7];
		混沌青莲 = Resources.LoadAll<Sprite>("Sprite/道宝/彩色")[0];
		造化玉碟 = Resources.LoadAll<Sprite>("Sprite/道宝/彩色")[1];
		混沌珠 = Resources.LoadAll<Sprite>("Sprite/道宝/彩色")[2];
		开天斧 = Resources.LoadAll<Sprite>("Sprite/道宝/彩色")[3];
		盘古幡 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[0];
		混沌钟 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[1];
		诛仙剑 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[2];
		戮仙剑 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[3];
		陷仙剑 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[4];
		绝仙剑 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[5];
		乾坤鼎 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[6];
		loadedCount = 2200;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		菩提妙树 = Resources.LoadAll<Sprite>("Sprite/道宝/诛仙剑")[7];
		玲珑塔 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[0];
		炼妖壶 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[1];
		女娲石 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[2];
		轩辕剑 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[3];
		玉净瓶 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[4];
		照妖镜 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[5];
		风火轮 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[6];
		如意金箍棒 = Resources.LoadAll<Sprite>("Sprite/道宝/玉净瓶")[7];
		按钮亮 = Resources.Load<Sprite>("Sprite/按钮亮");
		按钮暗 = Resources.Load<Sprite>("Sprite/按钮暗");
		冰 = Resources.Load<Sprite>("Sprite/法则icon/冰");
		剑 = Resources.Load<Sprite>("Sprite/法则icon/剑");
		力 = Resources.Load<Sprite>("Sprite/法则icon/力");
		原始 = Resources.Load<Sprite>("Sprite/法则icon/原始");
		斗 = Resources.Load<Sprite>("Sprite/法则icon/斗");
		日 = Resources.Load<Sprite>("Sprite/法则icon/日");
		月 = Resources.Load<Sprite>("Sprite/法则icon/月");
		火 = Resources.Load<Sprite>("Sprite/法则icon/火");
		禁 = Resources.Load<Sprite>("Sprite/法则icon/禁");
		箭 = Resources.Load<Sprite>("Sprite/法则icon/箭");
		诛仙 = Resources.Load<Sprite>("Sprite/法则icon/诛仙");
		造化 = Resources.Load<Sprite>("Sprite/法则icon/造化");
		道 = Resources.Load<Sprite>("Sprite/法则icon/道");
		鸿蒙 = Resources.Load<Sprite>("Sprite/法则icon/鸿蒙");
		品质元神白 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[0];
		品质元神绿 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[1];
		品质元神蓝 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[2];
		品质元神紫 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[3];
		品质元神橙 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[4];
		品质元神粉 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[5];
		品质元神红 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[6];
		品质元神彩 = Resources.LoadAll<Sprite>("Sprite/品质元神/品质元神")[7];
		火焰TMP = Resources.Load<TMP_ColorGradient>("TMP/火焰TMP");
		冰霜TMP = Resources.Load<TMP_ColorGradient>("TMP/冰霜TMP");
		雷电TMP = Resources.Load<TMP_ColorGradient>("TMP/雷电TMP");
		黑暗TMP = Resources.Load<TMP_ColorGradient>("TMP/黑暗TMP");
		物理TMP = Resources.Load<TMP_ColorGradient>("TMP/物理TMP");
		黄TMP = Resources.Load<TMP_ColorGradient>("TMP/黄");
		玄TMP = Resources.Load<TMP_ColorGradient>("TMP/玄");
		地TMP = Resources.Load<TMP_ColorGradient>("TMP/地");
		天TMP = Resources.Load<TMP_ColorGradient>("TMP/天");
		宇TMP = Resources.Load<TMP_ColorGradient>("TMP/宇");
		宙TMP = Resources.Load<TMP_ColorGradient>("TMP/宙");
		洪TMP = Resources.Load<TMP_ColorGradient>("TMP/洪");
		荒TMP = Resources.Load<TMP_ColorGradient>("TMP/荒");
		丹童技能icon = Resources.Load<Sprite>("Sprite/技能icon/丹童技能");
		土地技能icon = Resources.LoadAll<Sprite>("Sprite/技能icon/土地龟丞相技能")[0];
		河伯技能icon = Resources.Load<Sprite>("Sprite/技能icon/河伯技能");
		瑶池仙女技能icon = Resources.Load<Sprite>("Sprite/技能icon/瑶池技能");
		石敢当技能icon = Resources.Load<Sprite>("Sprite/技能icon/石敢当技能");
		玄女技能icon = Resources.Load<Sprite>("Sprite/技能icon/玄女技能");
		龟丞相技能icon = Resources.LoadAll<Sprite>("Sprite/技能icon/土地龟丞相技能")[1];
		太白金星技能icon = Resources.Load<Sprite>("Sprite/技能icon/太白金星技能");
		多闻天王技能icon = Resources.Load<Sprite>("Sprite/技能icon/多闻天王技能");
		广目天王技能icon = Resources.Load<Sprite>("Sprite/技能icon/广目天王技能");
		雷震子技能icon = Resources.Load<Sprite>("Sprite/技能icon/雷震子技能");
		月老技能icon = Resources.Load<Sprite>("Sprite/技能icon/月老技能");
		嫦娥技能icon = Resources.Load<Sprite>("Sprite/技能icon/嫦娥技能");
		杨戬技能icon = Resources.Load<Sprite>("Sprite/技能icon/杨戬技能");
		妲己技能icon = Resources.Load<Sprite>("Sprite/技能icon/妲己技能");
		牛魔王技能icon = Resources.Load<Sprite>("Sprite/技能icon/牛魔王技能");
		哪吒技能icon = Resources.Load<Sprite>("Sprite/技能icon/哪吒技能");
		孙悟空技能icon = Resources.Load<Sprite>("Sprite/技能icon/孙悟空技能");
		碧霄技能icon = Resources.Load<Sprite>("Sprite/技能icon/碧霄技能");
		琼霄技能icon = Resources.Load<Sprite>("Sprite/技能icon/琼霄技能");
		羲和技能icon = Resources.Load<Sprite>("Sprite/技能icon/羲和技能");
		常羲技能icon = Resources.Load<Sprite>("Sprite/技能icon/常羲技能");
		后羿技能icon = Resources.Load<Sprite>("Sprite/技能icon/后羿技能");
		云霄技能icon = Resources.Load<Sprite>("Sprite/技能icon/云霄技能");
		女娲技能icon = Resources.Load<Sprite>("Sprite/技能icon/女娲技能");
		老子技能icon = Resources.Load<Sprite>("Sprite/技能icon/老子技能");
		通天技能icon = Resources.Load<Sprite>("Sprite/技能icon/通天技能");
		元始技能icon = Resources.Load<Sprite>("Sprite/技能icon/元始技能");
		鸿钧技能icon = Resources.Load<Sprite>("Sprite/技能icon/鸿钧技能");
		盘古技能icon = Resources.Load<Sprite>("Sprite/技能icon/盘古技能");
		物理icon = Resources.Load<Sprite>("Sprite/元素icon/物理icon");
		火焰icon = Resources.Load<Sprite>("Sprite/元素icon/火焰icon");
		黑暗icon = Resources.Load<Sprite>("Sprite/元素icon/黑暗icon");
		雷电icon = Resources.Load<Sprite>("Sprite/元素icon/雷电icon");
		冰霜icon = Resources.Load<Sprite>("Sprite/元素icon/冰霜icon");
		黄 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[0];
		玄 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[1];
		地 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[2];
		天 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[3];
		宇 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[4];
		宙 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[5];
		洪 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[6];
		荒 = Resources.LoadAll<Sprite>("Sprite/品质艺术字/品质艺术字")[7];
		锁 = Resources.Load<Sprite>("Sprite/强化窗口/锁");
		解锁 = Resources.Load<Sprite>("Sprite/强化窗口/解锁");
		强化窗口装备背景框亮 = Resources.LoadAll<Sprite>("Sprite/强化窗口/装备背景框")[1];
		强化窗口装备背景框暗 = Resources.LoadAll<Sprite>("Sprite/强化窗口/装备背景框")[0];
		强化窗口按钮亮 = Resources.Load<Sprite>("Sprite/强化窗口/按钮亮");
		强化窗口按钮暗 = Resources.Load<Sprite>("Sprite/强化窗口/按钮暗");
		灰色TMP = Resources.Load<TMP_ColorGradient>("TMP/灰色");
		高级招募TMP = Resources.Load<TMP_ColorGradient>("TMP/高级招募");
		纯黄TMP = Resources.Load<TMP_ColorGradient>("TMP/纯黄");
		突破背景凡 = Resources.Load<Sprite>("Sprite/突破背景/凡");
		突破背景灵 = Resources.Load<Sprite>("Sprite/突破背景/灵");
		loadedCount = 2300;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		突破背景仙 = Resources.Load<Sprite>("Sprite/突破背景/仙");
		突破背景圣 = Resources.Load<Sprite>("Sprite/突破背景/圣");
		突破背景荒 = Resources.Load<Sprite>("Sprite/突破背景/荒");
		护手白 = Resources.LoadAll<Sprite>("Sprite/装备/1")[8];
		护手绿 = Resources.LoadAll<Sprite>("Sprite/装备/1")[9];
		护手蓝 = Resources.LoadAll<Sprite>("Sprite/装备/1")[10];
		护手紫 = Resources.LoadAll<Sprite>("Sprite/装备/1")[11];
		护手橙 = Resources.LoadAll<Sprite>("Sprite/装备/1")[12];
		护手粉 = Resources.LoadAll<Sprite>("Sprite/装备/1")[13];
		护手红 = Resources.LoadAll<Sprite>("Sprite/装备/1")[14];
		护手彩 = Resources.LoadAll<Sprite>("Sprite/装备/1")[15];
		鞋子白 = Resources.LoadAll<Sprite>("Sprite/装备/2")[8];
		鞋子绿 = Resources.LoadAll<Sprite>("Sprite/装备/2")[9];
		鞋子蓝 = Resources.LoadAll<Sprite>("Sprite/装备/2")[10];
		鞋子紫 = Resources.LoadAll<Sprite>("Sprite/装备/2")[11];
		鞋子橙 = Resources.LoadAll<Sprite>("Sprite/装备/2")[12];
		鞋子粉 = Resources.LoadAll<Sprite>("Sprite/装备/2")[13];
		鞋子红 = Resources.LoadAll<Sprite>("Sprite/装备/2")[14];
		鞋子彩 = Resources.LoadAll<Sprite>("Sprite/装备/2")[15];
		头盔白 = Resources.LoadAll<Sprite>("Sprite/装备/2")[0];
		头盔绿 = Resources.LoadAll<Sprite>("Sprite/装备/2")[1];
		头盔蓝 = Resources.LoadAll<Sprite>("Sprite/装备/2")[2];
		头盔紫 = Resources.LoadAll<Sprite>("Sprite/装备/2")[3];
		头盔橙 = Resources.LoadAll<Sprite>("Sprite/装备/2")[4];
		头盔粉 = Resources.LoadAll<Sprite>("Sprite/装备/2")[5];
		头盔红 = Resources.LoadAll<Sprite>("Sprite/装备/2")[6];
		头盔彩 = Resources.LoadAll<Sprite>("Sprite/装备/2")[7];
		项链白 = Resources.LoadAll<Sprite>("Sprite/装备/3")[0];
		项链绿 =Resources.LoadAll<Sprite>("Sprite/装备/3")[1];
		项链蓝 = Resources.LoadAll<Sprite>("Sprite/装备/3")[2];
		项链紫 = Resources.LoadAll<Sprite>("Sprite/装备/3")[3];
		项链橙 = Resources.LoadAll<Sprite>("Sprite/装备/3")[4];
		项链粉 = Resources.LoadAll<Sprite>("Sprite/装备/3")[5];
		项链红 = Resources.LoadAll<Sprite>("Sprite/装备/3")[6];
		项链彩 = Resources.LoadAll<Sprite>("Sprite/装备/3")[7];
		戒指白 = Resources.LoadAll<Sprite>("Sprite/装备/3")[8];
		戒指绿 = Resources.LoadAll<Sprite>("Sprite/装备/3")[9];
		戒指蓝 = Resources.LoadAll<Sprite>("Sprite/装备/3")[10];
		戒指紫 = Resources.LoadAll<Sprite>("Sprite/装备/3")[11];
		戒指橙 = Resources.LoadAll<Sprite>("Sprite/装备/3")[12];
		戒指粉 = Resources.LoadAll<Sprite>("Sprite/装备/3")[13];
		戒指红 = Resources.LoadAll<Sprite>("Sprite/装备/3")[14];
		戒指彩 = Resources.LoadAll<Sprite>("Sprite/装备/3")[15];
		衣服白 = Resources.LoadAll<Sprite>("Sprite/装备/1")[0];
		衣服绿 = Resources.LoadAll<Sprite>("Sprite/装备/1")[1];
		衣服蓝 = Resources.LoadAll<Sprite>("Sprite/装备/1")[2];
		衣服紫 = Resources.LoadAll<Sprite>("Sprite/装备/1")[3];
		衣服橙 = Resources.LoadAll<Sprite>("Sprite/装备/1")[4];
		衣服粉 = Resources.LoadAll<Sprite>("Sprite/装备/1")[5];
		衣服红 = Resources.LoadAll<Sprite>("Sprite/装备/1")[6];
		衣服彩 = Resources.LoadAll<Sprite>("Sprite/装备/1")[7];
		招募概率按钮亮 = Resources.Load<Sprite>("Sprite/招募/招募概率按钮亮");
		招募概率按钮暗 = Resources.Load<Sprite>("Sprite/招募/招募概率按钮暗");
		品质标签白 = Resources.Load<Sprite>("Sprite/品质标签/白");
		品质标签绿 = Resources.Load<Sprite>("Sprite/品质标签/绿");
		品质标签蓝 = Resources.Load<Sprite>("Sprite/品质标签/蓝");
		品质标签紫 = Resources.Load<Sprite>("Sprite/品质标签/紫");
		品质标签橙 = Resources.Load<Sprite>("Sprite/品质标签/橙");
		品质标签粉 = Resources.Load<Sprite>("Sprite/品质标签/粉");
		品质标签红 = Resources.Load<Sprite>("Sprite/品质标签/红");
		品质标签彩 = Resources.Load<Sprite>("Sprite/品质标签/彩");
		战斗人物背景框白 = Resources.Load<Sprite>("Sprite/战斗人物背景框/白");
		战斗人物背景框绿 = Resources.Load<Sprite>("Sprite/战斗人物背景框/绿");
		战斗人物背景框蓝 = Resources.Load<Sprite>("Sprite/战斗人物背景框/蓝");
		战斗人物背景框紫 = Resources.Load<Sprite>("Sprite/战斗人物背景框/紫");
		战斗人物背景框橙 = Resources.Load<Sprite>("Sprite/战斗人物背景框/橙");
		战斗人物背景框粉 = Resources.Load<Sprite>("Sprite/战斗人物背景框/粉");
		战斗人物背景框红 = Resources.Load<Sprite>("Sprite/战斗人物背景框/红");
		战斗人物背景框彩 = Resources.Load<Sprite>("Sprite/战斗人物背景框/彩");
		UI人物背景框白 = Resources.Load<Sprite>("Sprite/UI人物背景框/白");
		UI人物背景框绿 = Resources.Load<Sprite>("Sprite/UI人物背景框/绿");
		UI人物背景框蓝 = Resources.Load<Sprite>("Sprite/UI人物背景框/蓝");
		UI人物背景框紫 = Resources.Load<Sprite>("Sprite/UI人物背景框/紫");
		UI人物背景框橙 = Resources.Load<Sprite>("Sprite/UI人物背景框/橙");
		UI人物背景框粉 = Resources.Load<Sprite>("Sprite/UI人物背景框/粉");
		UI人物背景框红 = Resources.Load<Sprite>("Sprite/UI人物背景框/红");
		UI人物背景框彩 = Resources.Load<Sprite>("Sprite/UI人物背景框/彩");
		道具背景框白 = Resources.Load<Sprite>("Sprite/道具背景框/白");
		道具背景框绿 = Resources.Load<Sprite>("Sprite/道具背景框/绿");
		道具背景框蓝 = Resources.Load<Sprite>("Sprite/道具背景框/蓝");
		道具背景框紫 = Resources.Load<Sprite>("Sprite/道具背景框/紫");
		道具背景框橙 = Resources.Load<Sprite>("Sprite/道具背景框/橙");
		道具背景框粉 = Resources.Load<Sprite>("Sprite/道具背景框/粉");
		道具背景框红 = Resources.Load<Sprite>("Sprite/道具背景框/红");
		道具背景框彩 = Resources.Load<Sprite>("Sprite/道具背景框/彩");
		道具背景框白1 = Resources.Load<Sprite>("Sprite/道具背景框/白4");
		道具背景框绿1 = Resources.Load<Sprite>("Sprite/道具背景框/绿4");
		道具背景框蓝1 = Resources.Load<Sprite>("Sprite/道具背景框/蓝4");
		道具背景框紫1 = Resources.Load<Sprite>("Sprite/道具背景框/紫4");
		道具背景框橙1 = Resources.Load<Sprite>("Sprite/道具背景框/橙4");
		道具背景框粉1 = Resources.Load<Sprite>("Sprite/道具背景框/粉4");
		道具背景框红1 = Resources.Load<Sprite>("Sprite/道具背景框/红4");
		道具背景框彩1 = Resources.Load<Sprite>("Sprite/道具背景框/彩4");
		小怪背景框 = Resources.Load<Sprite>("Sprite/怪物背景框/小怪背景框");
		精英怪背景框 = Resources.Load<Sprite>("Sprite/怪物背景框/精英怪背景框");
		Boss背景框 = Resources.Load<Sprite>("Sprite/怪物背景框/boss背景框");
		全职业经验值 = Resources.Load<Sprite>("Sprite/DaoJu/全职业经验值");
		功德 = Get道具Sprite(0);
		灵魂 = Get道具Sprite(1);
		灵石 = Get道具Sprite(2);
		头盔锻造石 = Get道具Sprite(3);
		护手锻造石 = Get道具Sprite(4);
		鞋子锻造石 = Get道具Sprite(5);
		项链锻造石 = Get道具Sprite(6);
		戒指锻造石 = Get道具Sprite(7);
		衣服锻造石 = Get道具Sprite(8);
		
		射手经验值 = Get道具Sprite(9);
		战士经验值 = Get道具Sprite(10);
		控制经验值 = Get道具Sprite(11);
		法师经验值 = Get道具Sprite(12);
		辅助经验值 = Get道具Sprite(13);
		招募卷 = Get道具Sprite(14);
		高级招募卷 = Get道具Sprite(15);
		
		
		loadedCount = 2400;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		射手 = Resources.Load<Sprite>("Sprite/DaoJu/射手");
		
		
		战士 = Resources.Load<Sprite>("Sprite/DaoJu/战士");
		
		
		
		
		控制 = Resources.Load<Sprite>("Sprite/DaoJu/控制");
		法师 = Resources.Load<Sprite>("Sprite/DaoJu/法师");
		洗练石 = Get道具2Sprite(9);
		
		
		矿工精华 = Get道具Sprite(14);
		矿工精魄 = Get道具Sprite(15);
		
		
		辅助 = Resources.Load<Sprite>("Sprite/DaoJu/辅助");
		
		
		花果山 = Resources.Load<Sprite>("Sprite/新地图icon/花果山");
		水帘洞 = Resources.Load<Sprite>("Sprite/新地图icon/水帘洞");
		傲来国 = Resources.Load<Sprite>("Sprite/新地图icon/傲来国");
		东海龙宫 = Resources.Load<Sprite>("Sprite/新地图icon/通天河");
		蓬莱仙岛 = Resources.Load<Sprite>("Sprite/新地图icon/蓬莱仙岛");
		五行山 = Resources.Load<Sprite>("Sprite/新地图icon/五行山");
		高老庄 = Resources.Load<Sprite>("Sprite/新地图icon/高老庄");
		平顶山 = Resources.Load<Sprite>("Sprite/新地图icon/平顶山");
		女儿国 = Resources.Load<Sprite>("Sprite/新地图icon/女儿国");
		火焰山 = Resources.Load<Sprite>("Sprite/新地图icon/火焰山");
		狮驼岭 = Resources.Load<Sprite>("Sprite/新地图icon/狮驼岭");
		小雷音寺 = Resources.Load<Sprite>("Sprite/新地图icon/小雷音寺");
		流沙河 = Resources.Load<Sprite>("Sprite/新地图icon/流沙河");
		芭蕉洞 = Resources.Load<Sprite>("Sprite/新地图icon/芭蕉洞");
		冥府 = Resources.Load<Sprite>("Sprite/新地图icon/冥府");
		南天门 = Resources.Load<Sprite>("Sprite/新地图icon/南天门");
		瑶池仙境 = Resources.Load<Sprite>("Sprite/新地图icon/瑶池仙境");
		斩妖台 = Resources.Load<Sprite>("Sprite/新地图icon/斩妖台");
		御马监 = Resources.Load<Sprite>("Sprite/新地图icon/御马监");
		蟠桃园 = Resources.Load<Sprite>("Sprite/新地图icon/蟠桃园");
		兜率宫 = Resources.Load<Sprite>("Sprite/新地图icon/兜率宫");
		紫微宫 = Resources.Load<Sprite>("Sprite/新地图icon/紫微宫");
		昊天殿 = Resources.Load<Sprite>("Sprite/新地图icon/昊天殿");
		登天路 = Resources.Load<Sprite>("Sprite/地图icon/登天路");
		欲界天 = Resources.Load<Sprite>("Sprite/地图icon/欲界天");
		色界天 = Resources.Load<Sprite>("Sprite/地图icon/色界天");
		无色天 = Resources.Load<Sprite>("Sprite/地图icon/无色天");
		四梵天 = Resources.Load<Sprite>("Sprite/地图icon/四梵天");
		玉清境清微天 = Resources.Load<Sprite>("Sprite/地图icon/玉清境清微天");
		上清境禹余天 = Resources.Load<Sprite>("Sprite/地图icon/上清境禹余天");
		太清境大赤天 = Resources.Load<Sprite>("Sprite/地图icon/太清境大赤天");
		大罗天 = Resources.Load<Sprite>("Sprite/地图icon/大罗天");
		猴精 = Resources.Load<Sprite>("Sprite/怪物icon/猴精");
		山魈 = Resources.Load<Sprite>("Sprite/怪物icon/山魈");
		马猴头领 = Resources.Load<Sprite>("Sprite/怪物icon/马猴头领");
		通臂猿猴 = Resources.Load<Sprite>("Sprite/怪物icon/通臂猿猴");
		水虱精 = Resources.Load<Sprite>("Sprite/怪物icon/水虱精");
		蝙蝠精 = Resources.Load<Sprite>("Sprite/怪物icon/蝙蝠精");
		铁背苍猿 = Resources.Load<Sprite>("Sprite/怪物icon/铁背苍猿");
		水帘洞主 = Resources.Load<Sprite>("Sprite/怪物icon/水帘洞主");
		傲来民兵 = Resources.Load<Sprite>("Sprite/怪物icon/傲来民兵");
		猎户 = Resources.Load<Sprite>("Sprite/怪物icon/猎户");
		傲来偏将 = Resources.Load<Sprite>("Sprite/怪物icon/傲来偏将");
		傲来国师 = Resources.Load<Sprite>("Sprite/怪物icon/傲来国师");
		虾兵 = Resources.Load<Sprite>("Sprite/怪物icon/虾兵");
		蟹将 = Resources.Load<Sprite>("Sprite/怪物icon/蟹将");
		龟丞相 = Resources.Load<Sprite>("Sprite/怪物icon/龟丞相");
		东海龙王 = Resources.Load<Sprite>("Sprite/怪物icon/东海龙王");
		仙鹤 = Resources.Load<Sprite>("Sprite/怪物icon/仙鹤");
		灵芝童 = Resources.Load<Sprite>("Sprite/怪物icon/灵芝童");
		蓬莱剑仙 = Resources.Load<Sprite>("Sprite/怪物icon/蓬莱剑仙");
		蓬莱岛主 = Resources.Load<Sprite>("Sprite/怪物icon/蓬莱岛主");
		山石精 = Resources.Load<Sprite>("Sprite/怪物icon/山石精");
		土蝼 = Resources.Load<Sprite>("Sprite/怪物icon/土蝼");
		五行山神 = Resources.Load<Sprite>("Sprite/怪物icon/五行山神");
		压山符灵 = Resources.Load<Sprite>("Sprite/怪物icon/压山符灵");
		野猪精 = Resources.Load<Sprite>("Sprite/怪物icon/野猪精");
		高才 = Resources.Load<Sprite>("Sprite/怪物icon/高才");
		高太公 = Resources.Load<Sprite>("Sprite/怪物icon/高太公");
		猪刚鬣 = Resources.Load<Sprite>("Sprite/怪物icon/猪刚鬣");
		莲花洞小妖 = Resources.Load<Sprite>("Sprite/怪物icon/莲花洞小妖");
		狐阿七 = Resources.Load<Sprite>("Sprite/怪物icon/狐阿七");
		银角大王 = Resources.Load<Sprite>("Sprite/怪物icon/银角大王");
		金角大王 = Resources.Load<Sprite>("Sprite/怪物icon/金角大王");
		女儿国兵 = Resources.Load<Sprite>("Sprite/怪物icon/女儿国兵");
		女儿国将 = Resources.Load<Sprite>("Sprite/怪物icon/女儿国将");
		女儿国太师 = Resources.Load<Sprite>("Sprite/怪物icon/女儿国太师");
		女儿国国王 = Resources.Load<Sprite>("Sprite/怪物icon/女儿国国王");
		火焰精 = Resources.Load<Sprite>("Sprite/怪物icon/火焰精");
		赤蛇 = Resources.Load<Sprite>("Sprite/怪物icon/赤蛇");
		红孩儿 = Resources.Load<Sprite>("Sprite/怪物icon/红孩儿");
		牛魔王 = Resources.Load<Sprite>("Sprite/怪物icon/牛魔王");
		芭蕉精 = Resources.Load<Sprite>("Sprite/怪物icon/芭蕉精");
		火焰童 = Resources.Load<Sprite>("Sprite/怪物icon/火焰童");
		铁扇侍女 = Resources.Load<Sprite>("Sprite/怪物icon/铁扇侍女");
		铁扇公主 = Resources.Load<Sprite>("Sprite/怪物icon/铁扇公主");
		流沙精 = Resources.Load<Sprite>("Sprite/怪物icon/流沙精");
		水鬼 = Resources.Load<Sprite>("Sprite/怪物icon/水鬼");
		水蛇妖 = Resources.Load<Sprite>("Sprite/怪物icon/水蛇妖");
		沙和尚 = Resources.Load<Sprite>("Sprite/怪物icon/沙和尚");
		假罗汉 = Resources.Load<Sprite>("Sprite/怪物icon/假罗汉");
		假金刚 = Resources.Load<Sprite>("Sprite/怪物icon/假金刚");
		loadedCount = 2500;
		if (onProgress != null) onProgress(loadedCount / totalItems);
		yield return null;
		黄眉童子 = Resources.Load<Sprite>("Sprite/怪物icon/黄眉童子");
		黄眉老祖 = Resources.Load<Sprite>("Sprite/怪物icon/黄眉老祖");
		青狮精手下 = Resources.Load<Sprite>("Sprite/怪物icon/青狮精手下");
		白象精手下 = Resources.Load<Sprite>("Sprite/怪物icon/白象精手下");
		大鹏金翅雕 = Resources.Load<Sprite>("Sprite/怪物icon/大鹏金翅雕");
		青狮精 = Resources.Load<Sprite>("Sprite/怪物icon/青狮精");
		牛头 = Resources.Load<Sprite>("Sprite/怪物icon/牛头");
		马面 = Resources.Load<Sprite>("Sprite/怪物icon/马面");
		判官 = Resources.Load<Sprite>("Sprite/怪物icon/判官");
		阎罗王 = Resources.Load<Sprite>("Sprite/怪物icon/阎罗王");
		天兵 = Resources.Load<Sprite>("Sprite/怪物icon/天兵");
		天将 = Resources.Load<Sprite>("Sprite/怪物icon/天将");
		守卫统领 = Resources.Load<Sprite>("Sprite/怪物icon/守卫统领");
		巨灵王 = Resources.Load<Sprite>("Sprite/怪物icon/巨灵王");
		瑶池仙女 = Resources.Load<Sprite>("Sprite/怪物icon/瑶池仙女");
		瑶池守卫 = Resources.Load<Sprite>("Sprite/怪物icon/瑶池守卫");
		仙女首领 = Resources.Load<Sprite>("Sprite/怪物icon/仙女首领");
		西王母 = Resources.Load<Sprite>("Sprite/怪物icon/西王母");
		执法天兵 = Resources.Load<Sprite>("Sprite/怪物icon/执法天兵");
		执法天将 = Resources.Load<Sprite>("Sprite/怪物icon/执法天将");
		斩妖剑侍 = Resources.Load<Sprite>("Sprite/怪物icon/斩妖剑侍");
		天刑星君 = Resources.Load<Sprite>("Sprite/怪物icon/天刑星君");
		天马精 = Resources.Load<Sprite>("Sprite/怪物icon/天马精");
		监丞侍卫 = Resources.Load<Sprite>("Sprite/怪物icon/监丞侍卫");
		弼马温 = Resources.Load<Sprite>("Sprite/怪物icon/弼马温");
		天马星君 = Resources.Load<Sprite>("Sprite/怪物icon/天马星君");
		桃园力士 = Resources.Load<Sprite>("Sprite/怪物icon/桃园力士");
		桃园仙女 = Resources.Load<Sprite>("Sprite/怪物icon/桃园仙女");
		蟠桃守卫 = Resources.Load<Sprite>("Sprite/怪物icon/蟠桃守卫");
		蟠桃树精 = Resources.Load<Sprite>("Sprite/怪物icon/蟠桃树精");
		炼丹道童 = Resources.Load<Sprite>("Sprite/怪物icon/炼丹道童");
		烧火道童 = Resources.Load<Sprite>("Sprite/怪物icon/烧火道童");
		兜率宫侍卫 = Resources.Load<Sprite>("Sprite/怪物icon/兜率宫侍卫");
		太上老君 = Resources.Load<Sprite>("Sprite/怪物icon/太上老君");
		紫微星侍 = Resources.Load<Sprite>("Sprite/怪物icon/紫微星侍");
		天罡星卒 = Resources.Load<Sprite>("Sprite/怪物icon/天罡星卒");
		北极星君 = Resources.Load<Sprite>("Sprite/怪物icon/北极星君");
		紫微大帝 = Resources.Load<Sprite>("Sprite/怪物icon/紫微大帝");
		镇殿守卫 = Resources.Load<Sprite>("Sprite/怪物icon/镇殿守卫");
		镇殿天将 = Resources.Load<Sprite>("Sprite/怪物icon/镇殿天将");
		九龙神卫 = Resources.Load<Sprite>("Sprite/怪物icon/九龙神卫");
		玉皇大帝 = Resources.Load<Sprite>("Sprite/怪物icon/玉皇大帝");
		登天石傀 = Resources.Load<Sprite>("Sprite/怪物icon/登天石傀");
		罡风精 = Resources.Load<Sprite>("Sprite/怪物icon/罡风精");
		雷劫之灵 = Resources.Load<Sprite>("Sprite/怪物icon/雷劫之灵");
		守天路神将 = Resources.Load<Sprite>("Sprite/怪物icon/守天路神将");
		欲念魅妖 = Resources.Load<Sprite>("Sprite/怪物icon/欲念魅妖");
		幻音雀 = Resources.Load<Sprite>("Sprite/怪物icon/幻音雀");
		贪欲魔 = Resources.Load<Sprite>("Sprite/怪物icon/贪欲魔");
		欲界天魔王 = Resources.Load<Sprite>("Sprite/怪物icon/欲界天魔王");
		色相天女 = Resources.Load<Sprite>("Sprite/怪物icon/色相天女");
		光音天众 = Resources.Load<Sprite>("Sprite/怪物icon/光音天众");
		形色尊者 = Resources.Load<Sprite>("Sprite/怪物icon/形色尊者");
		色界天主 = Resources.Load<Sprite>("Sprite/怪物icon/色界天主");
		虚灵 = Resources.Load<Sprite>("Sprite/怪物icon/虚灵");
		空无影 = Resources.Load<Sprite>("Sprite/怪物icon/空无影");
		太虚之魂 = Resources.Load<Sprite>("Sprite/怪物icon/太虚之魂");
		无色天祖 = Resources.Load<Sprite>("Sprite/怪物icon/无色天祖");
		梵天守卫 = Resources.Load<Sprite>("Sprite/怪物icon/梵天守卫");
		净居天人 = Resources.Load<Sprite>("Sprite/怪物icon/净居天人");
		善现尊者 = Resources.Load<Sprite>("Sprite/怪物icon/善现尊者");
		四梵天王 = Resources.Load<Sprite>("Sprite/怪物icon/四梵天王");
		清微仙童 = Resources.Load<Sprite>("Sprite/怪物icon/清微仙童");
		玄光玉女 = Resources.Load<Sprite>("Sprite/怪物icon/玄光玉女");
		玉清道卫 = Resources.Load<Sprite>("Sprite/怪物icon/玉清道卫");
		魔元始天尊 = Resources.Load<Sprite>("Sprite/怪物icon/魔元始天尊");
		禹余灵官 = Resources.Load<Sprite>("Sprite/怪物icon/禹余灵官");
		紫霞仙鹤 = Resources.Load<Sprite>("Sprite/怪物icon/紫霞仙鹤");
		上清剑侍 = Resources.Load<Sprite>("Sprite/怪物icon/上清剑侍");
		魔灵宝天尊 = Resources.Load<Sprite>("Sprite/怪物icon/魔灵宝天尊");
		大赤丹童 = Resources.Load<Sprite>("Sprite/怪物icon/大赤丹童");
		炉火精 = Resources.Load<Sprite>("Sprite/怪物icon/炉火精");
		太清护卫 = Resources.Load<Sprite>("Sprite/怪物icon/太清护卫");
		魔老子 = Resources.Load<Sprite>("Sprite/怪物icon/魔老子");
		弥罗侍卫 = Resources.Load<Sprite>("Sprite/怪物icon/弥罗侍卫");
		弥罗宫卫 = Resources.Load<Sprite>("Sprite/怪物icon/弥罗宫卫");
		混元道兵 = Resources.Load<Sprite>("Sprite/怪物icon/混元道兵");
		魔鸿钧 = Resources.Load<Sprite>("Sprite/怪物icon/魔鸿钧");
		混沌蠕虫 = Resources.Load<Sprite>("Sprite/怪物icon/混沌蠕虫");
		虚空螯虫 = Resources.Load<Sprite>("Sprite/怪物icon/混沌巨兽");
		虚空巨兽 = Resources.Load<Sprite>("Sprite/怪物icon/混沌守卫");
		混沌主宰 = Resources.Load<Sprite>("Sprite/怪物icon/混沌吞噬者");
		loadedCount = 2582;
		if (onProgress != null) onProgress(1f);
	}
}
