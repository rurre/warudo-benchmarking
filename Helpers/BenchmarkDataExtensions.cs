using System;
using System.Linq;
using System.Text;

namespace Pumkin.Benchmarking.Helpers
{
    public static class BenchmarkDataExtensions
    {
        const string Separator = "\n___";
        
        const string DataTemplate = 
@"Total Time:   {0}  
Total Frames:   {1}  
Min Frame Time: {2} ms  
Max Frame Time: {3} ms  
Average Frame Time: {4} ms";

        const string BlockTableTemplate = 
@" Block &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Repeats &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; |  Total Time &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  | Pecentage &nbsp;&nbsp;&nbsp;&nbsp;   
 :----------|:--------------|:--------------|:-----------------
";
        const string BlockTableEntryTemplate = 
@"| {0} | {1} | {2}ms | {3}% |  
";
        const string BlockInfoTemplate = 
@"**{0}**    
Repeats:        {1}  
Min:            {2}ms  
Max:            {3}ms  
Average:        {4}ms  
Total Time:     {5}ms  
Total Percent:  {6}%

";

        const int DecimalPlaces = 3;
        public static string ToFancyString(this BenchmarkData data)
        {
            // Main info
            var frameDurations = data.Frames
                .Select(x => x.timespan)
                .Where(x => x.TotalMilliseconds > 0)
                .ToArray();
            
            var timedBlocksDescending = data.TimedBlocks
                .OrderByDescending(x => x.Value.Sum(y => y.TotalTime.TotalMilliseconds));
            
            StringBuilder mainInfoBuilder = new StringBuilder("### Benchmark Info\n");
            mainInfoBuilder.AppendFormat(DataTemplate, data.TotalBenchmarkTimespan.ToString("g"), frameDurations.Length, 
                Math.Round(frameDurations.Min(x => x.TotalMilliseconds), DecimalPlaces),
                Math.Round(frameDurations.Max(x => x.TotalMilliseconds), DecimalPlaces),
                Math.Round(frameDurations.Average(x => x.TotalMilliseconds), DecimalPlaces));

            bool hasBlocks = false;
            
            StringBuilder blockShortListTimes = new StringBuilder(BlockTableTemplate);
            StringBuilder blockInfoList = new StringBuilder("### Block Infos\n");
            foreach(var group in timedBlocksDescending)
            {
                var totalGroupMilliseconds = group.Value.Select(x => x.TotalTime.TotalMilliseconds).ToArray();
                double minRounded = Math.Round(totalGroupMilliseconds.Min(), DecimalPlaces);
                double maxRounded = Math.Round(totalGroupMilliseconds.Max(), DecimalPlaces);
                double avgRounded = Math.Round(totalGroupMilliseconds.Average(), DecimalPlaces);
                double groupSum = totalGroupMilliseconds.Sum();
                double percent = groupSum / data.TotalBenchmarkTimespan.TotalMilliseconds * 1000;
                int timesRan = group.Value.Count;
                double percentRounded = Math.Round(percent, 1);
                double groupSumRounded = Math.Round(groupSum, DecimalPlaces);
                blockShortListTimes.AppendFormat(BlockTableEntryTemplate, group.Key, timesRan, groupSumRounded, percentRounded);
                blockInfoList.AppendFormat(BlockInfoTemplate, group.Key, timesRan, minRounded, maxRounded, avgRounded, groupSumRounded, percentRounded);
                hasBlocks = true;
            }

            if(hasBlocks)
            {
                mainInfoBuilder.AppendLine(Separator);
                mainInfoBuilder.Append(blockShortListTimes);
                mainInfoBuilder.AppendLine(Separator);
                mainInfoBuilder.Append(blockInfoList);
            }

            string finalString = mainInfoBuilder.ToString();
            return finalString;
        }
    }
}