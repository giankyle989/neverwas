#if DEVELOPMENT_BUILD
using UnityEngine;
using System;
using System.IO;
using Neverwas.Simulation;

namespace Neverwas
{
    public sealed partial class AttemptController
    {
        // Distinct development-player launches share a disposable directory under QA.
        bool ExerciseProfile(string[] args)
        {
            int i = Array.IndexOf(args, "-nwprofile");
            if (i < 0 || i+2 >= args.Length || !Guid.TryParse(args[i+1], out var id)) return false;
            checking = true;
            string folder = Path.Combine(Application.persistentDataPath, "QA", id.ToString("N"));
            string pass = args[i+2];
            store = new ProfileStore(folder);
            if (pass == "first")
            {
                Expect(store.Accepted == null, "clean profile");
                Begin();
                day.Commit(Intent.Warn);
                day.Commit(Intent.Bind);
                day.Advance(720);
                RefreshWorld();
                Switch(Page.Confirm);
                entered = -1;
                Choose(0);
                Expect(page == Page.Decision && new ProfileStore(folder).Accepted == null, "cancel is free");
                entered = -1;
                Choose(2);
                string file = Path.Combine(folder, "what-we-owe.v1");
                Directory.CreateDirectory(file);
                entered = -1;
                Choose(1);
                Expect(page == Page.Confirm && failure != null && store.Accepted == null, "failed save leaves confirmation open");
                Directory.Delete(file);
                entered = -1;
                Choose(1);
                Expect(page == Page.End && store.Accepted == "Nell", "retry write");
            }
            else
            {
                Expect(store.Accepted == "Nell", "record survived relaunch");
                if (pass == "replay")
                {
                    Begin();
                    day.Advance(240);
                    day.Commit(Intent.Inspect);
                    day.Commit(Intent.Stage);
                    day.Commit(Intent.Request);
                    day.Advance(720);
                    RefreshWorld();
                    Switch(Page.Decision);
                    Expect(day.B && !day.A && Labels()[2] == "End replay", "read-only replay decision");
                    entered = -1;
                    Choose(2);
                    Expect(page == Page.End && store.Accepted == "Nell", "replay preserves saved day");
                }
            }
            Debug.Log("NW PROFILE " + pass + " failures=" + errors);
            Application.Quit(errors == 0 ? 0 : 1);
            return true;
        }
    }
}
#endif
