using System;
using System.IO;
using UnityEngine;

namespace Neverwas
{
    [Serializable]
    public sealed class Preferences
    {
        public float size = 1, sensitivity = 1;
        public bool contrast, muted;
    }

    // An accepted day is immutable. A replay never receives a writable replacement.
    public sealed class ProfileStore
    {
        readonly string folder;
        string Record => Path.Combine(folder, "what-we-owe.v1");
        string Settings => Path.Combine(folder, "preferences.v1.json");
        public string Accepted { get; private set; }
        public Preferences Options { get; private set; } = new Preferences();
        public bool Unreadable { get; private set; }

        public static string VisitFolder(string root, string visit)
        {
            if (string.IsNullOrEmpty(visit)) return root;
            // A mistyped visit ID must never silently select the ordinary save.
            return Path.Combine(root, "Visits", Guid.ParseExact(visit, "N").ToString("N"));
        }

        public ProfileStore(string path)
        {
            folder = path;
            try
            {
                if (File.Exists(Record))
                {
                    string value = File.ReadAllText(Record);
                    if (Valid(value)) Accepted = value;
                    else Unreadable = true;
                }
            }
            catch (Exception) { Unreadable = true; }
            try
            {
                if (File.Exists(Settings))
                    Options = JsonUtility.FromJson<Preferences>(File.ReadAllText(Settings)) ?? new Preferences();
                Options.size = Mathf.Clamp(Options.size, 1, 1.35f);
                Options.sensitivity = Mathf.Clamp(Options.sensitivity, .4f, 2);
            }
            catch (Exception) { Options = new Preferences(); }
        }

        static bool Valid(string result) => result == "Nell" || result == "Will and Joan" || result == "Nell, Will and Joan";

        public bool Accept(string result)
        {
            if (!Valid(result) || Accepted != null || Unreadable) return false;
            string temp = Record + "." + Guid.NewGuid().ToString("N");
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(temp, result);
                File.Move(temp, Record);
                Accepted = result;
                return true;
            }
            catch (Exception) { return false; }
            finally { try { if (File.Exists(temp)) File.Delete(temp); } catch (IOException) { } }
        }

        public bool SavePreferences()
        {
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(Settings, JsonUtility.ToJson(Options));
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
