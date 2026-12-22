using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Application.Network;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace BossMod.Services;

internal sealed partial class PingService(IPluginLog logger) : IHostedService, IDisposable
{
    public float LastRTT { get; private set; }

    private CancellationTokenSource Source = new();
    private Task UpdateTask = Task.CompletedTask;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        Source = new();

        var token = Source.Token;
        UpdateTask = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                unsafe
                {
                    Fetch();
                }

                await Task.Delay(3000, token).ConfigureAwait(true);
            }
        }, token);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Source.CancelAsync().ConfigureAwait(true);

        // task is intentionally not awaited, GetRTTAndHopCount blocks for a pretty long time, and unlike config saver service we don't care about race conditions
    }

    public void Dispose()
    {
        Source.Dispose();
    }

    private unsafe void Fetch()
    {
        // B1(api13): ZoneClient.Host is absent from FFXIVClientStructs 6966 and the 0xA70 NetworkModule offset is game-7.5-derived; RTT is not measured on TC (LastRTT stays 0, the pre-refresh behaviour)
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
