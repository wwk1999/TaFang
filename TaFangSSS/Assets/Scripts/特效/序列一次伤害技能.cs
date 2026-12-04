using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Spine;
using Spine.Unity;
using UnityEngine;

public class 序列一次伤害技能 : MonoBehaviour
{
    public 序列一次伤害动画脚本 脚本;
    private Vector2 原始scale=Vector2.one;
    public HeroType heroType;
    public Animator anim;
    public bool 是否神通=false;
    public SkeletonAnimation spine;
    public string spine动画名;
    public string spine事件帧名;

    private void Start()
    {
        if (spine != null && !string.IsNullOrEmpty(spine动画名))
        {
            spine.AnimationState.Event += OnSpineEvent;
            spine.AnimationState.Complete += OnSpineEnd;
        }
    }

    private void OnDestroy()
    {
        if (spine != null && !string.IsNullOrEmpty(spine动画名))
        {
            spine.AnimationState.Event -= OnSpineEvent;
            spine.AnimationState.Complete -= OnSpineEnd;
        }
    }

    private void OnSpineEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (e.Data.Name != spine事件帧名) return;
        if (脚本 == null) return;
        // 事件帧命中：两段抓痕范围同时结算伤害（与 Animator 两个碰撞事件的判定一致）
        脚本.CheckCollisionWithMonsters();
        switch (heroType)
        {
            case HeroType.碧霄:
               脚本.播放碧霄音效();
                break;
            case HeroType.琼霄:
                脚本.播放琼霄音效();
                break;
            case HeroType.河伯:
                脚本.播放河伯音效1();
                break;
            case HeroType.龟丞相:
                脚本.播放龟丞相音效();
                break;
            case HeroType.嫦娥:
                脚本.播放嫦娥音效();
                break;
            case HeroType.玄女:
                脚本.播放玄女音效();
                break;
            case HeroType.雷震子:
                脚本.播放雷震子音效();
                break;
        }
    }
    
    private void OnSpineEnd(TrackEntry trackEntry)
    {
        脚本.Hide();
    }

    private void OnEnable()
    {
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
        脚本.HeroType = heroType;
        if (是否神通)
        {
            return;
        }
        switch (heroType)
        {
            // 特效的 heroType 是神通模板英雄，可能并未上场（Entrance 只为出战英雄填充 英雄技能树属性），
            // 未上场时按 效果范围=0 处理，避免裸索引器抛 KeyNotFoundException（与 冰符/普通魔法弹 同款写法）
            case HeroType.河伯:
                目标scale = 英雄星级属性.河伯效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(heroType))
                    目标scale *= (1f + FightController.S.英雄技能树属性[heroType].效果范围 / 100f);
                break;
            case HeroType.嫦娥:
                目标scale = 英雄星级属性.嫦娥效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(heroType))
                    目标scale *= (1f + FightController.S.英雄技能树属性[heroType].效果范围 / 100f);
                break;
            case HeroType.雷震子:
                目标scale = 英雄星级属性.雷震子效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(heroType))
                    目标scale *= (1f + FightController.S.英雄技能树属性[heroType].效果范围 / 100f);

                break;
            case HeroType.碧霄:
                目标scale = 英雄星级属性.碧霄效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(heroType))
                    目标scale *= (1f + FightController.S.英雄技能树属性[heroType].效果范围 / 100f);

                break;
            case HeroType.琼霄:
                目标scale = 英雄星级属性.琼霄效果范围;
                break;
            case HeroType.玄女:
                目标scale = 英雄星级属性.玄女效果范围;
                if (FightController.S.英雄技能树属性.ContainsKey(heroType))
                    目标scale *= (1f + FightController.S.英雄技能树属性[heroType].效果范围 / 100f);
                break;
        }
        gameObject.transform.localScale = new Vector3(原始scale.x * 目标scale, 原始scale.y * 目标scale, 1);
    }
}
