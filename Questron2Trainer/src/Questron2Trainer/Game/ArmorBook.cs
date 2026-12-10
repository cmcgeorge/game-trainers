namespace Questron2Trainer.Game;

/// <summary>Information about a single Questron II armor type.</summary>
public sealed record ArmorInfo(int Id, string Name);

/// <summary>
/// The seven armor types of Questron II, in the order START.EXE stores and indexes them.
/// The names follow the "Armor" heading in the EXE's string block. They are addressed through
/// the far-pointer message table at DGROUP:0x1E44. The armour picker walks that table for
/// 7 entries, and both the worn-armour byte (<see cref="CharacterFormat.OffArmor"/>) and the
/// armour-carried bytes (<see cref="CharacterFormat.OffArmorCounts"/>) are 0-based indexes
/// into it. The damage-taken formula divides by (id + 2), so later armour protects better.
/// </summary>
public static class ArmorBook
{
    public static readonly ArmorInfo[] Armors =
    {
        new(0, "Rawhide"),
        new(1, "Studded Leather"),
        new(2, "Ring Mail"),
        new(3, "Bar Mail"),
        new(4, "Chain Mail"),
        new(5, "Plate Mail"),
        new(6, "Ribbed Plate"),
    };

    public static int Count => Armors.Length;

    /// <summary>Armor name for an id; <see cref="CharacterFormat.NoEquipment"/> (left by an acid trap) reads as "(none)".</summary>
    public static string Name(int id) =>
        id >= 0 && id < Armors.Length ? Armors[id].Name
        : id == CharacterFormat.NoEquipment ? "(none)"
        : $"?({id})";
}
