using System;
using System.Collections.Generic;
using System.Diagnostics;
using Pumkin.Benchmarking.Helpers;
using Pumkin.Benchmarking.Nodes;
using Warudo.Core;
using Warudo.Core.Attributes;
using Warudo.Core.Scenes;
using Warudo.Core.Server;

namespace Pumkin.Benchmarking
{
    [AssetType(Id = "0ccd8263-10bf-464c-b575-6b505b2e1861", 
        Title = "Benchmarker", 
        Category = "Benchmarking",
        Singleton = true, 
        UserModifiable = true)]
    public class BenchmarkingAsset : Asset
    {
        public bool IsBenchmarking { get => _isBenchmarking; private set => _isBenchmarking = value; }
        bool _isBenchmarking;

        BenchmarkData currentData;
        Stopwatch benchmarkStopwatch;

        bool endBenchmarkingThisFrame;
        bool wasBegunThisFrame;

        #region UI
        
        // Idk why [HiddenIf("_isBenchmarking", Is.True)] doesn't work
        bool _HideBeginBenchmarkButton() => _isBenchmarking;
        bool _HideEndBenchmarkButton() => !_isBenchmarking;
        
        [Markdown]
        [Transient]
        [DataInput]
        string lastBenchmarkDataString = "Once a benchmark is complete, its results will appear here.";
        
        #endregion

        [Label("Being Benchmark")]
        [HiddenIf(nameof(_HideBeginBenchmarkButton))]
        [Trigger(-1)]
        public void BeginBenchmarking()
        {
            if(IsBenchmarking)
                return;
            SetActive(true);
            IsBenchmarking = true;
            
            Context.Service.Toast(ToastSeverity.Info, "Starting Benchmark", "Once stopped, results can be seen in the Benchmarking asset.");

            lastBenchmarkDataString = "Benchmark running. Stop it to see the results here.";
            BroadcastDataInput(nameof(lastBenchmarkDataString));
            
            benchmarkStopwatch = Stopwatch.StartNew();
            currentData = new BenchmarkData();
            currentData.BeginFrame();
            wasBegunThisFrame = true;
        }

        [Label("End Benchmarking")]
        [HiddenIf(nameof(_HideEndBenchmarkButton))]
        [Trigger(-1)]
        public void EndBenchmarking()
        {
            if(!IsBenchmarking)
                return;
            endBenchmarkingThisFrame = true;
            
            // Ensure all timers are stopped now
            foreach(var blocks in currentData.TimedBlocks.Values)
            foreach(var block in blocks)
                block.EndTimedBlock();
        }

        protected override void OnDestroy()
        {
            EndBenchmarkingInternal();
            base.OnDestroy();
        }

        public void BeginTimedBlock(string uniqueBlockName)
        {
            if(!IsBenchmarking)
                return;
            if(string.IsNullOrWhiteSpace(uniqueBlockName))
            {
                Context.Service.Toast(ToastSeverity.Warning, "Empty TimedBlock name", "Attempted to start a timed block with an empty name. Ignoring");
                return;
            }

            currentData.BeginTimedBlock(uniqueBlockName);
        }

        public void EndTimedBlock(string uniqueBlockName)
        {
            if(!IsBenchmarking)
                return;
            if(string.IsNullOrWhiteSpace(uniqueBlockName))
            {
                Context.Service.Toast(ToastSeverity.Warning, "Empty TimedBlock name", "Attempted to start a timed block with an empty name. Ignoring");
                return;
            }
            currentData.EndTimedBlock(uniqueBlockName);
        }

        public override void OnPreUpdate()
        {
            if(!IsBenchmarking)
                return;
            if(wasBegunThisFrame)
            {
                wasBegunThisFrame = false;
                return;
            }

            currentData.BeginFrame();
            base.OnPreUpdate();
        }

        public override void OnEndOfFrame()
        {
            if(!IsBenchmarking)
                return;
            base.OnEndOfFrame();
            currentData.EndFrame();
            
            if(endBenchmarkingThisFrame)
                EndBenchmarkingInternal();
        }

        void EndBenchmarkingInternal()
        {
            endBenchmarkingThisFrame = false;
            benchmarkStopwatch?.Stop();
            if(currentData == null)
                return;
            
            currentData.TotalBenchmarkTimespan = benchmarkStopwatch?.Elapsed ?? TimeSpan.Zero;
            Context.Service.Toast(ToastSeverity.Info, "Benchmark Complete", $"Total elapsed time: {currentData.TotalBenchmarkTimespan:c}");
            
            SetActive(false);
            IsBenchmarking = false;
            
            lastBenchmarkDataString = currentData.ToFancyString();
            BroadcastDataInput(nameof(lastBenchmarkDataString));

            currentData = null;
        }
    }
}