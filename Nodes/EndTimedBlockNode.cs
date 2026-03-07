using System;
using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace Pumkin.Benchmarking.Nodes
{
    [NodeType(Id = "217a8d73-a759-4de4-8a02-4c900d76651e",
        Category = "Benchmarking",
        Title = "End Timed Block")]
    public class EndTimedBlockNode : Node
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
            
            benchmarkerMixin.benchmarker?.EndTimedBlock(blockName);
            return exit;
        }
    }
}