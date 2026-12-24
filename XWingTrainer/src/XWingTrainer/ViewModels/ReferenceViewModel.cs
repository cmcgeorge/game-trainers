using System.Collections.ObjectModel;
using GameTrainers.Common.Mvvm;
using XWingTrainer.Game;

namespace XWingTrainer.ViewModels;

/// <summary>
/// Searchable reference view-model for Star Wars: X-Wing CD (1994) flyable starfighters,
/// target categories, ranks, Kalidor Crescent tiers, Tours of Duty, and Historical Combat missions.
/// </summary>
public sealed class ReferenceViewModel : ObservableObject
{
    private string _searchFilter = string.Empty;

    public ReferenceViewModel()
    {
        ApplyFilter();
    }

    public string SearchFilter
    {
        get => _searchFilter;
        set
        {
            if (SetField(ref _searchFilter, value))
                ApplyFilter();
        }
    }

    public ObservableCollection<FlyableCraftInfo> FilteredCrafts { get; } = new();
    public ObservableCollection<TargetTypeInfo> FilteredTargetTypes { get; } = new();
    public ObservableCollection<RankInfo> FilteredRanks { get; } = new();
    public ObservableCollection<KalidorTierInfo> FilteredKalidorTiers { get; } = new();
    public ObservableCollection<TourCampaignInfo> FilteredTours { get; } = new();
    public ObservableCollection<HistoricalMissionInfo> FilteredHistoricalMissions { get; } = new();

    private void ApplyFilter()
    {
        string q = (_searchFilter ?? string.Empty).Trim();

        Refill(FilteredCrafts, CraftBook.FlyableCrafts, c =>
            Matches(q, c.Name, c.Designation, c.Role, c.Lasers, c.Warheads));

        Refill(FilteredTargetTypes, CraftBook.TargetTypes, t =>
            Matches(q, t.Name, t.Allegiances, t.Category));

        Refill(FilteredRanks, RankMedalBook.Ranks, r =>
            Matches(q, r.Name, r.Description));

        Refill(FilteredKalidorTiers, RankMedalBook.KalidorTiers, k =>
            Matches(q, k.Name, k.Description));

        Refill(FilteredTours, MissionBook.Tours, t =>
            Matches(q, t.Title, t.KeyBattles, t.AwardMedal));

        Refill(FilteredHistoricalMissions, MissionBook.HistoricalMissions, m =>
            Matches(q, m.CraftName, m.Title, m.Summary));
    }

    private static bool Matches(string query, params string[] fields)
    {
        if (string.IsNullOrEmpty(query)) return true;
        foreach (string f in fields)
        {
            if (f.Contains(query, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private static void Refill<T>(ObservableCollection<T> target, IEnumerable<T> source, Func<T, bool> predicate)
    {
        target.Clear();
        foreach (T item in source)
        {
            if (predicate(item))
                target.Add(item);
        }
    }
}
