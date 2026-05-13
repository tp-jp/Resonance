using TpLab.Resonance.Scripts;
using TpLab.Resonance.Udon;
using UdonSharpEditor;
using UnityEditor;

namespace TpLab.Resonance.Editor
{
    [CustomEditor(typeof(AudioCue))]
    public class AudioCueEditor : UnityEditor.Editor
    {
        UnityEditor.Editor _definitionEditor;

        void OnEnable()
        {
            var cue = (AudioCue)target;
            var definition = cue.GetComponent<AudioCueDefinition>();
            if (definition != null)
            {
                _definitionEditor = CreateEditor(definition);
            }
        }

        public override void OnInspectorGUI()
        {
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;

            if (_definitionEditor != null)
            {
                _definitionEditor.OnInspectorGUI();
            }
        }
    }
}
