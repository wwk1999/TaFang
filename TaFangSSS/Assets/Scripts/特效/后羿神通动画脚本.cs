using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Spine;
using Spine.Unity;
using UnityEngine;

public class 后羿神通动画脚本 : MonoBehaviour
{
    public GameObject obj;
    public SkeletonAnimation spine;
    public string spine动画名;
    public string spine事件帧名1;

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
        if (spine != null && !string.IsNullOrEmpty(spine动画名))
        {
            spine.AnimationState.ClearTracks();
            spine.Skeleton.SetupPose();
            spine.AnimationState.SetAnimation(0, spine动画名, false);
        }
    }

    private void OnSpineEvent(TrackEntry trackEntry, Spine.Event e)
    {
        
        if (e.Data.Name == spine事件帧名1)
        {
            发射后羿神通();
        }
    }
    
    private void OnSpineComplete(TrackEntry trackEntry)
    {
        Hide();
    }
    public void Hide()
    {
        obj.SetActive(false);
    }
    public void 发射后羿神通()
    {
        ObserverModuleManager.S.SendEvent("发射后羿神通");
    }
}
