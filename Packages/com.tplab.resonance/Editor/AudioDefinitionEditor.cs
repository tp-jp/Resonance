using System;
using TpLab.Resonance.Scripts;
using UnityEditor;
using UnityEngine;

namespace TpLab.Resonance.Editor
{
    [CustomEditor(typeof(AudioDefinition))]
    public class AudioDefinitionEditor : UnityEditor.Editor
    {
        AudioSource previewSource;
        UnityEditor.Editor audioSourceEditor;

        bool isSyncingFromDefinition;

        void OnEnable()
        {
            CreatePreviewSource();
            CopyDefinitionToAudioSource();
            CreateAudioSourceEditor();

            Undo.undoRedoPerformed += HandleUndoRedoPerformed;
        }

        void OnDisable()
        {
            Undo.undoRedoPerformed -= HandleUndoRedoPerformed;

            if (audioSourceEditor != null)
            {
                DestroyImmediate(audioSourceEditor);
                audioSourceEditor = null;
            }

            if (previewSource != null)
            {
                DestroyImmediate(previewSource.gameObject);
                previewSource = null;
            }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            if (previewSource == null || audioSourceEditor == null)
            {
                EditorGUILayout.HelpBox("AudioSource preview could not be created.", MessageType.Warning);

                if (GUILayout.Button("Recreate Preview Source"))
                {
                    RecreatePreviewSource();
                }

                serializedObject.ApplyModifiedProperties();
                return;
            }

            EditorGUI.BeginChangeCheck();

            audioSourceEditor.OnInspectorGUI();

            var changed = EditorGUI.EndChangeCheck();

            if (changed)
            {
                Undo.RecordObject(target, "Edit Audio Definition");
                CopyAudioSourceToDefinition();
                serializedObject.ApplyModifiedProperties();
                EditorUtility.SetDirty(target);
                return;
            }

            // Curve編集などが BeginChangeCheck で拾えない場合があるため、毎回戻す
            CopyAudioSourceToDefinition();
            serializedObject.ApplyModifiedProperties();
        }

        void CreatePreviewSource()
        {
            var go = EditorUtility.CreateGameObjectWithHideFlags("AudioDefinition Preview Source", HideFlags.HideInHierarchy);
            previewSource = go.AddComponent<AudioSource>();
        }

        void CreateAudioSourceEditor()
        {
            var inspectorType = Type.GetType("UnityEditor.AudioSourceInspector, UnityEditor");

            if (inspectorType == null)
            {
                audioSourceEditor = CreateEditor(previewSource);
                return;
            }

            audioSourceEditor = CreateEditor(previewSource, inspectorType);
        }

        void RecreatePreviewSource()
        {
            if (audioSourceEditor != null)
            {
                DestroyImmediate(audioSourceEditor);
                audioSourceEditor = null;
            }

            if (previewSource != null)
            {
                DestroyImmediate(previewSource.gameObject);
                previewSource = null;
            }

            CreatePreviewSource();
            CopyDefinitionToAudioSource();
            CreateAudioSourceEditor();
        }

        void HandleUndoRedoPerformed()
        {
            CopyDefinitionToAudioSource();
            Repaint();
        }

        void CopyDefinitionToAudioSource()
        {
            if (previewSource == null) return;

            var definition = target as AudioDefinition;
            if (definition == null) return;

            isSyncingFromDefinition = true;

            previewSource.clip = definition.Clip;
            previewSource.outputAudioMixerGroup = definition.OutputAudioMixerGroup;

            previewSource.mute = definition.Mute;
            previewSource.bypassEffects = definition.BypassEffects;
            previewSource.bypassListenerEffects = definition.BypassListenerEffects;
            previewSource.bypassReverbZones = definition.BypassReverbZones;

            previewSource.playOnAwake = definition.PlayOnAwake;
            previewSource.loop = definition.Loop;

            previewSource.volume = definition.Volume;
            previewSource.pitch = definition.Pitch;
            previewSource.panStereo = definition.PanStereo;
            previewSource.spatialBlend = definition.SpatialBlend;
            previewSource.reverbZoneMix = definition.ReverbZoneMix;
            previewSource.priority = definition.Priority;

            previewSource.dopplerLevel = definition.DopplerLevel;
            previewSource.spread = definition.Spread;
            previewSource.rolloffMode = definition.RolloffMode;
            previewSource.minDistance = definition.MinDistance;
            previewSource.maxDistance = definition.MaxDistance;

            previewSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, definition.CustomRolloffCurve);
            previewSource.SetCustomCurve(AudioSourceCurveType.SpatialBlend, definition.SpatialBlendCurve);
            previewSource.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, definition.ReverbZoneMixCurve);
            previewSource.SetCustomCurve(AudioSourceCurveType.Spread, definition.SpreadCurve);

            isSyncingFromDefinition = false;
        }

        void CopyAudioSourceToDefinition()
        {
            if (isSyncingFromDefinition) return;
            if (previewSource == null) return;

            serializedObject.FindProperty("clip").objectReferenceValue = previewSource.clip;
            serializedObject.FindProperty("outputAudioMixerGroup").objectReferenceValue = previewSource.outputAudioMixerGroup;

            serializedObject.FindProperty("mute").boolValue = previewSource.mute;
            serializedObject.FindProperty("bypassEffects").boolValue = previewSource.bypassEffects;
            serializedObject.FindProperty("bypassListenerEffects").boolValue = previewSource.bypassListenerEffects;
            serializedObject.FindProperty("bypassReverbZones").boolValue = previewSource.bypassReverbZones;

            serializedObject.FindProperty("playOnAwake").boolValue = previewSource.playOnAwake;
            serializedObject.FindProperty("loop").boolValue = previewSource.loop;

            serializedObject.FindProperty("volume").floatValue = previewSource.volume;
            serializedObject.FindProperty("pitch").floatValue = previewSource.pitch;
            serializedObject.FindProperty("stereoPan").floatValue = previewSource.panStereo;
            serializedObject.FindProperty("spatialBlend").floatValue = previewSource.spatialBlend;
            serializedObject.FindProperty("reverbZoneMix").floatValue = previewSource.reverbZoneMix;
            serializedObject.FindProperty("priority").intValue = previewSource.priority;

            serializedObject.FindProperty("dopplerLevel").floatValue = previewSource.dopplerLevel;
            serializedObject.FindProperty("spread").floatValue = previewSource.spread;
            serializedObject.FindProperty("rolloffMode").enumValueIndex = (int)previewSource.rolloffMode;
            serializedObject.FindProperty("minDistance").floatValue = previewSource.minDistance;
            serializedObject.FindProperty("maxDistance").floatValue = previewSource.maxDistance;

            serializedObject.FindProperty("customRolloffCurve").animationCurveValue = previewSource.GetCustomCurve(AudioSourceCurveType.CustomRolloff);
            serializedObject.FindProperty("spatialBlendCurve").animationCurveValue = previewSource.GetCustomCurve(AudioSourceCurveType.SpatialBlend);
            serializedObject.FindProperty("reverbZoneMixCurve").animationCurveValue = previewSource.GetCustomCurve(AudioSourceCurveType.ReverbZoneMix);
            serializedObject.FindProperty("spreadCurve").animationCurveValue = previewSource.GetCustomCurve(AudioSourceCurveType.Spread);
        }
    }
}