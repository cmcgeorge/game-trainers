namespace RealmsOfArkaniaBladeOfDestiny.Game;

public sealed record ArchetypeInfo(byte Id, string Name, bool IsSpellcaster, string Summary);
public sealed record DeityInfo(byte Id, string Name, string Domain);
public sealed record DiseaseInfo(int Id, string Name, string Effect);
public sealed record PoisonInfo(int Id, string Name, string Effect);

public static class ClassDeityBook
{
    public static readonly IReadOnlyList<ArchetypeInfo> Archetypes =
    [
        new(0,  "None (Empty)", false, "Unoccupied party/NPC slot."),
        new(1,  "Jester",       false, "Agile performer skilled in Acrobatics, Cheat, Instruments, and Thrown Weapons."),
        new(2,  "Hunter",       false, "Wilderness tracker skilled in Missile Weapons, Survival, Track, and Stealth."),
        new(3,  "Warrior",      false, "Front-line fighter with high Sword/Axe skills and heavy armor proficiency."),
        new(4,  "Rogue",        false, "Thief specialist with Pick Locks, Pickpocket, Perception, and Streetwise."),
        new(5,  "Thorwalian",   false, "Brawny northern seafarer with high Strength, Life Energy, and Axe/Cutting skills."),
        new(6,  "Dwarf",        false, "Tough subterranean warrior with highest base LE (40) and high Magic Resistance."),
        new(7,  "Warlock",      true,  "Hexer/Witch spellcaster with domination, curses, and familiar lore."),
        new(8,  "Druid",        true,  "Nature ritualist wielding domination and elemental magic."),
        new(9,  "Magician",     true,  "Academy-trained wizard with the largest Astral Energy pool and all 12 spell schools."),
        new(10, "Green Elf",    true,  "Agile forest-steppe elf blending archery with nature and healing magic."),
        new(11, "Ice Elf",      true,  "Hardy northern elf attuned to cold survival and frost/nature spells."),
        new(12, "Silvan Elf",   true,  "Woodland elf combining strong bowmanship with Fulminictus and Balm.")
    ];

    public static readonly IReadOnlyList<DeityInfo> Deities =
    [
        new(0,  "None",     "No patron deity"),
        new(1,  "Praios",   "Lord of the Sun, Truth, Law, and Authority"),
        new(2,  "Rondra",   "Goddess of Valor, Honorable Combat, Swords, and Thunder"),
        new(3,  "Efferd",   "God of the Sea, Waves, Wind, and Seafarers"),
        new(4,  "Travia",   "Goddess of the Hearth, Hospitality, Fidelity, and Home"),
        new(5,  "Boron",    "God of Death, Sleep, Silence, and Oblivion"),
        new(6,  "Hesinde",  "Goddess of Wisdom, Magic, Science, and Art"),
        new(7,  "Firun",    "God of Winter, Ice, the Hunt, and Self-Reliance"),
        new(8,  "Tsa",      "Goddess of Youth, Renewal, Peace, and Rebirth"),
        new(9,  "Phex",     "God of Thieves, Night, Commerce, Cunning, and Luck"),
        new(10, "Peraine",  "Goddess of Healing, Herbs, Medicine, and Agriculture"),
        new(11, "Ingerimm", "God of the Forge, Fire, Craftsmanship, and Dwarves"),
        new(12, "Rahja",    "Goddess of Love, Wine, Beauty, Horses, and Ecstasy"),
        new(13, "Swafnir",  "Thorwalian Whale God of the Northern Seas and Courage"),
        new(14, "Ifirn",    "Goddess of Mildness, Spring, and Merciful Hunting")
    ];

    public static readonly IReadOnlyList<DiseaseInfo> Diseases =
    [
        new(1, "Tetanus",           "Wound infection from rusty weapons or beast bites; drains ST and LE."),
        new(2, "Numbskull",         "Fever caused by undead (mummies/zombies); drains WD and CR."),
        new(3, "Blue Cough",        "Severe respiratory affliction from cold damp travel; drains ST and AG."),
        new(4, "Paralysis",         "Stiffening sickness that steadily reduces AG and DX until petrified."),
        new(5, "Battlefield Fever", "Deadly wound sepsis; heavy daily LE loss unless treated with herbs/Balm."),
        new(6, "Frostbite",         "Tissue damage from freezing exposure without winter coats/blankets."),
        new(7, "Rabies",            "Transmitted by diseased wolves/rats/bats; causes berserk fits and LE loss.")
    ];

    public static readonly IReadOnlyList<PoisonInfo> Poisons =
    [
        new(1, "Shurin-Bulb Poison", "Weapon venom extracted from Shurin-Bulbs; drains Life Energy and Strength."),
        new(2, "Arax Poison",        "Paralytic spider venom; reduces Agility, Dexterity, and AT/PA."),
        new(3, "Fear Poison",        "Hallucinogenic toxin that spikes Negative Phobias and reduces Courage."),
        new(4, "Sleeping Poison",    "Sedative toxin that induces unconsciousness and deep sleep."),
        new(5, "Golden Glue",        "Sticky alchemical contact toxin that immobilizes and lowers Agility."),
        new(6, "Toadstool Poison",   "Fungal toxin from Slimy Toadstools; causes nausea and continuous LE damage."),
        new(7, "Lotus Poison",       "Potent Black Lotus toxin; rapidly drains Astral and Life Energy."),
        new(8, "Kukris",             "Deadly assassin's blade venom; causes severe ongoing Life Energy loss."),
        new(9, "Bane Dust",          "Alchemical dust fatal to magic and vitality; severe LE and attribute drain.")
    ];

    public static bool IsSpellcaster(byte archetypeId) =>
        archetypeId < Archetypes.Count && Archetypes[archetypeId].IsSpellcaster;

    public static string GetArchetypeName(byte id) =>
        id < Archetypes.Count ? Archetypes[id].Name : $"Unknown ({id})";

    public static string GetDeityName(byte id) =>
        id < Deities.Count ? Deities[id].Name : $"None ({id})";
}
