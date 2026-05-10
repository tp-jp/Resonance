using UnityEngine;
using UnityEngine.Audio;

namespace Editor
{
    [CreateAssetMenu(fileName = "AudioDefinition", menuName = "TpLab/Audio/Audio Definition")]
    public class AudioDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        string key;

        [Header("Clip")]
        [SerializeField]
        AudioClip clip;

        [SerializeField]
        AudioMixerGroup outputAudioMixerGroup;

        [Header("Playback")]
        [SerializeField]
        bool loop;

        [SerializeField]
        [Range(0f, 1f)]
        float volume = 1f;

        [SerializeField]
        [Range(-3f, 3f)]
        float pitch = 1f;

        [SerializeField]
        [Range(0, 256)]
        int priority = 128;

        [Header("3D Sound Settings")]
        [SerializeField]
        [Range(0f, 1f)]
        float spatialBlend = 1f;

        [SerializeField]
        AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;

        [SerializeField]
        float minDistance = 1f;

        [SerializeField]
        float maxDistance = 15f;

        [SerializeField]
        [Range(0f, 360f)]
        float spread;

        [SerializeField]
        [Range(0f, 5f)]
        float dopplerLevel = 1f;

        [SerializeField]
        [Range(0f, 1.1f)]
        float reverbZoneMix = 1f;

        [Header("Custom Curves")]
        [SerializeField]
        AnimationCurve customRolloffCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        [SerializeField]
        AnimationCurve spatialBlendCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        [SerializeField]
        AnimationCurve spreadCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

        [SerializeField]
        AnimationCurve reverbZoneMixCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

        public string Key => key;
        public AudioClip Clip => clip;
        public AudioMixerGroup OutputAudioMixerGroup => outputAudioMixerGroup;
        public bool Loop => loop;
        public float Volume => volume;
        public float Pitch => pitch;
        public int Priority => priority;
        public float SpatialBlend => spatialBlend;
        public AudioRolloffMode RolloffMode => rolloffMode;
        public float MinDistance => minDistance;
        public float MaxDistance => maxDistance;
        public float Spread => spread;
        public float DopplerLevel => dopplerLevel;
        public float ReverbZoneMix => reverbZoneMix;
        public AnimationCurve CustomRolloffCurve => customRolloffCurve;
        public AnimationCurve SpatialBlendCurve => spatialBlendCurve;
        public AnimationCurve SpreadCurve => spreadCurve;
        public AnimationCurve ReverbZoneMixCurve => reverbZoneMixCurve;

#if UNITY_EDITOR
        void Reset()
        {
            key = name;
        }

        void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                key = name;
            }

            minDistance = Mathf.Max(0f, minDistance);
            maxDistance = Mathf.Max(minDistance, maxDistance);
        }

#endif
    }
}