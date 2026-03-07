using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace Pumkin.Benchmarking.Nodes
{
    [NodeType(Id = "210bf91b-fd2b-4b15-b814-2876968c7372", 
        Category =  "Benchmarking", 
        Title = "Begin Benchmarking")]
    public class BeginBenchmarkingNode : Node
    {
        [Mixin]
        BenchmarkAssetPickerMixin benchmarkerMixin;

        [FlowOutput][Label("Exit")] 
        Continuation exit;
        
        [FlowInput][Label("Enter")]
        Continuation OnEnter()
        {
            benchmarkerMixin.benchmarker?.BeginBenchmarking();
            return exit;
        }
    }
}