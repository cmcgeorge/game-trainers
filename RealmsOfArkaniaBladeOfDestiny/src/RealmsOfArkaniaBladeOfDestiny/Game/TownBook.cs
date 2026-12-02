namespace RealmsOfArkaniaBladeOfDestiny.Game;

public sealed record TownInfo(byte Id, string Name);

/// <summary>
/// All 52 towns/locations (IDs 1..52) plus ID 0 (Wilderness / Dungeon) extracted from TEXT.LTX (indices 236..287) in BLADE.DAT.
/// </summary>
public static class TownBook
{
    public static readonly IReadOnlyList<TownInfo> All =
    [
        new(0,  "Wilderness / Dungeon"),
        new(1,  "THORWAL"),
        new(2,  "SERSKE"),
        new(3,  "BREIDA"),
        new(4,  "PEILINEN"),
        new(5,  "ROVAMUND"),
        new(6,  "NORDVEST"),
        new(7,  "KRAVIK"),
        new(8,  "SKELELLEN"),
        new(9,  "MERSKE"),
        new(10, "EFFERDUN"),
        new(11, "TJOILA"),
        new(12, "RUKIAN"),
        new(13, "ANGBODIRTAL"),
        new(14, "AUPLOG"),
        new(15, "VILNHOME"),
        new(16, "BODON"),
        new(17, "UPPER ORCAM"),
        new(18, "PHEXCAER"),
        new(19, "GROENVELDEN"),
        new(20, "FELSTEYN"),
        new(21, "HERMIT'S LAKE"),
        new(22, "ORKANGER"),
        new(23, "CLANEGH"),
        new(24, "LISKOR"),
        new(25, "THOSS"),
        new(26, "TJANSET"),
        new(27, "ALA"),
        new(28, "ORVIL"),
        new(29, "OVERTHORN"),
        new(30, "ROVIK"),
        new(31, "HJALSINGOR"),
        new(32, "GUDDASUNDEN"),
        new(33, "KORD"),
        new(34, "TREBAN"),
        new(35, "ARYN"),
        new(36, "RUNINSHAVEN"),
        new(37, "OTTARJE"),
        new(38, "SKJAL"),
        new(39, "PREM"),
        new(40, "DASPOTA"),
        new(41, "RYBON"),
        new(42, "LJASDAHL"),
        new(43, "VARNHOME"),
        new(44, "VAERMHAG"),
        new(45, "TYLDON"),
        new(46, "VIDSAND"),
        new(47, "BRENDHIL"),
        new(48, "MANRIN"),
        new(49, "TJOILA FERRY STATION"),
        new(50, "ANGBODIRTAL FERRY STATION"),
        new(51, "HJALLAND FARM"),
        new(52, "RUNIN LIGHTHOUSE")
    ];

    public static readonly IReadOnlyList<string> Weekdays =
    [
        "Rohalday",
        "Fireday",
        "Waterday",
        "Windsday",
        "Earthday",
        "Marketday",
        "Praiosday"
    ];

    public static readonly IReadOnlyList<string> Months =
    [
        "Praios",
        "Rondra",
        "Efferd",
        "Travia",
        "Boron",
        "Hesinde",
        "Firun",
        "Tsa",
        "Phex",
        "Peraine",
        "Ingerimm",
        "Rahja",
        "Nameless Days"
    ];

    public static string GetName(byte townId) =>
        townId < All.Count ? All[townId].Name : $"Town #{townId}";

    public static string GetTownName(byte townId) => GetName(townId);

    public static string GetWeekdayName(int dayOfWeek) =>
        dayOfWeek >= 0 && dayOfWeek < Weekdays.Count ? Weekdays[dayOfWeek] : $"Day {dayOfWeek}";

    public static string GetMonthName(int month) =>
        month >= 1 && month <= Months.Count ? Months[month - 1] : $"Month {month}";
}
