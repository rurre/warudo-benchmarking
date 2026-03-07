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

        public override void OnCreate()
        {
            base.OnCreate();
            var existingBenchmarkers = Context.OpenedScene.GetAssets<BenchmarkingAsset>();
            if(existingBenchmarkers.Count != 0)
                Owner.SetDataInput(nameof(benchmarker), existingBenchmarkers[0], true);
        }
        
        [Trigger][Label("Select or Create")]
        [Description("A benchmarker asset is required to use this node.")]
        [HiddenIf(nameof(benchmarker), Is.NonNull)]
        void SelectOrCreateBenchmarker()
        {
            var existingBenchmarkers = Context.OpenedScene.GetAssets<BenchmarkingAsset>();
            if(existingBenchmarkers.Count != 0)
            {
                benchmarker = existingBenchmarkers[0];
                Owner.BroadcastDataInput(nameof(benchmarker));
                return;
            }
            
            benchmarker = Context.OpenedScene.AddAsset<BenchmarkingAsset>();
            Owner.BroadcastDataInput(nameof(benchmarker));
            Context.Service.BroadcastOpenedScene();
        }
    }
}