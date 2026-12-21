using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadWindow : MonoBehaviour
{
    public Slider loadSlider;
    public TextMeshProUGUI count;

    public IEnumerator PreloadAllPools()
    {
        yield return QueueController.S.Init怪物Queue();
        yield return QueueController.S.InitHeroSkill();
    }

    private void Start()
    {
        StartCoroutine(LoadAndPreload());
        loadSlider.onValueChanged.AddListener((value) =>
        {
            count.text = (int)(value * 100)+"%";
        });
    }

    private void OnEnable()
    {
        ObserverModuleManager.S.SendEvent("播放BGM",false);
    }

    private IEnumerator LoadAndPreload()
    {
        // 0. 先清掉内存里残留的战斗场景：从后台/未卸载状态直接开新战斗时，场上会同时存在
        //    两个同名 FightScene 和两个 FightController，InitRenWu 的数据会写进旧实例，
        //    等旧场景卸载后新实例字典全空，战斗里查英雄加成就会 KeyNotFoundException。
        //    卸载前必须按"退出战斗"同一套逻辑回收池化战斗对象：它们挂在 DontDestroyOnLoad 的
        //    QueueController 下，场景卸载带不走，上一局还活着的怪会继续打新一局的墙、
        //    飞行中的特效也会串进来（这就是"返回道场→再次挑战"这一场异常难的原因）。
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene 残留 = SceneManager.GetSceneAt(i);
            if (残留.name == "FightScene" && 残留.isLoaded)
            {
                QueueController.G()?.回收所有战斗对象();
                AsyncOperation 卸载 = SceneManager.UnloadSceneAsync(残留);
                while (卸载 != null && !卸载.isDone)
                {
                    yield return null;
                }
            }
        }

        // 1. 开始异步加载战斗场景
        AsyncOperation async = SceneManager.LoadSceneAsync("FightScene", LoadSceneMode.Additive);
        async.allowSceneActivation = false;

        // 2. 等待加载进度达到 0.9
        while (async.progress < 0.9f)
        {
            loadSlider.value = async.progress / 0.9f;
            yield return null;
        }

        loadSlider.value = 1f;

        // 3. 预热对象池
        yield return StartCoroutine(PreloadAllPools());

        Debug.Log("[诊断] 场景加载完成，激活 FightScene 前 frame=" + Time.frameCount);
        // 4. 允许激活，并等待场景真正加载完成
        async.allowSceneActivation = true;

        while (!async.isDone)
        {
            yield return null;
        }
        Debug.Log("[诊断] FightScene 激活完成 frame=" + Time.frameCount);

        // 5. 此时场景已加载完成，可以安全设置激活场景
        Scene fightScene = SceneManager.GetSceneByName("FightScene");
        if (fightScene.IsValid() && fightScene.isLoaded)
        {
            SceneManager.SetActiveScene(fightScene);
        }
        Debug.Log("[诊断] SetActiveScene(FightScene) 完成 frame=" + Time.frameCount);

        // 6. 任务已完成：卸载 LoadScene 自身，避免多次进战斗后叠加出多份 LoadWindow。
        //    对象池都挂在 DontDestroyOnLoad 的 QueueController 下，不受场景卸载影响；
        //    卸载会销毁本组件并中断协程，因此必须是最后一步，不能再 yield 等待。
        Scene loadScene = gameObject.scene;
        if (loadScene.IsValid() && loadScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(loadScene);
        }

        yield return null;
    }
}
