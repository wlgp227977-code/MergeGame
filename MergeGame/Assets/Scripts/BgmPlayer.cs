using UnityEngine;

/// <summary>
/// 씬 배경음악 (#87): 씬이 열리면 연결된 곡을 처음부터 반복 재생한다.
/// 시작화면은 City 04, 게임화면은 CHIPTUNE 곡을 셋업(MergeGame > Setup BGM)이 연결한다.
/// 곡이 비어 있으면 아무것도 틀지 않는다.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BgmPlayer : MonoBehaviour
{
    [Tooltip("반복 재생할 배경음악")]
    [SerializeField] AudioClip clip;

    [Tooltip("배경음악 음량. 효과음보다 작게 깔리도록 낮게 둔다")]
    [Range(0f, 1f)]
    [SerializeField] float volume = 0.5f;

    AudioSource source;

    void Awake()
    {
        if (clip == null) return;

        source = GetComponent<AudioSource>();
        source.clip = clip;
        ApplyVolume();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 카메라 위치와 상관없이 같은 크기로 들리게 한다
        source.ignoreListenerPause = true;
        source.Play();
        VolumeSettings.Changed += ApplyVolume;
    }

    void OnDestroy() => VolumeSettings.Changed -= ApplyVolume;

    // Options의 배경음악 볼륨(#95)을 곱한다. 슬라이더를 움직이는 동안 바로 들린다.
    void ApplyVolume()
    {
        if (source != null) source.volume = volume * VolumeSettings.BgmOutput; // 전체 뮤트(#149)면 0
    }
}
