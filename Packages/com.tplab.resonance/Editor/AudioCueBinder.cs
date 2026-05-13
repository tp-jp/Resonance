using System.Collections.Generic;
using System.Linq;
using TpLab.Resonance.Scripts;
using TpLab.Resonance.Udon;
using UnityEditor;

namespace TpLab.Resonance.Editor
{
    /// <summary>
    /// AudioCueとAudioDefinitionを結びつけるためのクラス。
    /// </summary>
    public static class AudioCueBinder
    {
        /// <summary>
        /// AudioCueの配列からAudioDefinitionのリストを収集する。
        /// </summary>
        /// <param name="cues">AudioCue配列</param>
        /// <returns>音定義リスト</returns>
        public static List<AudioDefinition> CollectDefinitions(AudioCue[] cues)
        {
            return cues
                .Select(GetDefinition)
                .Where(x => x != null)
                .Distinct()
                .OrderBy(AssetDatabase.GetAssetPath)
                .ToList();
        }

        /// <summary>
        /// AudioCueの配列とAudioDefinitionのリストをもとに、AudioCueに定義のインデックスとプレイヤーを設定する。
        /// </summary>
        /// <param name="cues">AudioCue配列</param>
        /// <param name="definitions">音定義リスト</param>
        public static void BakeCueReferences(AudioCue[] cues, IReadOnlyList<AudioDefinition> definitions)
        {
            foreach (var cue in cues)
            {
                var definition = GetDefinition(cue);
                var index = definition != null
                    ? IndexOf(definitions, definition)
                    : -1;

                var serializedObject = new SerializedObject(cue);
                serializedObject.FindProperty("index").intValue = index;

                serializedObject.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(cue);
            }
        }

        /// <summary>
        /// AudioCueからAudioDefinitionを取得する。
        /// </summary>
        /// <param name="cue">AudioCue</param>
        /// <returns>音定義</returns>
        static AudioDefinition GetDefinition(AudioCue cue)
        {
            var definition = cue.GetComponent<AudioCueDefinition>();
            return definition.Definition;
        }

        /// <summary>
        /// AudioDefinitionのリストから特定のAudioDefinitionのインデックスを取得する。
        /// </summary>
        /// <param name="definitions">音定義リスト</param>
        /// <param name="definition">音定義</param>
        /// <returns></returns>
        static int IndexOf(IReadOnlyList<AudioDefinition> definitions, AudioDefinition definition)
        {
            for (var i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] == definition) return i;
            }

            return -1;
        }
    }
}