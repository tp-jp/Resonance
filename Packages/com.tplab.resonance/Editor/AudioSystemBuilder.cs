using System.Collections.Generic;
using TpLab.Resonance.Scripts;
using TpLab.Resonance.Udon;
using UdonSharp;
using UnityEditor;
using UnityEngine;

namespace TpLab.Resonance.Editor
{
    /// <summary>
    /// AudioDefinitionのリストからAudioCatalogEntryを生成し、AudioCatalogやプレイヤーコンポーネントに設定するためのクラス。
    /// </summary>
    public static class AudioSystemBuilder
    {
        const string GeneratedRootName = "__Resonance__";
        const string GeneratedOneShotPlayerName = "OneShotPlayer";
        const string GeneratedLoopPlayerName = "LoopPlayer";
        const string EntryRootName = "Entries";

        /// <summary>
        /// AudioDefinitionのリストからAudioCatalogEntryを生成し、AudioCatalogやプレイヤーコンポーネントに設定する。
        /// </summary>
        /// <param name="definitions">音定義一覧</param>
        public static void CreateOrUpdateSystem(IReadOnlyList<AudioDefinition> definitions)
        {
            var root = CreateGameObject(GeneratedRootName);
            var oneShotPlayerObject = CreateGameObject(GeneratedOneShotPlayerName, root.transform);
            var loopPlayerObject = CreateGameObject(GeneratedLoopPlayerName, root.transform);

            var catalog = CreateUdonSharpComponent<AudioCatalog>(root);
            var oneShotPlayer = CreateUdonSharpComponent<AudioOneShotPlayer>(oneShotPlayerObject);
            var loopPlayer = CreateUdonSharpComponent<AudioLoopPlayer>(loopPlayerObject);

            var entries = RebuildEntries(root.transform, definitions);

            SetCatalogEntries(catalog, entries);
            SetPlayerCatalog(oneShotPlayer, catalog);
            SetPlayerCatalog(loopPlayer, catalog);

            EditorUtility.SetDirty(root);
            EditorUtility.SetDirty(catalog);
            EditorUtility.SetDirty(oneShotPlayer);
            EditorUtility.SetDirty(loopPlayer);
        }

        /// <summary>
        /// オブジェクトを新規作成する。
        /// </summary>
        /// <param name="objectName">オブジェクト名</param>
        /// <param name="parent">親オブジェクト</param>
        /// <returns>オブジェクト</returns>
        static GameObject CreateGameObject(string objectName, Transform parent = null)
        {
            var gameObject = new GameObject(objectName);
            if (parent)
            {
                gameObject.transform.SetParent(parent);
            }
            Undo.RegisterCreatedObjectUndo(gameObject, "Create Audio System");

            return gameObject;
        }

        /// <summary>
        /// UdonSharpコンポーネントを新規作成する。
        /// </summary>
        /// <param name="gameObject">ゲームオブジェクト</param>
        /// <typeparam name="T">UdonSharpコンポーネントの型</typeparam>
        /// <returns>UdonSharpコンポーネント</returns>
        static T CreateUdonSharpComponent<T>(GameObject gameObject) where T : UdonSharpBehaviour
        {
            var component = gameObject.AddUdonSharpComponent<T>(false);
            EditorUtility.SetDirty(gameObject);

            return component;
        }

        /// <summary>
        /// AudioDefinitionのリストからAudioCatalogEntryを生成し、ルートの子オブジェクトとして配置する。
        /// </summary>
        /// <param name="root">ルート</param>
        /// <param name="definitions">音定義一覧</param>
        /// <returns>カタログエントリー一覧</returns>
        static AudioCatalogEntry[] RebuildEntries(
            Transform root,
            IReadOnlyList<AudioDefinition> definitions)
        {
            var entryRoot = GetOrCreateEntryRoot(root);

            ClearChildren(entryRoot);

            var entries = new AudioCatalogEntry[definitions.Count];

            for (var i = 0; i < definitions.Count; i++)
            {
                var definition = definitions[i];

                var go = new GameObject($"AudioCatalogEntry_{i:000}_{definition.name}");
                go.transform.SetParent(entryRoot, false);

                var entry = CreateUdonSharpComponent<AudioCatalogEntry>(go);
                CopyDefinitionToEntry(definition, entry);

                entries[i] = entry;

                EditorUtility.SetDirty(entry);
            }

            return entries;
        }

        /// <summary>
        /// ルートの子オブジェクトからエントリー用のオブジェクトを探し、見つからなければ新規作成する。
        /// </summary>
        /// <param name="root">ルート</param>
        /// <returns>オブジェクト</returns>
        static Transform GetOrCreateEntryRoot(Transform root)
        {
            var entryRoot = root.Find(EntryRootName);
            if (entryRoot != null) return entryRoot;

            var go = new GameObject(EntryRootName);
            go.transform.SetParent(root, false);

            return go.transform;
        }

        /// <summary>
        /// ルートの子オブジェクトをすべて削除する。
        /// </summary>
        /// <param name="root">ルート</param>
        static void ClearChildren(Transform root)
        {
            for (var i = root.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(root.GetChild(i).gameObject);
            }
        }

        /// <summary>
        /// AudioDefinitionの内容をAudioCatalogEntryにコピーする。
        /// </summary>
        /// <param name="definition">音定義</param>
        /// <param name="entry">カタログエントリー</param>
        static void CopyDefinitionToEntry(AudioDefinition definition, AudioCatalogEntry entry)
        {
            entry.clip = definition.Clip;
            // entry.outputAudioMixerGroup = definition.OutputAudioMixerGroup;

            entry.mute = definition.Mute;
            // entry.bypassEffects = definition.BypassEffects;
            // entry.bypassListenerEffects = definition.BypassListenerEffects;
            entry.bypassReverbZones = definition.BypassReverbZones;

            entry.playOnAwake = definition.PlayOnAwake;
            entry.loop = definition.Loop;

            entry.volume = definition.Volume;
            entry.pitch = definition.Pitch;
            entry.panStereo = definition.PanStereo;
            entry.spatialBlend = definition.SpatialBlend;
            entry.reverbZoneMix = definition.ReverbZoneMix;

            entry.priority = definition.Priority;

            entry.dopplerLevel = definition.DopplerLevel;
            entry.spread = definition.Spread;

            entry.rolloffMode = definition.RolloffMode;
            entry.minDistance = definition.MinDistance;
            entry.maxDistance = definition.MaxDistance;

            entry.customRolloffCurve = definition.CustomRolloffCurve;
            entry.spatialBlendCurve = definition.SpatialBlendCurve;
            entry.reverbZoneMixCurve = definition.ReverbZoneMixCurve;
            entry.spreadCurve = definition.SpreadCurve;
        }

        static void SetCatalogEntries(AudioCatalog catalog, AudioCatalogEntry[] entries)
        {
            var serializedObject = new SerializedObject(catalog);
            var entriesProperty = serializedObject.FindProperty("entries");

            entriesProperty.arraySize = entries.Length;
            for (var i = 0; i < entries.Length; i++)
            {
                entriesProperty
                    .GetArrayElementAtIndex(i)
                    .objectReferenceValue = entries[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetPlayerCatalog(Object player, AudioCatalog catalog)
        {
            var serializedObject = new SerializedObject(player);
            serializedObject.FindProperty("catalog").objectReferenceValue = catalog;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
