namespace FountainOfDreamsTrainer.Game;

/// <summary>Which of the game's two lists an entry sits in, and whether it is a mutation.</summary>
public enum SkillKind
{
    /// <summary>Invoked deliberately ("require concentration").</summary>
    Active,
    /// <summary>"Kick in" automatically.</summary>
    Passive,
    /// <summary>A mutation used like an Active skill.</summary>
    ActiveMutation,
    /// <summary>A mutation that works like a Passive skill.</summary>
    PassiveMutation,
}

/// <summary>
/// A Fountain of Dreams skill or mutation: its id, the name the game's <c>HDSPCT</c> table gives
/// it (without that table's display/marker characters), its kind, and the manual's description.
/// The character's level in it is the byte at record
/// <c><see cref="CharacterFormat.OffSkills"/> + <see cref="Id"/></c>.
/// </summary>
/// <param name="Id">0..15 = the Active list, 16..31 = the Passive list, in <c>HDSPCT</c> order.</param>
/// <param name="Name">The <c>HDSPCT</c> name, minus the leading <c>*</c> and trailing <c>!!</c>.</param>
/// <param name="InManual">
/// Whether the game manual describes it. <c>HDSPCT</c> marks its other entries with a trailing
/// <c>!!</c> (Electronics and Corruption carry the mark too, although the manual lists both), and
/// no profession or shipped character starts with any of the unlisted ones.
/// </param>
public sealed record SkillInfo(int Id, string Name, SkillKind Kind, bool InManual, string Description = "")
{
    /// <summary>Offset of this skill's level byte within a character record.</summary>
    public int RecordOffset => CharacterFormat.OffSkills + Id;

    public string KindLabel => Kind switch
    {
        SkillKind.Active => "Active skill",
        SkillKind.Passive => "Passive skill",
        SkillKind.ActiveMutation => "Active mutation",
        _ => "Passive mutation",
    };

    public string FullDescription => string.Join("  ", new[]
    {
        $"{KindLabel}.",
        Description,
        InManual ? "" : "Not in the manual.",
    }.Where(s => !string.IsNullOrEmpty(s)));
}

/// <summary>
/// The Fountain of Dreams skill table, in the game's own id order.
///
/// [Static] Transcribed from the shipped <c>HDSPCT</c> file, which both <c>FOD.EXE</c> and
/// <c>KEH.EXE</c> load: its header words are 7 (attributes), 16 (Active entries) and 16 (Passive
/// entries), and the 32 skill records (22 bytes each: a 20-byte name and a word) start at file
/// offset 0x126. A character record keeps one level byte per entry — the 16 Active levels at
/// +0x24 and the 16 Passive levels at +0x34 (<c>KEH.EXE</c> reads <c>[record + i + 0x24]</c> and
/// <c>[record + i + 0x34]</c> in parallel loops, unpacked image 0x14A4/0x14FF). The shipped
/// <c>DISK1</c> default character carries exactly the manual's Mechanic skills (Bomb/Alarm
/// Disarm, Mechanics / Demolitions, Brawling) under this numbering. The manual lists 8 Active and
/// 12 Passive skills; Brawling (the manual's "Hand to Hand") and Handgun are Passive. The
/// mutations share the two lists. Descriptions paraphrase the manual.
/// </summary>
public static class SkillBook
{
    /// <summary>Number of entries in each of the Active and Passive lists (<c>HDSPCT</c> header).</summary>
    public const int ListLength = 16;

    /// <summary>Every <c>HDSPCT</c> skill entry; <c>Skills[i].Id == i</c>.</summary>
    public static readonly IReadOnlyList<SkillInfo> Skills = new SkillInfo[]
    {
        // --- Active list (record +0x24..+0x33) ---
        new(0,  "Medic",             SkillKind.Active, true,  "Dress wounds and revive the unconscious; does not cure disease or poison."),
        new(1,  "Lockpick",          SkillKind.Active, true,  "Open locked doors, drawers and lids."),
        new(2,  "Forgery",           SkillKind.Active, false),
        new(3,  "Climb",             SkillKind.Active, true,  "Climb any surface."),
        new(4,  "Pharmacy",          SkillKind.Active, true,  "Identify drugs and Obeah concoctions; treat poison and venomous bites or stings."),
        new(5,  "Bomb/Alarm Disarm", SkillKind.Active, true,  "Defuse explosive devices and switch off alarm systems."),
        new(6,  "Mechanics",         SkillKind.Active, true,  "Maintain and repair mechanical relics; needs the right tools."),
        new(7,  "Electronics",       SkillKind.Active, true,  "Keep electronic gear working; needs the right tools."),
        new(8,  "Cryptography",      SkillKind.Active, false),
        new(9,  "Pickpocket",        SkillKind.Active, false),
        new(10, "FODDY FOD",         SkillKind.Active, false, "Placeholder name in HDSPCT."),
        new(11, "Doctor",            SkillKind.Active, true,  "Complicated medical procedures such as curing rabies and radiation sickness."),
        new(12, "Chameleon",         SkillKind.ActiveMutation, true,  "Limited shape-changing of body parts, down to finger- and palm-prints."),
        new(13, "Shriek",            SkillKind.ActiveMutation, true,  "Stuns hostile creatures; Shriek affects several groups in a combat."),
        new(14, "Stun",              SkillKind.ActiveMutation, true,  "Stuns hostile creatures; Stun affects one group in a combat."),
        new(15, "Corruption",        SkillKind.ActiveMutation, true,  "Makes devices break or become inoperable."),

        // --- Passive list (record +0x34..+0x43) ---
        new(16, "Perception",        SkillKind.Passive, true,  "Notice small details: locked drawers, secret doors."),
        new(17, "Stealth",           SkillKind.Passive, true,  "Move silently and unseen."),
        new(18, "Languages",         SkillKind.Passive, true,  "Understand foreign languages and dialects."),
        new(19, "Demolitions",       SkillKind.Passive, true,  "Use and identify explosives."),
        new(20, "Brawling",          SkillKind.Passive, true,  "The manual's \"Hand to Hand\": unarmed combat, modified by ST and DX."),
        new(21, "Blades",            SkillKind.Passive, true,  "Knives, machetes and other edged weapons."),
        new(22, "Handgun",           SkillKind.Passive, true,  "All handguns, automatic or not."),
        new(23, "Rifle",             SkillKind.Passive, true,  "The manual's \"Single Fire Rifle\": old single-chambered long guns."),
        new(24, "Auto Weapon",       SkillKind.Passive, true,  "The manual's \"Automatic Weapon\": automatic and semi-automatic guns other than handguns."),
        new(25, "Boating",           SkillKind.Passive, false),
        new(26, "Gunsmith",          SkillKind.Passive, true,  "Repair firearms; needed to unjam them."),
        new(27, "Swim",              SkillKind.Passive, true,  "Swim in the direction you choose."),
        new(28, "Evasion",           SkillKind.Passive, true,  "Get out of the way in a fight."),
        new(29, "Gambling",          SkillKind.Passive, false),
        new(30, "Mutant Recog",      SkillKind.PassiveMutation, false),
        new(31, "Camouflage",        SkillKind.PassiveMutation, true,  "Blend into the background: still visible, but much harder to hit."),
    };

    public static string SkillName(int id) =>
        id >= 0 && id < Skills.Count ? Skills[id].Name : $"Skill #{id}";

    public static SkillInfo? Find(int id) => id >= 0 && id < Skills.Count ? Skills[id] : null;
}
