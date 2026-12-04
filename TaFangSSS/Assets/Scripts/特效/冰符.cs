using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Spine;
using Spine.Unity;
using UnityEngine;

public class 冰符 : MonoBehaviour
{
    public 冰符动画脚本 脚本;
    public HeroType HeroType;
    private Vector2 原始scale=Vector2.one;
    public Animator anim;
    public bool 是否神通 = false;
    public SkeletonAnimation spine;
    public string spine动画名;
    public string spine事件帧名1;
    public string spine事件帧名2;
    public string spine事件帧名3;
    public string audio事件帧名;
    public string 改变位置事件帧名1;
    public string 改变位置事件帧名2;
    public string 改变位置事件帧名3;
    public string 改变位置事件帧名4;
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
        // 对象池复用时确保子对象(sprite)是激活状态，并强制动画从0帧重新播放
        if (脚本 != null)
        {
            脚本.gameObject.SetActive(true);
            if (spine != null && !string.IsNullOrEmpty(spine动画名))
            {
                spine.AnimationState.ClearTracks();
                spine.Skeleton.SetupPose();
                spine.AnimationState.SetAnimation(0, spine动画名, false);
            }
            else if (anim != null)
            {
                anim.Rebind();
                anim.Update(0f);
                if (anim.runtimeAnimatorController != null && anim.runtimeAnimatorController.animationClips != null && anim.runtimeAnimatorController.animationClips.Length > 0)
                    anim.Play(anim.runtimeAnimatorController.animationClips[0].name, -1, 0f);
            }
        }
        float 目标scale = 1;
        if (是否神通) return;
        switch (HeroType)
        {
            case HeroType.常羲:
                目标scale = 英雄星级属性.常曦效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(HeroType.常羲))
                {
                    目标scale *= (1f + FightController.S.英雄技能树属性[HeroType.常羲].效果范围 / 100f);
                }

                break;
            case HeroType.羲和:
                目标scale = 英雄星级属性.羲和效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(HeroType.羲和))
                {
                    目标scale *= (1f + FightController.S.英雄技能树属性[HeroType.羲和].效果范围 / 100f);
                }
                break;
        }

        transform.localScale = new Vector3(原始scale.x * 目标scale, 原始scale.y * 目标scale, 1);
    }
    
    private void OnSpineEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (脚本 == null) return;
        if (e.Data.Name == 改变位置事件帧名1||e.Data.Name == 改变位置事件帧名2||e.Data.Name == 改变位置事件帧名3||e.Data.Name == 改变位置事件帧名4)
        {
            脚本.改变到随机怪物位置();
        }

        if (e.Data.Name == audio事件帧名)
        {
            switch (HeroType)
            {
                case HeroType.羲和:
                    脚本.播放羲和音效();
                    break;
                case HeroType.常羲:
                    脚本.播放常曦音效();
                    break;
                case HeroType.盘古:
                    脚本.播放盘古音效();
                    break;
            }
        }
        if (e.Data.Name == spine事件帧名1)
        {
            脚本.CheckCollisionWithMonsters1();
        }
        if(e.Data.Name == spine事件帧名2)
        {
            脚本.CheckCollisionWithMonsters2();
        }
        if(e.Data.Name == spine事件帧名3)
        {
            脚本.CheckCollisionWithMonsters3();
        }
    }
    
    private void OnSpineComplete(TrackEntry trackEntry)
    {
        脚本.Hide();
    }
}
