using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Pumkin.Benchmarking
{
    public class BenchmarkData
    {
        public Dictionary<string, List<TimedBlock>> TimedBlocks { get; private set; } = new();
        public TimeSpan TotalBenchmarkTimespan { get; set; }
        public List<FrameData> Frames { get; set; } = new List<FrameData>();
        
        Stopwatch currentFrameStopwatch;
        
        public void BeginFrame()
        {
            currentFrameStopwatch = Stopwatch.StartNew();
        }

        public void EndFrame()
        {
            currentFrameStopwatch.Stop();
            Frames.Add(new FrameData { timespan = currentFrameStopwatch.Elapsed });
        }

        public void BeginTimedBlock(string uniqueBlockId)
        {
            if(!TimedBlocks.TryGetValue(uniqueBlockId, out var blocksWithThisName))
                 blocksWithThisName = TimedBlocks[uniqueBlockId] = new();
            var block = TimedBlock.StartNew(uniqueBlockId); 
            blocksWithThisName.Add(block);
        }

        public void EndTimedBlock(string uniqueBlockId)
        {
            if(TimedBlocks.TryGetValue(uniqueBlockId, out var blocksWithThisName))
                blocksWithThisName?.Last()?.EndTimedBlock();
        }
    }
}