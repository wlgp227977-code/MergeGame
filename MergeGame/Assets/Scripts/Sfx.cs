using UnityEngine;

/// <summary>
/// 효과음 (#89): 버튼 hover·click, 블록 drop, 게임오버, 머지(#91), 블록 깨짐(#119)을 한 AudioSource로 겹쳐 재생한다.
/// 곡은 셋업(MergeGame > Setup SFX)이 시작화면·게임 씬의 "SFX" 오브젝트에 연결한다.
/// 씬을 넘어가도 살아 있어 GAME START를 누른 소리가 씬 전환에 끊기지 않는다. 먼저 생긴 하나만 남긴다.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class Sfx : MonoBehaviour
{
    public enum Sound { Hover, Click, Drop, GameOver, Merge, Break }

    [SerializeField] AudioClip hover;
    [SerializeField] AudioClip click;
    [SerializeField] AudioClip drop;
    [SerializeField] AudioClip gameOver;
    [Tooltip("두 블록이 머지될 때 (#91)")]
    [SerializeField] AudioClip merge;
    [Tooltip("블록이 하중으로 깨질 때 (#119). 비워 두면 게임오버 소리를 대신 쓴다")]
    [SerializeField] AudioClip breakClip;

    [Tooltip("효과음 음량")]
    [Range(0f, 1f)]
    [SerializeField] float volume = 0.8f;

    static Sfx instance;
    AudioSource source;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // 카메라 위치와 상관없이 같은 크기로 들리게 한다
        source.ignoreListenerPause = true;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    /// <summary>효과음을 한 번 재생한다. 씬에 Sfx가 없거나 곡이 비어 있으면 아무것도 하지 않는다.</summary>
    public static void Play(Sound sound)
    {
        if (instance == null) return;
        var clip = instance.Get(sound);
        if (clip != null) instance.source.PlayOneShot(clip, instance.volume * VolumeSettings.SfxOutput); // Options 효과음 볼륨(#95), 전체 뮤트(#149)면 0
    }

    AudioClip Get(Sound sound) => sound switch
    {
        Sound.Hover => hover,
        Sound.Click => click,
        Sound.Drop => drop,
        Sound.GameOver => gameOver,
        Sound.Merge => merge,
        Sound.Break => breakClip != null ? breakClip : gameOver, // 전용 곡이 정해질 때까지 게임오버 소리로 임시 대체
        _ => null,
    };
}
