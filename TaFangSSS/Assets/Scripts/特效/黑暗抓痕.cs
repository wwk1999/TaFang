using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Spine;
using Spine.Unity;
using UnityEngine;

public class 黑暗抓痕 : MonoBehaviour
{
    public 黑暗抓痕动画脚本 脚本;
    public HeroType  HeroType;
    private Vector2 原始scale=new Vector2(1f,1f);
    public Animator anim;
    public SkeletonAnimation spine;
    public string spine动画名;
    public string spine事件帧名1;
    public string spine事件帧名2;
    private void Start()
    {
        if (spine != null)
        {
            spine.AnimationState.Event += OnSpineEvent;
            spine.AnimationState.Complete += OnSpineComplete;
        }
    }
    private void OnDestroy()
    {
        if (spine != null)
        {
            spine.AnimationState.Event -= OnSpineEvent;
            spine.AnimationState.Complete -= OnSpineComplete;
        }
    }
    private void OnEnable()
    {
        脚本.heroType = HeroType;
        // 对象池复用时确保子对象(sprite)是激活状态，并强制动画从0帧重新播放
        if (spine != null && !string.IsNullOrEmpty(spine动画名))
        {
            spine.AnimationState.ClearTracks();
            spine.Skeleton.SetupPose();
            spine.AnimationState.SetAnimation(0, spine动画名, false);
        }
        else if (脚本 != null)
        {
            脚本.gameObject.SetActive(true);
            if (anim != null)
            {
                anim.Rebind();
                anim.Update(0f);
                if (anim.runtimeAnimatorController != null && anim.runtimeAnimatorController.animationClips != null && anim.runtimeAnimatorController.animationClips.Length > 0)
                    anim.Play(anim.runtimeAnimatorController.animationClips[0].name, -1, 0f);
            }
        }
        float 目标scale = 1;
        switch (HeroType)
        {
            case HeroType.广目天王:
                目标scale = 英雄星级属性.广目天王效果范围;
                break;
            case HeroType.哪吒:
                目标scale = 英雄星级属性.哪吒效果范围;
                break;
            case HeroType.牛魔王:
                目标scale = 英雄星级属性.牛魔王效果范围;
                break;
        }

        transform.localScale = new Vector3(原始scale.x * 目标scale, 原始scale.y * 目标scale, 1);
    }

 

    private void OnSpineEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (脚本 == null) return;
        if (e.Data.Name == spine事件帧名1)
        {
            switch (HeroType)
            {
                case HeroType.广目天王:
                    脚本.播放广木天王音效();
                    break;
                case HeroType.牛魔王:
                    脚本.播放牛魔王音效();
                    break;
            }
            脚本.CheckCollisionWithMonsters1();
        }
        if(e.Data.Name == spine事件帧名2)
        {
            switch (HeroType)
            {
                case HeroType.广目天王:
                    脚本.播放广木天王音效();
                    break;
                case HeroType.牛魔王:
                    脚本.播放牛魔王音效();
                    break;
            }
            脚本.CheckCollisionWithMonsters2();
        }
    }
    
    private void OnSpineComplete(TrackEntry trackEntry)
    {
        脚本.Hide();
    }
}
