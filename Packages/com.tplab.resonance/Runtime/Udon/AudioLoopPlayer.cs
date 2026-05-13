using UdonSharp;
using UnityEngine;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// カタログのインデックスに対応する音をループ再生するためのクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class AudioLoopPlayer : UdonSharpBehaviour
    {
        [SerializeField]
        AudioCatalog catalog;

        [SerializeField]
        AudioSource[] sources;

        bool[] _used;

        void Start()
        {
            _used = new bool[sources.Length];
        }

        /// <summary>
        /// カタログのインデックスに対応する音をループ再生する。
        /// </summary>
        /// <param name="index">カタログインデックス</param>
        /// <param name="position">位置</param>
        /// <returns>ハンドル</returns>
        public int StartLoopAt(int index, Vector3 position)
        {
            var handle = GetFreeHandle();
            if (handle < 0) return -1;

            var entry = catalog.GetEntry(index);
            if (entry == null) return -1;

            var source = sources[handle];
            ApplySettings(source, entry);

            source.transform.position = position;
            source.loop = true;
            source.Play();

            _used[handle] = true;

            return handle;
        }

        /// <summary>
        /// ループ再生を停止する。
        /// </summary>
        /// <param name="handle">ハンドル</param>
        public void StopLoop(int handle)
        {
            if (!IsValidHandle(handle)) return;
            if (!_used[handle]) return;

            var source = sources[handle];

            source.Stop();
            source.clip = null;
            source.loop = false;

            _used[handle] = false;
        }

        /// <summary>
        /// 再生可能なAudioSourceのハンドルを取得する。
        /// </summary>
        /// <returns>ハンドル</returns>
        int GetFreeHandle()
        {
            for (var i = 0; i < sources.Length; i++)
            {
                if (!_used[i]) return i;
            }

            return -1;
        }

        /// <summary>
        /// ハンドルが有効かどうかを判定する。
        /// </summary>
        /// <param name="handle">ハンドル</param>
        /// <returns>有効な場合はtrue、それ以外はfalse</returns>
        bool IsValidHandle(int handle)
        {
            return sources != null
                   && handle >= 0
                   && handle < sources.Length;
        }

        /// <summary>
        /// カタログエントリーの設定をAudioSourceに適用する。
        /// </summary>
        /// <param name="source">AudioSource</param>
        /// <param name="entry">カタログエントリー</param>
        void ApplySettings(AudioSource source, AudioCatalogEntry entry)
        {
            source.clip = entry.clip;
            // source.outputAudioMixerGroup = entry.outputAudioMixerGroup;
            source.mute = entry.mute;
            // source.bypassEffects = entry.bypassEffects;
            // source.bypassListenerEffects = entry.bypassListenerEffects;
            source.bypassReverbZones = entry.bypassReverbZones;
            source.playOnAwake = entry.playOnAwake;
            source.loop = entry.loop;
            
            source.volume = entry.volume;
            source.pitch = entry.pitch;
            source.panStereo = entry.panStereo;

            source.spatialBlend = entry.spatialBlend;
            source.reverbZoneMix = entry.reverbZoneMix;
            source.priority = entry.priority;

            source.dopplerLevel = entry.dopplerLevel;
            source.spread = entry.spread;

            source.rolloffMode = entry.rolloffMode;
            source.minDistance = entry.minDistance;
            source.maxDistance = entry.maxDistance;

            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, entry.customRolloffCurve);
            source.SetCustomCurve(AudioSourceCurveType.SpatialBlend, entry.spatialBlendCurve);
            source.SetCustomCurve(AudioSourceCurveType.Spread, entry.spreadCurve);
            source.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, entry.reverbZoneMixCurve);
        }
    }
}