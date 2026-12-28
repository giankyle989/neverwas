using System;
using System.IO;
using System.Text;
using Neverwas.Simulation;

namespace Neverwas
{
    // The stair decisions and the later boardings can have different outcomes.
    public sealed class TitanicRecord
    {
        public bool Ellis => true;
        public bool Alf => true;
        public bool Ada { get; }
        public bool Ivy { get; }
        public bool George { get; }
        public bool Reunited { get; }
        public bool IvyAssisted => IvyEscort != Escort.None;
        public Escort IvyEscort { get; }
        public Relief GeorgeRelief { get; }

        TitanicRecord(bool ada, bool ivy, bool george, bool reunited, Escort escort, Relief relief)
        {
            Ada = ada;
            Ivy = ivy;
            George = george;
            Reunited = reunited;
            IvyEscort = escort;
            GeorgeRelief = relief;
        }

        internal TitanicRecord(TitanicAttempt night) : this(night.AdaBoarded, night.IvyBoarded,
            night.GeorgeBoarded, night.Reunited, night.IvyEscort, night.GeorgeRelief) { }

        internal string Encode() =>
            $"Ellis Ward={Ellis}\nAlf Finch={Alf}\nAda Finch={Ada}\nIvy Bell={Ivy}\nGeorge Reed={George}\n" +
            $"Reunited={Reunited}\nIvyAssisted={IvyAssisted}\nIvyEscort={IvyEscort}\nGeorgeRelief={GeorgeRelief}";

        internal static TitanicRecord Decode(string text)
        {
            // Accept only a complete v1 record, including the two fixed survivors.
            using var reader = new StringReader(text);
            string Read(string key)
            {
                string line = reader.ReadLine();
                if (line == null || !line.StartsWith(key + "=", StringComparison.Ordinal))
                    throw new FormatException(key);
                return line.Substring(key.Length + 1);
            }

            if (!bool.Parse(Read("Ellis Ward")) || !bool.Parse(Read("Alf Finch"))) return null;
            bool ada = bool.Parse(Read("Ada Finch"));
            bool ivy = bool.Parse(Read("Ivy Bell"));
            bool george = bool.Parse(Read("George Reed"));
            bool reunited = bool.Parse(Read("Reunited"));
            bool assisted = bool.Parse(Read("IvyAssisted"));
            if (!(ada || ivy || george)
                || !Enum.TryParse(Read("IvyEscort"), out Escort escort) || !Enum.IsDefined(typeof(Escort), escort)
                || !Enum.TryParse(Read("GeorgeRelief"), out Relief relief) || !Enum.IsDefined(typeof(Relief), relief)
                || (george && relief == Relief.None) || assisted != (escort != Escort.None)) return null;

            var result = new TitanicRecord(ada, ivy, george, reunited, escort, relief);
            return result.Encode() == text ? result : null;
        }
    }

    public sealed class TitanicStore
    {
        readonly string folder;
        string Record => Path.Combine(folder, "titanic.v1");
        public TitanicRecord Accepted { get; private set; }
        public bool Unreadable { get; private set; }

        public TitanicStore(string folder)
        {
            this.folder = folder;
            try
            {
                if (!File.Exists(Record)) return;
                Accepted = TitanicRecord.Decode(File.ReadAllText(Record));
                Unreadable = Accepted == null;
            }
            catch (Exception) { Unreadable = true; }
        }

        public bool Accept(TitanicAttempt night)
        {
            if (Accepted != null || Unreadable || night == null || !night.CanAccept) return false;
            string temp = null;
            try
            {
                var result = new TitanicRecord(night);
                Directory.CreateDirectory(folder);
                temp = Record + "." + Guid.NewGuid().ToString("N");
                byte[] bytes = Encoding.UTF8.GetBytes(result.Encode());
                using (var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    file.Write(bytes, 0, bytes.Length);
                    file.Flush(true);
                }
                // Never replace an earlier acceptance, even from another session.
                File.Move(temp, Record);
                Accepted = result;
                return true;
            }
            catch (Exception) { return false; }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
