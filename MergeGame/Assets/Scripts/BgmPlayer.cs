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

    void Awake()
    {
        if (clip == null) return;

        var source = GetComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 카메라 위치와 상관없이 같은 크기로 들리게 한다
        source.ignoreListenerPause = true;
        source.Play();
    }
}
