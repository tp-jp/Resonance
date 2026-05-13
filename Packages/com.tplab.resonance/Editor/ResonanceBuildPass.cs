using TpLab.Resonance.Udon;
using TpLab.SceneFlow.Editor.Cores;
using TpLab.SceneFlow.Editor.Passes;
using TpLab.SceneResolver.Editor;
using UnityEngine;

namespace TpLab.Resonance.Editor
{
    public class ResonanceBuildPass : PassBase
    {
        protected override void ConfigureDependencies(DependencyBuilder builder)
        {
            builder.Before<ResolveBuildPass>();
        }

        public override void Execute(SceneFlowContext context)
        {
            var cues = Object.FindObjectsOfType<AudioCue>(true);
            if (cues.Length == 0) return;

            var definitions = AudioCueBinder.CollectDefinitions(cues);
            AudioSystemBuilder.CreateOrUpdateSystem(definitions);
            AudioCueBinder.BakeCueReferences(cues, definitions);
        }
    }
}
