using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This project's sounds are imported with "Preload Audio Data" off, so Unity would load each one
/// the first time it plays, which can delay or hitch that first play (e.g. the sea monster's warning).
/// Scripts call this at scene start to load their clips up front.
/// </summary>
public static class AudioPreload
{
    public static void Load(IEnumerable<AudioClip> clips)
    {
        foreach (var clip in clips)
        {
            if (clip == null || clip.loadType == AudioClipLoadType.Streaming) continue;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }
    }

    public static void Load(params AudioClip[] clips) => Load((IEnumerable<AudioClip>)clips);
}
