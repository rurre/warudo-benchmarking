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
@" Blocks &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  |  Total Time &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  | Total Pecentage &nbsp;&nbsp;&nbsp;&nbsp;   
 :----------|:--------------|:-----------------
";
        const string BlockTableEntryTemplate = 
@"| {0} | {1}ms | {2}% |  
";
        const string BlockInfoTemplate = 
@"**{0}**    
Min:        {1}ms  
Max:        {2}ms  
Average:    {3}ms  
Percent:    {4}%

";

        const int DecimalPlaces = 3;
        public static string ToFancyString(this BenchmarkData data)
        {
            var orderedTimedBlocks = data.TimedBlocks
                .OrderByDescending(x => x.Value.Sum(y => y.TotalTime.TotalMilliseconds));
            
            // Main info
            var frameDurations = data.Frames
                .Select(x => x.timespan)
                .Where(x => x.Milliseconds > 0)
                .ToArray();
            
            StringBuilder mainInfoBuilder = new StringBuilder("### Benchmark Info\n");
            mainInfoBuilder.AppendFormat(DataTemplate, data.TotalBenchmarkTimespan.ToString("g"), frameDurations.Length, 
                Math.Round(frameDurations.Min(x => x.TotalMilliseconds), DecimalPlaces),
                Math.Round(frameDurations.Max(x => x.TotalMilliseconds), DecimalPlaces),
                Math.Round(frameDurations.Average(x => x.TotalMilliseconds), DecimalPlaces));

            bool hasBlocks = false;
            
            StringBuilder blockShortListTimes = new StringBuilder(BlockTableTemplate);
            StringBuilder blockInfoList = new StringBuilder("### Block Infos\n");
            foreach(var group in orderedTimedBlocks)
            {
                var totalMilliseconds = group.Value.Select(x => x.TotalTime.TotalMilliseconds).ToArray();
                double min = Math.Round(totalMilliseconds.Min(), DecimalPlaces);
                double max = Math.Round(totalMilliseconds.Max(), DecimalPlaces);
                double avg = Math.Round(totalMilliseconds.Average(), DecimalPlaces);
                double groupTotal = Math.Round(totalMilliseconds.Sum(), DecimalPlaces);
                double percent = Math.Round(groupTotal / data.TotalBenchmarkTimespan.TotalMilliseconds * 100, 1);
                blockShortListTimes.AppendFormat(BlockTableEntryTemplate, group.Key, groupTotal, percent);
                blockInfoList.AppendFormat(BlockInfoTemplate, group.Key, min, max, avg, percent);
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