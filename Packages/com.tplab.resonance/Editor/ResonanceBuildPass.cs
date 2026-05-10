using TpLab.SceneFlow.Editor.Cores;
using TpLab.SceneFlow.Editor.Passes;
using TpLab.SceneResolver.Editor;

namespace Editor
{
    public class ResonanceBuildPass : PassBase
    {
        protected override void ConfigureDependencies(DependencyBuilder builder)
        {
            builder.Before<ResolveBuildPass>();
        }

        public override void Execute(SceneFlowContext context)
        {
        }
    }
}
