using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static System.FormattableString;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // FrameTimingManager returns delayed samples. Keep them separate from
        // the stopwatch intervals used for FPS, percentile and missed frames.
        sealed class FrameCosts
        {
            public const string Header=",AvgCpuFrameMs,CpuSamples,AvgMainThreadMs,MainSamples,"+
                "AvgRenderThreadMs,RenderSamples,AvgGpuFrameMs,GpuSamples";
            public const string RejectedHeader=",CpuRejected,MainRejected,RenderRejected,GpuRejected";

            readonly bool enabled=FrameTimingManager.IsFeatureEnabled();
            readonly FrameTiming[] latest=new FrameTiming[1];
            readonly List<FrameTiming> samples;
            readonly int[] boundaries;
            struct Totals
            {
                public Mean cpu,main,render,gpu;
            }
            readonly Totals[] totals;
            int interval;
            ulong lastStart;
            int leadIn=8;

            public FrameCosts(int intervals,bool export)
            {
                // The player needs just four running means per interval.
                // Reserve raw capture storage before the automated warm-up.
                totals=new Totals[intervals];
                if(!export) return;
                samples=new List<FrameTiming>(8192*intervals);
                boundaries=new int[intervals+1];
            }

            public void Capture(bool measuring)
            {
                if(!enabled) return;
                FrameTimingManager.CaptureFrameTimings();
                if(FrameTimingManager.GetLatestTimings(1,latest)==0) return;
                var frame=latest[0];
                if(frame.frameStartTimestamp<=lastStart) return;
                lastStart=frame.frameStartTimestamp;
                // Discard delayed warm-up frames without skipping wall samples.
                if(!measuring) return;
                if(leadIn>0)
                {
                    leadIn--;
                    return;
                }
                samples?.Add(frame);
                ref var row=ref totals[interval];
                row.cpu.Add(frame.cpuFrameTime);
                row.main.Add(frame.cpuMainThreadFrameTime);
                row.render.Add(frame.cpuRenderThreadFrameTime);
                row.gpu.Add(frame.gpuFrameTime);
            }

            struct Mean
            {
                int count;
                double total;
                public int Rejected { get; private set; }
                public void Add(double ms)
                {
                    // A delayed channel reporting longer than a whole route
                    // is unusable. Retain the raw report and other channels.
                    if(!(ms>0 && ms<=TourSeconds*1000))
                    {
                        Rejected++;
                        return;
                    }
                    count++;
                    total+=ms;
                }

                public string Columns => count==0?",N/A,0":Invariant($",{total/count:F3},{count}");
            }

            // Split by arrival time. Never restart capture or discard another
            // lead-in when crossing a 20 s boundary in a sustained run.
            public void EndInterval()
            {
                interval++;
                if(samples!=null) boundaries[interval]=samples.Count;
            }

            public string Summary(int interval,bool audit)
            {
                var row=totals[interval];
                string means=row.cpu.Columns+row.main.Columns+row.render.Columns+row.gpu.Columns;
                return audit ? means+Invariant($",{row.cpu.Rejected},{row.main.Rejected},{row.render.Rejected},{row.gpu.Rejected}") : means;
            }

            public void Export(string path)
            {
                using var file=new StreamWriter(path);
                bool split=boundaries.Length>2;
                file.WriteLine("StartTimestamp,CpuFrameMs,MainThreadMs,RenderThreadMs,GpuFrameMs"+(split?",Interval":""));
                for(int n=1;n<boundaries.Length;n++)
                for(int i=boundaries[n-1];i<boundaries[n];i++)
                {
                    var f=samples[i];
                    file.WriteLine(Invariant($"{f.frameStartTimestamp},{f.cpuFrameTime:R},{f.cpuMainThreadFrameTime:R},{f.cpuRenderThreadFrameTime:R},{f.gpuFrameTime:R}")+
                        (split?","+n:""));
                }
            }
        }
    }
}
