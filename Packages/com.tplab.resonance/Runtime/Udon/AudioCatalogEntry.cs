using UdonSharp;
using UnityEngine;
using UnityEngine.Serialization;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// 音のカタログエントリーを表すクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class AudioCatalogEntry : UdonSharpBehaviour
    {
        public AudioClip clip;
        // public AudioMixerGroup outputAudioMixerGroup;

        public bool mute;
        // public bool bypassEffects;
        // public bool bypassListenerEffects;
        public bool bypassReverbZones;
        public bool playOnAwake;
        public bool loop;

        public float volume = 1f;
        public float pitch = 1f;
        public float panStereo;
        public float spatialBlend = 1f;
        public float reverbZoneMix = 1f;
        public int priority;

        public float dopplerLevel;
        public float spread;

        public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;
        public float minDistance = 1f;
        public float maxDistance = 15f;

        public AnimationCurve customRolloffCurve;
        public AnimationCurve spatialBlendCurve;
        public AnimationCurve spreadCurve;
        public AnimationCurve reverbZoneMixCurve;
    }
}
