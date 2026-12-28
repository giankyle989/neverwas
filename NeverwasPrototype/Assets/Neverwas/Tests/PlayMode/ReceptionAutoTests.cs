#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Neverwas.Tests
{
    public sealed class ReceptionAutoTests
    {
        const BindingFlags Instance=BindingFlags.NonPublic | BindingFlags.Instance;
        static Type Study => Type.GetType("Neverwas.Study.Passage, Assembly-CSharp",true);

        [UnityTest]
        public IEnumerator LosingFocusDuringAutoStopsTimingAndAllowsManualStress()
        {
            var preview=Study.GetField("previewGallery",BindingFlags.NonPublic | BindingFlags.Static);
            preview.SetValue(null,true);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Neverwas/Passage/Passage.unity",
                    new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
            }
            finally { preview.SetValue(null,false); }
            var game=(MonoBehaviour)GameObject.Find("Passage 03").GetComponent(Study);
            void Call(string name,params object[] args) => Study.GetMethod(name,Instance).Invoke(game,args);
            object Read(string name) => Study.GetField(name,Instance).GetValue(game);
            try
            {
                Call("OnApplicationFocus",true);
                Assert.AreEqual(false,Read("autoRunning"),"Editor preview should stay manual");
                Call("StartAuto");
                Assert.AreEqual(true,Read("autoRunning"));
                Assert.IsNotNull(Read("autoReport"));
                // Let the trial enter its warm-up without resizing the Editor.
                Call("StartStress");
                yield return null;
                yield return null;
                Assert.IsNotNull(Read("benchmark"));
                StringAssert.Contains("Native",(string)Read("benchmarkProgress"));
                Call("OnApplicationFocus",false);
                Assert.AreEqual(false,Read("autoRunning"));
                Assert.IsNull(Read("autoReport"));
                Assert.IsNull(Read("benchmark"));
                Assert.IsNull(Read("benchmarkFile"));
                StringAssert.Contains("focus",(string)Read("autoError"));
                StringAssert.Contains("interrupted",(string)Read("benchmarkSummary"));
                Call("OnApplicationFocus",true);
                Assert.AreEqual(true,Read("menuOpen"));
                Assert.AreEqual(1,Read("detailIndex"));
                Call("StartStress");
                Assert.IsNotNull(Read("benchmark"));
                Call("CancelBenchmark");
                Assert.IsNull(Read("benchmark"));
                Assert.IsNull(Read("benchmarkFile"));
                StringAssert.Contains("cancelled",(string)Read("benchmarkSummary"));
            }
            finally { game.enabled=false; }
        }
    }

    public sealed class ReceptionReportTests
    {
        const string Header="GPU,API,Width,Height,RenderScale,Guests,Preset,Frames,Seconds,AverageFPS,P95ms,FramesOver16.67ms,"+
            "WorstMs,AvgCpuFrameMs,CpuSamples,AvgMainThreadMs,MainSamples,AvgRenderThreadMs,RenderSamples,AvgGpuFrameMs,"+
            "GpuSamples,CpuRejected,MainRejected,RenderRejected,GpuRejected,Walkers,Interval,PowerStart,PowerEnd,"+
            "BatteryStartPct,BatteryEndPct,SaverStart,SaverEnd,PowerChanges,SaverChanges,PowerSamples";
        static readonly string[] Comparison={"Reference","Native","Balanced","Speed"};
        static readonly string[] Profile={"Native","Unprimed","NoCrowd","Empty10","NoShadows","NoPost",
            "NoHall","NoBloom","ReferenceHall","ReferenceCrowd"};
        static Type Report => Type.GetType("Neverwas.Study.Passage+AutoReport, Assembly-CSharp",true);
        object report;
        string root,primary,fallback;

        [SetUp]
        public void CreateFolders()
        {
            root=Path.Combine(Path.GetTempPath(),"Passage-"+Guid.NewGuid().ToString("N"));
            primary=Directory.CreateDirectory(Path.Combine(root,"Game")).FullName;
            fallback=Directory.CreateDirectory(Path.Combine(root,"Documents")).FullName;
        }

        [TearDown]
        public void RemoveFolders() => Directory.Delete(root,true);

        void Begin()
        {
            report=Activator.CreateInstance(Report);
            Report.GetMethod("Prepare").Invoke(report,new object[]{primary,fallback});
        }

        string Save(bool expected)
        {
            object[] args={primary,fallback,null,null};
            bool saved=(bool)Report.GetMethod("TrySave").Invoke(report,args);
            Assert.AreEqual(expected,saved,(string)args[3]);
            if(!saved)
            {
                Assert.IsNull(args[2]);
                Assert.IsNotEmpty((string)args[3]);
            }
            return (string)args[2];
        }

        void Add(int stage,int width,int height,string preset,int interval,string row)
        {
            Report.GetMethod("Add").Invoke(report,new object[]{stage,width,height,preset,interval,Header,row});
        }

        // Compare every original column byte for byte, including an escaped GPU name.
        string[] Fill(int count=74)
        {
            var expected=new string[count];
            for(int i=0;i<count;i++)
            {
                int stage=i<30?1:i<60?2:i<64?3:4;
                string test=stage<3?"Stress":stage==3?"Comparison":"Profile";
                int width=stage==2?1280:1920, height=stage==2?720:1080;
                string preset=stage<3?"Native":stage==3?Comparison[i-60]:Profile[i-64];
                string scale=preset=="Balanced"?"0.75":preset=="Speed"?"0.5":"1";
                int guests=preset=="NoCrowd" || preset=="Empty10"?0:150;
                int interval=stage<3?i%30+1:1;
                string row=$"\"GPU, \"\"test\"\"\",Direct3D11,{width},{height},{scale},{guests},{preset},"+
                    "600,20.00000,30.00,34.000,600,35.000,32.000,592,15.000,592,14.000,592,N/A,0,0,0,0,1,"+
                    $"{guests},{interval},Battery,Battery,73,72,Off,Off,0,0,21";
                Add(stage,width,height,preset,interval,row);
                expected[i]=$"{stage},{test},{row}";
            }
            return expected;
        }

        string Complete(string path)
        {
            Begin();
            var expected=Fill();
            Assert.AreEqual(path,Save(true));
            var lines=File.ReadAllLines(path);
            Assert.AreEqual(75,lines.Length);
            Assert.AreEqual("Build,RunId,Stage,Test,"+Header,lines[0]);
            string id=lines[1].Split(',')[1];
            Assert.IsNotEmpty(id);
            for(int i=0;i<expected.Length;i++)
                Assert.AreEqual($"Passage-11-Auto,{id},"+expected[i],lines[i+1],"Row "+(i+1));
            return id;
        }

        [Test]
        public void IncompleteRerunArchivesTheLastResultAndCannotPublish()
        {
            string path=Path.Combine(primary,"data.csv");
            string first=Complete(path);
            var original=File.ReadAllBytes(path);
            Save(false);
            Begin();
            Assert.IsFalse(File.Exists(path));
            Fill(73);
            Save(false);
            Assert.IsFalse(File.Exists(path));
            Assert.AreEqual(0,Directory.GetFiles(root,"data.csv",SearchOption.AllDirectories).Length);
            Assert.AreNotEqual(first,Complete(path));
            var history=Directory.GetFiles(Path.Combine(primary,"history"),"*.csv");
            Assert.AreEqual(1,history.Length);
            CollectionAssert.AreEqual(original,File.ReadAllBytes(history[0]));
        }

        [Test]
        public void OccupiedPrimaryUsesFallbackAndBlockedFallbackReportsFailure()
        {
            string path=Path.Combine(primary,"data.csv");
            File.WriteAllText(path,"foreign");
            string alternate=Path.Combine(fallback,"Passage","data.csv");
            Complete(alternate);
            Begin();
            Assert.IsFalse(File.Exists(alternate));
            File.WriteAllText(alternate,"appeared during trial");
            Fill();
            Save(false);
            Assert.AreEqual("foreign",File.ReadAllText(path));
            Assert.AreEqual("appeared during trial",File.ReadAllText(alternate));
            Assert.IsEmpty(Directory.GetFiles(root,"*.tmp",SearchOption.AllDirectories));
        }

        [Test]
        public void UnavailableFoldersReturnFailureAndNoResultPath()
        {
            primary=Path.Combine(primary,"blocked");
            fallback=Path.Combine(fallback,"blocked");
            File.WriteAllText(primary,"blocked");
            File.WriteAllText(fallback,"blocked");
            Begin();
            Fill();
            Save(false);
            Assert.IsEmpty(Directory.GetFiles(root,"*.csv",SearchOption.AllDirectories));
        }

        [Test]
        public void WrongDimensionsDuplicateIntervalsAndWrongPresetCannotAdvance()
        {
            void Reject(int stage,int width,int height,string preset,int interval)
            {
                var error=Assert.Throws<TargetInvocationException>(()=>Add(stage,width,height,preset,interval,"invalid"));
                Assert.IsInstanceOf<InvalidOperationException>(error.InnerException);
            }
            Begin();
            Reject(1,1280,720,"Native",1);
            Begin();
            Fill(1);
            Reject(1,1920,1080,"Native",1);
            Begin();
            Fill(60);
            Reject(3,1920,1080,"Native",1);
            Save(false);
        }
    }
}
#endif
