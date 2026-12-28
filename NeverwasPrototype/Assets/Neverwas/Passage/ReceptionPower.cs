using System.Runtime.InteropServices;
using static System.FormattableString;

namespace Neverwas.Study
{
    public sealed partial class Passage
    {
        // SYSTEM_POWER_STATUS is four bytes followed by two DWORDs. Keep
        // the native read blittable and format only outside the timed route.
        [StructLayout(LayoutKind.Sequential)]
        struct PowerReading
        {
            byte acLineStatus, batteryFlag, batteryLifePercent, systemStatusFlag;
            uint batteryLifeTime, batteryFullLifeTime;

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            [DllImport("kernel32.dll")]
            static extern int GetSystemPowerStatus(out PowerReading status);
#endif
            public static PowerReading Read()
            {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
                if(GetSystemPowerStatus(out var reading)!=0) return reading;
#endif
                return new PowerReading { acLineStatus=255, batteryFlag=255, batteryLifePercent=255, systemStatusFlag=255 };
            }

            public byte Source => acLineStatus;
            public byte Saver => systemStatusFlag;
            public string SourceName => Source==1?"AC":Source==0?"Battery":"Unknown";
            public string SaverName => Saver==1?"On":Saver==0?"Off":"Unknown";
            public string Percent => batteryFlag==128 || batteryLifePercent>100?"N/A":batteryLifePercent.ToString();
            public string Label => $"{SourceName}    /    {(Percent=="N/A"?Percent:Percent+"%")}    /    Saver {SaverName}";
        }

        struct IntervalPower
        {
            public const string Header=",PowerStart,PowerEnd,BatteryStartPct,BatteryEndPct,SaverStart,SaverEnd,"+
                "PowerChanges,SaverChanges,PowerSamples";
            PowerReading start,end;
            int sourceChanges,saverChanges,samples;

            public void Sample(PowerReading reading)
            {
                if(samples++==0) start=reading;
                else
                {
                    if(end.Source!=reading.Source) sourceChanges++;
                    if(end.Saver!=reading.Saver) saverChanges++;
                }
                end=reading;
            }

            public string Columns => Invariant($",{start.SourceName},{end.SourceName},{start.Percent},{end.Percent},{start.SaverName},{end.SaverName},{sourceChanges},{saverChanges},{samples}");
        }
    }
}
