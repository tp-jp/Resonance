using UnityEngine;
using UnityEngine.Audio;

namespace TpLab.Resonance.Editor
{
    /// <summary>
    /// 音の定義を表すクラス。
    /// </summary>
    [CreateAssetMenu(fileName = "AudioDefinition", menuName = "TpLab/Audio/Audio Definition")]
    public class AudioDefinition : ScriptableObject
    {
        [SerializeField]
        AudioClip clip;

        [SerializeField]
        AudioMixerGroup outputAudioMixerGroup;

        [SerializeField]
        bool mute;

        [SerializeField]
        bool bypassEffects;

        [SerializeField]
        bool bypassListenerEffects;

        [SerializeField]
        bool bypassReverbZones;

        [SerializeField]
        bool playOnAwake;

        [SerializeField]
        bool loop;

        [SerializeField]
        [Range(0f, 1f)]
        float volume = 1f;

        [SerializeField]
        [Range(-3f, 3f)]
        float pitch = 1f;

        [SerializeField]
        [Range(-1f, 1f)]
        float stereoPan;

        [SerializeField]
        [Range(0f, 1f)]
        float spatialBlend = 1f;

        [SerializeField]
        [Range(0f, 1.1f)]
        float reverbZoneMix = 1f;

        [SerializeField]
        [Range(0, 256)]
        int priority = 128;

        [SerializeField]
        [Range(0f, 5f)]
        float dopplerLevel = 1f;

        [SerializeField]
        [Range(0f, 360f)]
        float spread;

        [SerializeField]
        AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;

        [SerializeField]
        float minDistance = 1f;

        [SerializeField]
        float maxDistance = 500f;

        [SerializeField]
        AnimationCurve customRolloffCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        [SerializeField]
        AnimationCurve spatialBlendCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

        [SerializeField]
        AnimationCurve reverbZoneMixCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

        [SerializeField]
        AnimationCurve spreadCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

        public AudioClip Clip => clip;
        public AudioMixerGroup OutputAudioMixerGroup => outputAudioMixerGroup;
        public bool Mute => mute;
        public bool BypassEffects => bypassEffects;
        public bool BypassListenerEffects => bypassListenerEffects;
        public bool BypassReverbZones => bypassReverbZones;
        public bool PlayOnAwake => playOnAwake;
        public bool Loop => loop;
        public float Volume => volume;
        public float Pitch => pitch;
        public float StereoPan => stereoPan;
        public float SpatialBlend => spatialBlend;
        public float ReverbZoneMix => reverbZoneMix;
        public int Priority => priority;
        public float DopplerLevel => dopplerLevel;
        public float Spread => spread;
        public AudioRolloffMode RolloffMode => rolloffMode;
        public float MinDistance => minDistance;
        public float MaxDistance => maxDistance;
        public AnimationCurve CustomRolloffCurve => customRolloffCurve;
        public AnimationCurve SpatialBlendCurve => spatialBlendCurve;
        public AnimationCurve ReverbZoneMixCurve => reverbZoneMixCurve;
        public AnimationCurve SpreadCurve => spreadCurve;

        void OnValidate()
        {
            minDistance = Mathf.Max(0f, minDistance);
            maxDistance = Mathf.Max(minDistance, maxDistance);
        }
    }
}