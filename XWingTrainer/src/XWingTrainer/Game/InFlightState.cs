namespace XWingTrainer.Game;

/// <summary>
/// Snapshot of the live <c>BWING.EXE</c> <c>DGROUP</c> cheat flags, cheat-disqualification flag,
/// active pilot name, and (when in flight) the player's starfighter craft state struct pointed to by <c>[DGROUP:0xBFAE]</c>.
/// </summary>
public sealed record InFlightState(
    string ActivePilotName,
    bool UnlimitedWeapons,
    bool Invulnerability,
    bool StarfighterCollisionEnabled,
    ushort CheatDisqualifiedFlag,
    bool IsInFlight,
    ushort PlayerCraftOffset,
    short PlayerObjectIndex,
    ushort HullDamageTaken,
    ushort HullMaxThreshold,
    short FrontShields,
    short RearShields,
    byte PrimaryLaserCharge,
    byte SecondaryLaserCharge,
    byte WarheadCountPrimary,
    byte WarheadCountSecondary)
{
    public bool NoCollisionsCheatActive => !StarfighterCollisionEnabled;

    public int HullIntegrityPercent
    {
        get
        {
            if (!IsInFlight || HullMaxThreshold == 0) return 100;
            if (HullDamageTaken >= HullMaxThreshold) return 0;
            return (int)Math.Round(100.0 * (HullMaxThreshold - HullDamageTaken) / HullMaxThreshold);
        }
    }
}
