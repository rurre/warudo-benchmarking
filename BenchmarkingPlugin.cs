using System;
using Pumkin.Benchmarking.Nodes;
using Warudo.Core.Attributes;
using Warudo.Core.Plugins;

namespace Pumkin.Benchmarking
{
    [PluginType(Id = "3ef4e384-9c8e-431e-af77-e15c912302ab", 
        Author = "Pumkin",
        Description = "A plugin for benchmarking Warudo nodes",
        Version = "1.0.0",
        AssetTypes =  new Type[] { typeof(BenchmarkingAsset) },
        NodeTypes = new Type[] { typeof(BeginBenchmarkingNode), typeof(EndBenchmarkingNode), typeof(BeginTimedBlockNode), typeof(EndTimedBlockNode) })]
    public class BenchmarkingPlugin : Plugin
    {
        
    }
}