using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Application.Network;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace BossMod.Network;

public sealed partial class PingTracker(IPluginLog logger) : IDisposable
{
    public float LastRTT { get; private set; }

    private readonly CancellationTokenSource Cts = new();

    public void Run()
    {
        Task.Run(Loop);
    }

    private async Task Loop()
    {
        var token = Cts.Token;

        while (!token.IsCancellationRequested)
        {
            unsafe
            {
                Fetch();
            }

            await Task.Delay(3000, token).ConfigureAwait(true);
        }
    }

    private unsafe void Fetch()
    {
        // B1(api13): ZoneClient.Host is absent from FFXIVClientStructs 6966 and the 0xA70 NetworkModule offset is game-7.5-derived; RTT is not measured on TC (LastRTT stays 0, the pre-refresh behaviour)
    }

    public void Dispose()
    {
        logger.Info("Shutting down");
        Cts.Cancel();
        Cts.Dispose();
    }

    private static ulong GetAddressLastRTT(IPAddress addr)
    {
        var addressBytes = addr.GetAddressBytes();
        var raw = BitConverter.ToUInt32(addressBytes);

        var hopcount = 0u;
        var rtt = 0u;

        return GetRTTAndHopCount(raw, ref hopcount, 51, ref rtt) == 1 ? rtt : 0;
    }

    [LibraryImport("Iphlpapi.dll", EntryPoint = "GetRTTAndHopCount", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int GetRTTAndHopCount(uint address, ref uint hopCount, uint maxHops, ref uint rtt);
}
