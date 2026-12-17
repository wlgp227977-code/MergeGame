using System;
using UnityEngine;

/// <summary>
/// 배경음악·효과음 전체 볼륨 (#95). 0~1 배율로, BgmPlayer·Sfx가 자기 음량에 곱해 쓴다.
/// Options 팝업이 슬라이더를 움직이는 동안 바로 반영(미리 듣기)하고, SAVE면 저장, CANCEL이면 저장된 값으로 되돌린다.
/// </summary>
public static class VolumeSettings
{
    const string BgmKey = "BgmVolume";
    const string SfxKey = "SfxVolume";
    const string MutedKey = "MuteAll";
    const float DefaultVolume = 1f;

    static bool loaded;
    static float bgm;
    static float sfx;
    static bool muted;

    /// <summary>볼륨 값이 바뀔 때마다 (미리 듣기 포함) 알린다.</summary>
    public static event Action Changed;

    public static float Bgm
    {
        get { EnsureLoaded(); return bgm; }
        set { EnsureLoaded(); bgm = Mathf.Clamp01(value); Changed?.Invoke(); }
    }

    public static float Sfx
    {
        get { EnsureLoaded(); return sfx; }
        set { EnsureLoaded(); sfx = Mathf.Clamp01(value); Changed?.Invoke(); }
    }

    /// <summary>전체 뮤트 (#149). 켜면 슬라이더 값은 그대로 두고 배경음악·효과음 모두 소리를 0으로 낸다.</summary>
    public static bool Muted
    {
        get { EnsureLoaded(); return muted; }
        set { EnsureLoaded(); muted = value; Changed?.Invoke(); }
    }

    /// <summary>실제로 낼 배경음악 배율: 뮤트면 0.</summary>
    public static float BgmOutput => Muted ? 0f : Bgm;

    /// <summary>실제로 낼 효과음 배율: 뮤트면 0.</summary>
    public static float SfxOutput => Muted ? 0f : Sfx;

    /// <summary>지금 값을 저장한다.</summary>
    public static void Save()
    {
        EnsureLoaded();
        PlayerPrefs.SetFloat(BgmKey, bgm);
        PlayerPrefs.SetFloat(SfxKey, sfx);
        PlayerPrefs.SetInt(MutedKey, muted ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>저장하지 않은 변경을 버리고 마지막으로 저장한 값으로 되돌린다.</summary>
    public static void Revert()
    {
        Load();
        Changed?.Invoke();
    }

    static void EnsureLoaded()
    {
        if (!loaded) Load();
    }

    static void Load()
    {
        bgm = Mathf.Clamp01(PlayerPrefs.GetFloat(BgmKey, DefaultVolume));
        sfx = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, DefaultVolume));
        muted = PlayerPrefs.GetInt(MutedKey, 0) != 0;
        loaded = true;
    }

    // 도메인 리로드를 끈 에디터에서도 플레이할 때마다 저장값부터 다시 읽게 한다
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        loaded = false;
        Changed = null;
    }
}
