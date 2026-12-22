using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.Game.Group;
using System.Runtime.InteropServices;

namespace BossMod;

internal static class ClientStructsEx
{
    public static bool IsValidAllianceMember(this PartyMember member) => (member.Flags & 1) != 0;

    extension(ref Character c)
    {
        // porting-note(api13): CS 6966 does not name Character.MoveController. Upstream puts it at 0x1F0 with Interpolation at
        // +0x1C0; the last pre-7.4 revision (2eb3b7132) had 0x1E0 + 0x1D0, i.e. the same absolute 0x3B0. CharacterEx below reads
        // two fields of that same block (0x3B0 + 0x10 / + 0x40), so its offsets hold on game 7.3 too.
        public unsafe ref MoveControllerEx MoveControllerEx
        {
            get
            {
                fixed (Character* p = &c)
                    return ref *(MoveControllerEx*)((byte*)p + 0x1F0);
            }
        }
    }

    extension(ref GroupManager.Group g)
    {
        // porting-note(api13): AllianceGroupIndices (0x7FC0) is unnamed in CS 6966, but every neighbour (AllianceMembers end 0x7FC0,
        // PartyId 0x7FC8) and the struct size (0x7FF0) are identical to upstream, so the field sits in the same hole.
        public unsafe byte GetAllianceGroupIndexBySlot(int slot)
        {
            var count = !g.IsAlliance ? 0 : g.IsSmallGroupAlliance ? 6 : 3;
            if ((uint)slot >= (uint)count)
                return 0xFF;
            fixed (GroupManager.Group* p = &g)
            {
                var index = *((byte*)p + 0x7FC0 + slot);
                return index <= (byte)AllianceLetter.F ? index : (byte)0xFF;
            }
        }
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x440)]
internal partial struct MoveControllerEx
{
    [FieldOffset(0x1C0)] public InterpolationState Interpolation;

    [StructLayout(LayoutKind.Explicit, Size = 0x88)]
    public partial struct InterpolationState
    {
        [FieldOffset(0x10)] public float DesiredRotation;
        [FieldOffset(0x14)] public float OriginalRotation;
        [FieldOffset(0x40)] public bool RotationInterpolationInProgress;
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x76F0)]
internal unsafe partial struct ControlEx
{
    // porting-note(category-C): upstream introduced this at 0x7118 in the game-7.3 rescan (b87e9a041, 2025-08-07); 0x7108 was the
    // 7.1 value. Reading the wrong field yields MoveSpeed = 0 -> +Inf path cost -> "won't approach" under AutoDuty.
    [FieldOffset(0x7118)] public float BaseMoveSpeed;

    public static ControlEx* Instance() => (ControlEx*)Control.Instance();
}

[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public struct PlayerMoveControllerFlyInput
{
    [FieldOffset(0x0)] public float Forward;
    [FieldOffset(0x4)] public float Left;
    [FieldOffset(0x8)] public float Up;
    [FieldOffset(0xC)] public float Turn;
    [FieldOffset(0x10)] public float u10;
    [FieldOffset(0x14)] public byte DirMode;
    [FieldOffset(0x15)] public byte HaveBackwardOrStrafe;
}

[StructLayout(LayoutKind.Explicit, Size = 0x140)]
public struct MoveControllerSubMemberForMine
{
    [FieldOffset(0x94)] public byte Spinning;
}

[StructLayout(LayoutKind.Explicit, Size = 0x2370)]
public struct CharacterEx
{
    [FieldOffset(0x3C0)] public float RotationRaw;
    [MarshalAs(UnmanagedType.U1)]
    [FieldOffset(0x3F0)] public bool RotationIsInterpolated;
}
