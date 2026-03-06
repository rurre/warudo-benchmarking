using UnityEngine;
using Warudo.Core.Attributes;
using Warudo.Core.Graphs;

namespace Pumkin.Benchmarking.Nodes
{
    [NodeType(Id = "bc305bdb-ee89-41aa-8750-47923f7fec0f",
        Category = "Benchmarking",
        Title = "Begin Timed Block")]
    public class BeginTimedBlockNode : Node
    {
        [DataInput][Label("Benchmarker")] BenchmarkingAsset benchmarker;
        [DataInput][Label("Block Name")] public string blockName;

        [FlowOutput][Label("Exit")]Continuation exit;

        [FlowInput][Label("Enter")]
        Continuation OnEnter()
        {
            if(benchmarker == null)
                return exit;
            benchmarker.BeginTimedBlock(blockName);
            return exit;
        }
    }
}