using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace Pumkin.Benchmarking.Nodes
{
    [NodeType(Id = "bc305bdb-ee89-41aa-8750-47923f7fec0f",
        Category = "Benchmarking",
        Title = "Begin Timed Block")]
    public class BeginTimedBlockNode : Node
    {
        [Mixin]
        BenchmarkAssetPickerMixin benchmarkerMixin;
        
        [DataInput][Label("Block Name")] 
        public string blockName;

        [FlowOutput][Label("Exit")]
        Continuation exit;

        [FlowInput][Label("Enter")]
        Continuation OnEnter()
        {
            if(benchmarkerMixin.benchmarker == null)
                return exit;
            benchmarkerMixin.benchmarker.BeginTimedBlock(blockName);
            return exit;
        }
    }
}