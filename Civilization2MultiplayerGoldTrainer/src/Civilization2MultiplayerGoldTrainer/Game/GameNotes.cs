namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>The "How it works" text on the Reference tab: what the trainer touches, and what was checked.</summary>
public static class GameNotes
{
    public const string Text =
        "HOW THE TRAINER FINDS THE GAME\n" +
        "Civilization II keeps its whole world — rules, civilizations, cities, units — in fixed arrays inside " +
        "civ2.exe's own data, and the program never moves in memory. The trainer adds the offsets recovered for " +
        "the Multiplayer Gold Edition CD build (5.2.5f, 16 November 1998) to wherever Windows loaded the program, " +
        "then proves the result before using it: the improvement table must be 67 records and the unit type table " +
        "62, each numbered consecutively the way the game's rule loader numbers them. For any other build it finds " +
        "the same two tables by that shape instead. There is no value scanning.\n\n" +

        "ONE EDITOR, TWO SOURCES\n" +
        "A saved game is those same arrays written to disk byte for byte. So Open save file gives you every tab on " +
        "a .SAV or .SCN, with one difference: holds and freezes need a running game. A save is only changed when " +
        "you click Write save file, and the first write keeps the original as <name>.bak.\n\n" +

        "WHAT EACH EDIT WRITES\n" +
        "• Treasury — the civilization's gold. The game keeps it between 0 and 30,000 and cuts anything larger " +
        "back at the end of the turn.\n" +
        "• Rates — tax and science, in tenths; luxury is the remainder.\n" +
        "• Advances — granting one writes exactly what the game's own Technology Advance cheat writes: the " +
        "civilization's own flag for it, its count of advances, and its bit in the game's table of who knows what.\n" +
        "• City size, food box, shield box, name and what it is building — one field each.\n" +
        "• Buildings — a bit per building in the city's record. Wonders are different: each stands in exactly one " +
        "city, kept in one table for the whole game, so moving one is a single write.\n" +
        "• Units — Damage is hit points LOST and Moves spent is movement USED, so zero is a fresh unit. Veteran is " +
        "one flag. Type changes what the unit is.\n" +
        "• Reveal map — the game's own display switch. Mark explored — permanent, one bit per square plus your " +
        "civilization's copy of the map.\n\n" +

        "WHAT IT DELIBERATELY DOES NOT DO\n" +
        "• It never writes to the game's code, only to its data.\n" +
        "• It does not create or move units. A unit's position is also recorded on the map square it stands on " +
        "and in the chain of units stacked there; creating one is the game's own job — its Cheat menu has Create " +
        "Unit (Shift+F1).\n" +
        "• It does not write while more than one human is playing: editing one side of a shared game " +
        "desynchronises it.\n\n" +

        "THE GAME'S OWN CHEAT MENU\n" +
        "Civilization II has a Cheat menu of its own (Ctrl+K toggles it): Create Unit Shift+F1, Reveal Map Shift+F2, " +
        "Set Human Player Shift+F3, Set Game Year Shift+F4, Kill Civilization Shift+F5, Technology Advance Shift+F6, " +
        "Edit Technologies Ctrl+Shift+F6, Force Government Shift+F7, Change Terrain At Cursor Shift+F8, Destroy All " +
        "Units At Cursor Ctrl+Shift+D, Change Money Shift+F9, Edit Unit Ctrl+Shift+U, Edit City Ctrl+Shift+C, Edit " +
        "King Ctrl+Shift+K. Enabling it warns that this will be recorded in your game score and sets a marker in the " +
        "game. Nothing the trainer does sets that marker; the World tab shows it and can clear it.\n\n" +

        "RUNNING THE GAME ON 64-BIT WINDOWS\n" +
        "Two things stop the CD version from running as shipped. It will not start without its disc in a CD-ROM " +
        "drive (it looks for civ2\\civ2.exe on each one), so mount the disc image first. And it crashes the moment " +
        "a text box opens — naming yourself, naming a city — because it stores a pointer at one offset in the edit " +
        "control's private data and reads it back from another, an offset that was right on 32-bit Windows only. " +
        "Changing one byte of civ2.exe (file offset 0x17193B, 0A to 0C) fixes it. The trainer's documentation has " +
        "the details.";
}
