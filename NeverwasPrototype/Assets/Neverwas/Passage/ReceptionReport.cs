using System;
using System.IO;
using System.Text;
using static System.FormattableString;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        sealed class AutoReport
        {
            const string GalleryBuild="Passage-11-Auto", Prefix="Build,RunId,Stage,Test,";
            readonly string build;
            readonly string[] profiles;
            readonly string run=Invariant($"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
            readonly StringBuilder csv=new StringBuilder();
            string columns;
            int index;
            bool saved;
            public int CompletedStages { get; private set; }

            public AutoReport() : this(false) { }

            public AutoReport(bool finish)
            {
                build=finish?"Passage-12":GalleryBuild;
                profiles=finish?FinishProfiles:GalleryProfiles;
            }

            public void Add(int stage,int width,int height,string preset,int interval,string header,string row)
            {
                bool stress=stage<=2;
                var names=stage==3?PerformanceNames:profiles;
                if(stage!=CompletedStages+1 || stage>4 ||
                    width!=(stage==2?1280:1920) || height!=(stage==2?720:1080) ||
                    preset!=(stress?"Native":names[index]) || interval!=(stress?index+1:1) ||
                    string.IsNullOrEmpty(header) || (columns!=null && columns!=header) ||
                    string.IsNullOrEmpty(row) || row.Contains("\n") || row.Contains("\r"))
                    throw new InvalidOperationException("Unexpected Passage benchmark row.");

                if(columns==null)
                {
                    columns=header;
                    csv.Append(Prefix).AppendLine(header);
                }
                string test=stress?"Stress":stage==3?"Comparison":"Profile";
                csv.Append(Invariant($"{build},{run},{stage},{test},")).AppendLine(row);
                if(++index==(stress?StressIntervals:names.Length))
                {
                    CompletedStages++;
                    index=0;
                }
            }

            static bool FileError(Exception e) => e is IOException || e is UnauthorizedAccessException ||
                e is System.Security.SecurityException || e is ArgumentException || e is NotSupportedException;

            static string Documents(string folder) => string.IsNullOrEmpty(folder)?null:Path.Combine(folder,"Passage");

            public void Prepare(string folder,string fallback)
            {
                Archive(folder);
                Archive(Documents(fallback));
            }

            // Move only a previous Passage report out of the sendable location.
            // Anything left in place will prevent publication to that path.
            void Archive(string folder)
            {
                if(string.IsNullOrEmpty(folder)) return;
                try
                {
                    string path=Path.Combine(folder,"data.csv");
                    if(!File.Exists(path)) return;
                    using(var reader=File.OpenText(path))
                    {
                        if(reader.ReadLine()?.StartsWith(Prefix,StringComparison.Ordinal)!=true) return;
                        var first=reader.ReadLine();
                        if(first==null || (!first.StartsWith(build+",",StringComparison.Ordinal) &&
                            !first.StartsWith(GalleryBuild+",",StringComparison.Ordinal))) return;
                    }
                    string history=Path.Combine(folder,"history");
                    Directory.CreateDirectory(history);
                    File.Move(path,Path.Combine(history,$"data-{run}-previous.csv"));
                }
                catch(Exception e) when(FileError(e)) { }
            }

            public bool TrySave(string folder,string fallback,out string path,out string error)
            {
                path=null;
                error="Incomplete report. No file saved.";
                if(CompletedStages!=4 || saved) return false;
                if(!Publish(folder,out path) && !Publish(Documents(fallback),out path))
                {
                    error="Could not save data.csv beside Passage.exe or in Documents.";
                    return false;
                }
                saved=true;
                error=null;
                return true;
            }

            bool Publish(string folder,out string path)
            {
                path=null;
                if(string.IsNullOrEmpty(folder)) return false;
                string temporary=null;
                try
                {
                    Directory.CreateDirectory(folder);
                    string target=Path.Combine(folder,"data.csv");
                    string pending=Path.Combine(folder,$"data-{run}.tmp");
                    using(var stream=new FileStream(pending,FileMode.CreateNew,FileAccess.Write))
                    {
                        temporary=pending;
                        using(var writer=new StreamWriter(stream)) writer.Write(csv.ToString());
                    }
                    File.Move(pending,target);
                    path=target;
                    return true;
                }
                catch(Exception e) when(FileError(e))
                {
                    if(temporary!=null)
                        try { File.Delete(temporary); } catch(Exception cleanup) when(FileError(cleanup)) { }
                    return false;
                }
            }
        }
    }
}
