using System.Linq;
using Warudo.Core;
using Warudo.Core.Attributes;
using Warudo.Core.Data;

namespace Pumkin.Benchmarking.Nodes
{
    public class BenchmarkAssetPickerMixin : Mixin
    {
        [DataInput][Label("Benchmarker")]
        public BenchmarkingAsset benchmarker;

        [Trigger][Label("Select or Create")]
        [Description("A benchmarker asset is required to use this node.")]
        [HiddenIf(nameof(benchmarker), Is.NonNull)]
        void SelectOrCreateBenchmarker()
        {
            benchmarker = Context.OpenedScene.GetOrAddAsset<BenchmarkingAsset>();
            Owner.Broadcast();
        }

        public override void OnCreate()
        {
            base.OnCreate();
            benchmarker = Context.OpenedScene.GetOrAddAsset<BenchmarkingAsset>();
            Owner.Broadcast();
        }
    }
}