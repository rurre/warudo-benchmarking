using System;
using System.Diagnostics;

namespace Pumkin.Benchmarking
{
    public class TimedBlock
    {
        public string Name { get; private set; }
        Stopwatch stopwatch;
        
        public TimeSpan TotalTime => stopwatch?.Elapsed ?? TimeSpan.Zero;
        
        private TimedBlock() {}

        public void EndTimedBlock()
        {
            if(stopwatch.IsRunning)
                stopwatch.Stop();
        }

        public static TimedBlock StartNew(string name)
        {
            return new TimedBlock
            {
                Name = name,
                stopwatch = Stopwatch.StartNew()
            };
        }
    }
}