using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 装备item : MonoBehaviour
{
  public Button bgButton;
  public Image bg;
  public Image image;
  public TextMeshProUGUI Name;
  public TextMeshProUGUI Level;
  [NonSerialized]public EquipType EquipType;

  private void Start()
  {
    bgButton.onClick.AddListener(() =>
    {
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.按钮点击);
    });
  }

  public void SetItem()
  {
    QualityType quality=EquipConfig.GetEquipQuality(PlayerData.S.EquipLevelDic[EquipType]);
    bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(quality);
    image.sprite=ResourcesConfig.GetEquipSprite(EquipType,quality);
    Level.text=PlayerData.S.EquipLevelDic[EquipType].ToString();
    switch (EquipType)
    {
      case EquipType.衣服:
        Name.text = 多语言Config.Get多语言(51);
        break;
      case EquipType.头盔:
        Name.text = 多语言Config.Get多语言(52);
        break;
      case EquipType.鞋子:
        Name.text = 多语言Config.Get多语言(55);
        break;
      case EquipType.护手:
        Name.text = 多语言Config.Get多语言(57);
        break;
      case EquipType.戒指:
        Name.text = 多语言Config.Get多语言(56);
        break;
      case EquipType.项链:
        Name.text = 多语言Config.Get多语言(53);
        break;
    }
  }
}
