using UdonSharp;
using UnityEngine;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// 音のカタログエントリーを表すクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class AudioCatalogEntry : UdonSharpBehaviour
    {
        public AudioClip clip;

        public float volume = 1f;
        public float pitch = 1f;

        public float spatialBlend = 1f;
        public float minDistance = 1f;
        public float maxDistance = 15f;
        public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;

        public float spread;
        public float dopplerLevel;
        public float reverbZoneMix = 1f;

        public AnimationCurve customRolloffCurve;
        public AnimationCurve spatialBlendCurve;
        public AnimationCurve spreadCurve;
        public AnimationCurve reverbZoneMixCurve;
    }
}
