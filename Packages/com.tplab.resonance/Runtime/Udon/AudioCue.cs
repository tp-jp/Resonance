using TpLab.Resonance.Scripts;
using TpLab.SceneResolver;
using UdonSharp;
using UnityEngine;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// カタログのインデックスに対応する音を再生するためのクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    [RequireComponent(typeof(AudioCueDefinition))]
    public class AudioCue : UdonSharpBehaviour
    {
        [Resolve(ResolveSource.Scene)]
        [SerializeField]
        AudioOneShotPlayer oneShotPlayer;

        [Resolve(ResolveSource.Scene)]
        [SerializeField]
        AudioLoopPlayer loopPlayer;

        [HideInInspector]
        [SerializeField]
        int index = -1;

        int loopHandle = -1;

        /// <summary>
        /// カタログのインデックスに対応する音を一度だけ再生する。
        /// </summary>
        public void Play()
        {
            Play(transform.position);
        }

        /// <summary>
        /// カタログのインデックスに対応する音を一度だけ再生する。
        /// </summary>
        /// <param name="position">位置</param>
        public void Play(Vector3 position)
        {
            oneShotPlayer.PlayAt(index, position);
        }

        /// <summary>
        /// カタログのインデックスに対応する音をループ再生する。
        /// </summary>
        public void StartLoop()
        {
            StartLoop(transform.position);
        }

        /// <summary>
        /// カタログのインデックスに対応する音をループ再生する。
        /// </summary>
        /// <param name="position">位置</param>
        public void StartLoop(Vector3 position)
        {
            if (loopHandle >= 0) return;

            loopHandle = loopPlayer.StartLoopAt(index, position);
        }

        /// <summary>
        /// ループ再生を停止する。
        /// </summary>
        public void StopLoop()
        {
            if (loopHandle < 0) return;

            loopPlayer.StopLoop(loopHandle);
            loopHandle = -1;
        }
    }
}