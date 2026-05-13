using UdonSharp;
using UnityEngine;

namespace TpLab.Resonance.Udon
{
    /// <summary>
    /// 音のカタログを管理するクラス。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class AudioCatalog : UdonSharpBehaviour
    {
        [SerializeField]
        AudioCatalogEntry[] entries;

        /// <summary>
        /// カタログのインデックスに対応するエントリーを取得する。
        /// </summary>
        /// <param name="index">カタログインデックス</param>
        /// <returns>カタログエントリー</returns>
        public AudioCatalogEntry GetEntry(int index)
        {
            if (index < 0 || index >= entries.Length) return null;
            return entries[index];
        }
    }
}
