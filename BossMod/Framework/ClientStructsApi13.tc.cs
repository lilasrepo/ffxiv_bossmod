using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System.Runtime.InteropServices;

namespace BossMod;

// porting-note(api13): TC-only file. Members newer FFXIVClientStructs names but CS 6966 lacks, supplied as extensions so upstream's call
// sites stay unchanged. Every offset below was read out of the TC client's (2026.11.05) own code (function named per member), not copied blindly;
// every signature is upstream's and has exactly one hit in that client. Drop a member once the TC reference CS ships it.

public enum HotbarSlotApparentActionMode : byte
{
    SkipActionResolution = 0x80,
    None = 0xFF,
}

// only the fields BossMod reads
[StructLayout(LayoutKind.Explicit)]
public struct HotbarUIIntermediate
{
    [FieldOffset(0x14)] public uint ActionId; // written by PrepareSlotForRender right before it calls PopulateIntermediateFromSlot
}

public static unsafe class ClientStructsApi13
{
    public const string PopulateIntermediateFromSlotSig = "E8 ?? ?? ?? ?? 88 83 ?? ?? ?? ?? 48 83 C4 40";

    private static readonly delegate* unmanaged<RaptureHotbarModule.HotbarSlot*, void> _hotbarSlotClear = (delegate* unmanaged<RaptureHotbarModule.HotbarSlot*, void>)Service.SigScanner.ScanText("E8 ?? ?? ?? ?? 44 8B 0B 48 8B CD");

    extension(ref RaptureHotbarModule.HotbarSlot slot)
    {
        // 0xDE here (0xE2 upstream, where the slot grew by 8 bytes): GetSlotAppearance and PrepareSlotForRender switch on it with the same
        // cases, HotbarSlot.Clear resets it to 0xFF, and a negative value skips the per-frame resolution
        public HotbarSlotApparentActionMode ApparentActionMode
        {
            get => (HotbarSlotApparentActionMode)slot.UNK_0xDE;
            set => slot.UNK_0xDE = (byte)value;
        }

        public void Clear()
        {
            fixed (RaptureHotbarModule.HotbarSlot* p = &slot)
                _hotbarSlotClear(p);
        }
    }

    extension(ref ContentsFinderQueueInfo info)
    {
        // OnQueuePop
        public bool PoppedContentIsLimitedLeveling
        {
            get
            {
                fixed (ContentsFinderQueueInfo* p = &info)
                    return *((byte*)p + 0x8D) != 0;
            }
        }
    }

    // lazy: only the debug window calls it
    private static nint _eventObjectPlayAnimation;

    extension(ref EventObject obj)
    {
        // SetSharedTimelineState
        public ushort SharedTimelineState
        {
            get
            {
                fixed (EventObject* p = &obj)
                    return *(ushort*)((byte*)p + 0x1B2);
            }
        }

        public void PlayAnimation(uint sharedTimelineState, uint bitmask, ulong unknown)
        {
            if (_eventObjectPlayAnimation == 0)
                _eventObjectPlayAnimation = Service.SigScanner.ScanText("4C 8B DC 53 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 49 89 6B ?? 48 8B D9 49 89 7B");
            fixed (EventObject* p = &obj)
                ((delegate* unmanaged<EventObject*, uint, uint, ulong, void>)_eventObjectPlayAnimation)(p, sharedTimelineState, bitmask, unknown);
        }
    }
}

// _QTEMash; State/Button/ProgressBar are used at these offsets by its Update, Complete and gauge functions
[StructLayout(LayoutKind.Explicit, Size = 0x268)]
public unsafe struct AddonQTEMash
{
    [FieldOffset(0x238)] public uint State; // 1 = accepting inputs, 2 = success
    [FieldOffset(0x258)] public AtkComponentGaugeBar* ProgressBar;

    private static nint _complete;

    public void Complete()
    {
        if (_complete == 0)
            _complete = Service.SigScanner.ScanText("E8 ?? ?? ?? ?? 33 C9 E8 ?? ?? ?? ?? 33 D2 48 8B CF");
        fixed (AddonQTEMash* p = &this)
            ((delegate* unmanaged<AddonQTEMash*, void>)_complete)(p);
    }
}

// _QTEKeep, _QTEKeepTime; Progress is read and written as a float at this offset by its Update function
[StructLayout(LayoutKind.Explicit, Size = 0x278)]
public struct AddonQTEKeep
{
    [FieldOffset(0x268)] public float Progress; // 0-100
}
