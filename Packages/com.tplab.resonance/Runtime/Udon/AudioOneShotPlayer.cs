using System;
using UdonSharp;
using UnityEngine;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// カタログのインデックスに対応する音を一度だけ再生するためのクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class AudioOneShotPlayer : UdonSharpBehaviour
    {
        [SerializeField]
        AudioCatalog catalog;

        [SerializeField]
        AudioSource[] sources;

        int _cursor;

        /// <summary>
        /// カタログのインデックスに対応する音を一度だけ再生する。
        /// </summary>
        /// <param name="index">カタログインデックス</param>
        /// <param name="position">位置</param>
        public void PlayAt(int index, Vector3 position)
        {
            var source = GetSource();
            if (source == null) return;

            var entry = catalog.GetEntry(index);
            if (entry == null) return;

            ApplySettings(source, entry);
            source.transform.position = position;
            source.loop = false;
            source.Play();
        }

        /// <summary>
        /// 再生可能なAudioSourceを取得する。
        /// </summary>
        /// <returns>AudioSource</returns>
        AudioSource GetSource()
        {
            if (sources == null || sources.Length == 0) return null;

            for (var i = 0; i < sources.Length; i++)
            {
                _cursor++;
                if (_cursor >= sources.Length)
                {
                    _cursor = 0;
                }

                var source = sources[_cursor];
                if (!source.isPlaying) return source;
            }

            return sources[_cursor];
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