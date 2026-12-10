namespace Questron2Trainer.Game;

/// <summary>Information about a single Questron II weapon.</summary>
public sealed record WeaponInfo(int Id, string Name);

/// <summary>
/// The fourteen weapons of Questron II, in the order START.EXE stores and indexes them.
/// The names follow the "Weapons" heading in the EXE's string block. They are addressed through
/// the far-pointer message table at DGROUP:0x1E08. The weapon picker walks that table for
/// 14 entries, and both the readied-weapon byte (<see cref="CharacterFormat.OffWeapon"/>) and the
/// weapons-carried bytes (<see cref="CharacterFormat.OffWeaponCounts"/>) are 0-based indexes
/// into it. The combat code treats ids 11 (Shortbow) and 13 (Crossbow) as the ranged weapons
/// (it asks for a direction), and its damage formula uses id + 2, so later weapons hit harder.
/// An earlier version listed only ten weapons. It left out Staff, Axe, Sabre and Pike, so
/// every id from 3 up named the wrong weapon.
/// </summary>
public static class WeaponBook
{
    public static readonly WeaponInfo[] Weapons =
    {
        new(0, "Dagger"),
        new(1, "Hammer"),
        new(2, "Hatchet"),
        new(3, "Staff"),
        new(4, "Cudgel"),
        new(5, "Rapier"),
        new(6, "Axe"),
        new(7, "Fauchard"),
        new(8, "Sabre"),
        new(9, "Weighted Spear"),
        new(10, "Pike"),
        new(11, "Shortbow"),
        new(12, "Broadsword"),
        new(13, "Crossbow"),
    };

    public static int Count => Weapons.Length;

    /// <summary>Weapon name for an id; <see cref="CharacterFormat.NoEquipment"/> reads as "(none)".</summary>
    public static string Name(int id) =>
        id >= 0 && id < Weapons.Length ? Weapons[id].Name
        : id == CharacterFormat.NoEquipment ? "(none)"
        : $"?({id})";
}
