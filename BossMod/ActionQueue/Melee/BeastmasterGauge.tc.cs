using System.Runtime.InteropServices;

namespace BossMod.BST;

// porting-note(api13): TC-only. FFXIVClientStructs 6966 (TC game 7.20) predates Beastmaster (7.5), and upstream
// dropped its own copy of this struct from ActionQueue/Melee/BST.cs once CS shipped one. Layout is the pre-refresh
// TC/upstream copy; ActiveBattlehorn / KinshipClassification alias the names newer upstream code uses. Beastmaster
// does not exist on TC 7.20 (W-content-Beastmaster), so nothing reads this at runtime.
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public struct BeastmasterGauge
{
    [FieldOffset(0x08)] public byte TPGauge;
    [FieldOffset(0x09)] public byte FamiliarTPGauge;
    [FieldOffset(0x0A)] public byte FamiliarTPAtLastUse;
    [FieldOffset(0x0B)] public byte ActiveBattlehornIndex;
    [FieldOffset(0x0C)] public byte InstinctualComboState;
    [FieldOffset(0x0D)] public BeastmasterAffinity CurrentAffinity;
    [FieldOffset(0x0E)] public byte ChainCount;
    [FieldOffset(0x0F)] public byte KinshipState;
    [FieldOffset(0x10)] public byte InstinctState;

    public readonly byte ActiveBattlehorn => ActiveBattlehornIndex;
    public readonly byte KinshipBattlehornIndex => (byte)(KinshipState & 0b1111);
    public readonly byte Classification => (byte)((KinshipState >> 4) & 0b1111);
    public readonly byte KinshipClassification => Classification;

    public readonly byte NaturalInstinct => (byte)(InstinctState & 0b11);
    public readonly byte MasteredInstinct => (byte)((InstinctState >> 2) & 0b11);
}
