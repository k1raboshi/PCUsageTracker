using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace PCUsageTracker.Services;

public static class SoundDetector
{
    public static HashSet<string> GetPlayingApps() => GetApps(DataFlow.Render);
    public static HashSet<string> GetRecordingApps() => GetApps(DataFlow.Capture);
    private static HashSet<string> GetApps(DataFlow flow)
    {
        var apps = new HashSet<string>();
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            using var devices = enumerator.EnumerateAudioEndPoints(flow, DeviceState.Active);

            foreach (var device in devices)
            {
                using (device)
                {
                    var sessions = device.AudioSessionManager.Sessions;
                    for (int i = 0; i < sessions.Count; i++)
                    {
                        using var session = sessions[i];

                        if (session.IsSystemSoundsSession) continue;
                        if (session.State != AudioSessionState.AudioSessionStateActive) continue;
                        if (flow is DataFlow.Render && session.AudioMeterInformation.MasterPeakValue <= 0) continue;

                        if (GetProcessName(session.GetProcessID) is { } name && name != "audiodg")
                            apps.Add(name);
                    }
                }
            }
        }
        catch (COMException) { }
        return apps;
    }

    private static string? GetProcessName(uint ProcessID)
    {
        try
        {
            using var process = Process.GetProcessById((int)ProcessID);
            return process.ProcessName;
        }
        catch (ArgumentException) { return null; }
    }
}
