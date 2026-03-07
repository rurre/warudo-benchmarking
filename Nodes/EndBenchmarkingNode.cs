using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace Pumkin.Benchmarking.Nodes
{
    [NodeType(Id = "d78e47eb-4b22-406e-8e93-f51a44f7ef1e", 
        Category =  "Benchmarking", 
        Title = "End Benchmarking")]
    public class EndBenchmarkingNode : Node
    {
        [Mixin]
        BenchmarkAssetPickerMixin benchmarkerMixin;

        [FlowOutput][Label("Exit")] 
        Continuation exit;
        
        [FlowInput][Label("Enter")]
        Continuation OnEnter()
        {
            benchmarkerMixin.benchmarker?.EndBenchmarking();
            return exit;
        }
    }
}