using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 矿工招募详情弹窗 : MonoBehaviour
{

    public Button 保存设置;
    public Button 重置Button;

    public Button 普通品质;
    public Button 稀有品质;
    public Button 罕见品质;
    public Button 神话品质;
    public Button 永恒品质;

    public TextMeshProUGUI 挖掘速度Text;
    public TextMeshProUGUI 固定收益Text;
    public TextMeshProUGUI 挖宝速度Text;
    public TextMeshProUGUI 成长速度Text;

    public Button 挖掘速度加1;
    public Button 挖掘速度加10;
    public Button 挖掘速度加100;
    public Button 挖掘速度加1000;
    public Button 挖掘速度减1;
    public Button 挖掘速度减10;
    public Button 挖掘速度减100;
    public Button 挖掘速度减1000;
    
    public Button 固定收益加1;
    public Button 固定收益加10;
    public Button 固定收益加100;
    public Button 固定收益加1000;
    public Button 固定收益减1;
    public Button 固定收益减10;
    public Button 固定收益减100;
    public Button 固定收益减1000;
    
    public Button 成长速度加1;
    public Button 成长速度加10;
    public Button 成长速度加100;
    public Button 成长速度加1000;
    public Button 成长速度减1;
    public Button 成长速度减10;
    public Button 成长速度减100;
    public Button 成长速度减1000;
    
    public Button 挖宝速度加1;
    public Button 挖宝速度加10;
    public Button 挖宝速度加100;
    public Button 挖宝速度加1000;
    public Button 挖宝速度减1;
    public Button 挖宝速度减10;
    public Button 挖宝速度减100;
    public Button 挖宝速度减1000;

    public GameObject 词条Content;
    public Button 删除Button;
    public TextMeshProUGUI 删除文字;
    public GameObject 不限词条提示;
    
    public Button 挖掘速度词条;
    public Button 固定收益词条;
    public Button 挖宝速度词条;
    public Button 成长速度词条;

    public Button 疾行矿工;
    public Button 多宝矿工;
    public Button 秀灵矿工;
    public Button 守脉矿工;
    public Button 全脉矿工;

    public Button maskButton;
    public Button 关闭Button;

    private void OnEnable()
    {
        Show词条();
        Show品质();
        Show数值();
        Set矿工类型();
    }

    private void Start()
    {
       
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        保存设置.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        重置Button.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募白 = false;
            PlayerData.S.自动招募蓝 = false;
            PlayerData.S.自动招募橙 = false;
            PlayerData.S.自动招募红 = false;
            PlayerData.S.自动招募彩 = false;

            PlayerData.S.自动招募挖掘速度 = 0;
            PlayerData.S.自动招募挖宝速度 = 0;
            PlayerData.S.自动招募成长速度 = 0;
            PlayerData.S.自动招募固定收益 = 0;
           
            PlayerData.S.自动招募矿工词条.Clear();
            PlayerData.S.自动招募疾行 = false;
            PlayerData.S.自动招募多宝 = false;
            PlayerData.S.自动招募守脉 = false;
            PlayerData.S.自动招募秀灵 = false;
            PlayerData.S.自动招募全脉 = false;
            Show词条();
            Show品质();
            Show数值();
            Set矿工类型();
        });
        if (关闭Button != null)
        {
            关闭Button.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        挖掘速度词条.onClick.AddListener(() =>
        {
            if (PlayerData.S.自动招募矿工词条.Count >= 4)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多4个矿工词条");
                return;
            }
            PlayerData.S.自动招募矿工词条.Add(矿工词条类型.百分比加挖掘速度);
            Show词条();
        });
        
        挖宝速度词条.onClick.AddListener(() =>
        {
            if (PlayerData.S.自动招募矿工词条.Count >= 4)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多4个矿工词条");
                return;
            }
            PlayerData.S.自动招募矿工词条.Add(矿工词条类型.百分比加挖宝速度);
            Show词条();
        });
        
        成长速度词条.onClick.AddListener(() =>
        {
            if (PlayerData.S.自动招募矿工词条.Count >= 4)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多4个矿工词条");
                return;
            }
            PlayerData.S.自动招募矿工词条.Add(矿工词条类型.百分比加成长速度);
            Show词条();
        });
        
        固定收益词条.onClick.AddListener(() =>
        {
            if (PlayerData.S.自动招募矿工词条.Count >= 4)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多4个矿工词条");
                return;
            }
            PlayerData.S.自动招募矿工词条.Add(矿工词条类型.百分比加固定收益);
            Show词条();
        });
        普通品质.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募白 = !PlayerData.S.自动招募白;
            Show品质();
        });
        永恒品质.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募彩 = !PlayerData.S.自动招募彩;
            Show品质();
        });
        稀有品质.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募蓝 = !PlayerData.S.自动招募蓝;
            Show品质();
        });
        罕见品质.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募橙 = !PlayerData.S.自动招募橙;
            Show品质();
        });
        神话品质.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募红 = !PlayerData.S.自动招募红;
            Show品质();
        });
        疾行矿工.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募疾行 = !PlayerData.S.自动招募疾行;
            Set矿工类型();
        });
        守脉矿工.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募守脉 = !PlayerData.S.自动招募守脉;
            Set矿工类型();
        });
        全脉矿工.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募全脉 = !PlayerData.S.自动招募全脉;
            Set矿工类型();
        });
        秀灵矿工.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募秀灵 = !PlayerData.S.自动招募秀灵;
            Set矿工类型();
        });
        多宝矿工.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募多宝 = !PlayerData.S.自动招募多宝;
            Set矿工类型();
        });
        
        挖掘速度加1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 += 1;
            Show数值();
        });
        挖掘速度加10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 += 10;
            Show数值();
        });
        挖掘速度加100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 += 100;
            Show数值();
        });
        挖掘速度加1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 += 1000;
            Show数值();
        });
        
        
        挖掘速度减1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 -= 1;
            PlayerData.S.自动招募挖掘速度 = Math.Max(0, PlayerData.S.自动招募挖掘速度);
            Show数值();
        });
        挖掘速度减10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 -= 10;
            PlayerData.S.自动招募挖掘速度 = Math.Max(0, PlayerData.S.自动招募挖掘速度);
            Show数值();
        });
        挖掘速度减100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 -= 100;
            PlayerData.S.自动招募挖掘速度 = Math.Max(0, PlayerData.S.自动招募挖掘速度);
            Show数值();
        });
        挖掘速度减1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖掘速度 -= 1000;
            PlayerData.S.自动招募挖掘速度 = Math.Max(0, PlayerData.S.自动招募挖掘速度);
            Show数值();
        });
        
        
        
        固定收益加1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 += 1;
            Show数值();
        });
        固定收益加10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 += 10;
            Show数值();
        });
        固定收益加100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 += 100;
            Show数值();
        });
        固定收益加1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 += 1000;
            Show数值();
        });
        
        
        固定收益减1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 -= 1;
            PlayerData.S.自动招募固定收益 = Math.Max(0, PlayerData.S.自动招募固定收益);
            Show数值();
        });
        固定收益减10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 -= 10;
            PlayerData.S.自动招募固定收益 = Math.Max(0, PlayerData.S.自动招募固定收益);
            Show数值();
        });
        固定收益减100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 -= 100;
            PlayerData.S.自动招募固定收益 = Math.Max(0, PlayerData.S.自动招募固定收益);
            Show数值();
        });
        固定收益减1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募固定收益 -= 1000;
            PlayerData.S.自动招募固定收益 = Math.Max(0, PlayerData.S.自动招募固定收益);
            Show数值();
        });
        
        成长速度加1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 += 1;
            Show数值();
        });
        成长速度加10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 += 10;
            Show数值();
        });
        成长速度加100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 += 100;
            Show数值();
        });
        成长速度加1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 += 1000;
            Show数值();
        });
        
        
        成长速度减1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 -= 1;
            PlayerData.S.自动招募成长速度 = Math.Max(0, PlayerData.S.自动招募成长速度);
            Show数值();
        });
        成长速度减10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 -= 10;
            PlayerData.S.自动招募成长速度 = Math.Max(0, PlayerData.S.自动招募成长速度);
            Show数值();
        });
        成长速度减100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 -= 100;
            PlayerData.S.自动招募成长速度 = Math.Max(0, PlayerData.S.自动招募成长速度);
            Show数值();
        });
        成长速度减1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募成长速度 -= 1000;
            PlayerData.S.自动招募成长速度 = Math.Max(0, PlayerData.S.自动招募成长速度);
            Show数值();
        });
        
        
        
        挖宝速度加1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 += 1;
            Show数值();
        });
        挖宝速度加10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 += 10;
            Show数值();
        });
        挖宝速度加100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 += 100;
            Show数值();
        });
        挖宝速度加1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 += 1000;
            Show数值();
        });
        
        
        挖宝速度减1.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 -= 1;
            PlayerData.S.自动招募挖宝速度 = Math.Max(0, PlayerData.S.自动招募挖宝速度);
            Show数值();
        });
        挖宝速度减10.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 -= 10;
            PlayerData.S.自动招募挖宝速度 = Math.Max(0, PlayerData.S.自动招募挖宝速度);
            Show数值();
        });
        挖宝速度减100.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 -= 100;
            PlayerData.S.自动招募挖宝速度 = Math.Max(0, PlayerData.S.自动招募挖宝速度);
            Show数值();
        });
        挖宝速度减1000.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募挖宝速度 -= 1000;
            PlayerData.S.自动招募挖宝速度 = Math.Max(0, PlayerData.S.自动招募挖宝速度);
            Show数值();
        });
        
        删除Button.onClick.AddListener(() =>
        {
            PlayerData.S.自动招募矿工词条.RemoveAt(PlayerData.S.自动招募矿工词条.Count-1);
            Show词条();
        });
    }

    public void Show品质()
    {
        普通品质.image.sprite = PlayerData.S.自动招募白 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        稀有品质.image.sprite = PlayerData.S.自动招募蓝 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        罕见品质.image.sprite = PlayerData.S.自动招募橙 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        神话品质.image.sprite = PlayerData.S.自动招募红 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        永恒品质.image.sprite = PlayerData.S.自动招募彩 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
    }

    public void Show数值()
    {
        挖掘速度Text.text = PlayerData.S.自动招募挖掘速度.ToString();
        挖宝速度Text.text = PlayerData.S.自动招募挖宝速度.ToString();
        成长速度Text.text = PlayerData.S.自动招募成长速度.ToString();
        固定收益Text.text = PlayerData.S.自动招募固定收益.ToString();
    }

    public void Show词条()
    {
        foreach (Transform item in 词条Content.transform)
        {
            Destroy(item.gameObject);
        }

        int 个数 = PlayerData.S.自动招募矿工词条.Count;
        if (不限词条提示 != null) 不限词条提示.SetActive(个数 == 0);
        if (删除Button != null)
        {
            删除Button.interactable = 个数 > 0;
            删除Button.image.sprite = 个数 > 0 ? ResourcesConfig.灵矿场删除亮 : ResourcesConfig.灵矿场删除暗;
        }
        if (删除文字 != null) 删除文字.color = 个数 > 0 ? new Color(1f, 0.94f, 0.82f) : new Color(0.47f, 0.47f, 0.42f);

        foreach (var item in PlayerData.S.自动招募矿工词条)
        {
            var 词条 = Instantiate(Resources.Load("Prefabs/Window/灵矿场/矿工招募词条item"), 词条Content.transform)
                .GetComponent<矿工招募词条item>();
            词条.矿工词条类型 = item;
            词条.可交互 = false;
            词条.SetItem();
        }
    }

    public void Set矿工类型()
    {
        疾行矿工.image.sprite = PlayerData.S.自动招募疾行 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        多宝矿工.image.sprite = PlayerData.S.自动招募多宝 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        秀灵矿工.image.sprite = PlayerData.S.自动招募秀灵 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        守脉矿工.image.sprite = PlayerData.S.自动招募守脉 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
        全脉矿工.image.sprite = PlayerData.S.自动招募全脉 ? ResourcesConfig.灵矿场勾选框亮 : ResourcesConfig.灵矿场勾选框暗;
    }
}
