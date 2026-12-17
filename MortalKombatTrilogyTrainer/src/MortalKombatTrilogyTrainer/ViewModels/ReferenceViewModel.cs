using MortalKombatTrilogyTrainer.Game;

namespace MortalKombatTrilogyTrainer.ViewModels;

/// <summary>
/// View-model for the Reference tabs: searchable 37-fighter move &amp; finisher catalogue,
/// 30 Kombat Zones with Stage Fatalities, 12 Shao Kahn's Lost Treasures, and 37 Versus Kombat Kodes.
/// </summary>
public sealed class ReferenceViewModel : ObservableObject
{
    private string _characterFilter = string.Empty;
    private string _stageFilter = string.Empty;
    private string _kodeFilter = string.Empty;

    /// <summary>Search filter applied to the 37-character move &amp; finisher table.</summary>
    public string CharacterFilter
    {
        get => _characterFilter;
        set
        {
            if (!SetField(ref _characterFilter, value)) return;
            OnPropertyChanged(nameof(Characters));
        }
    }

    /// <summary>Search filter applied to the 30 Kombat Zones table.</summary>
    public string StageFilter
    {
        get => _stageFilter;
        set
        {
            if (!SetField(ref _stageFilter, value)) return;
            OnPropertyChanged(nameof(Stages));
        }
    }

    /// <summary>Search filter applied to Versus Kombat Kodes.</summary>
    public string KodeFilter
    {
        get => _kodeFilter;
        set
        {
            if (!SetField(ref _kodeFilter, value)) return;
            OnPropertyChanged(nameof(KombatKodes));
        }
    }

    /// <summary>Filtered characters from <see cref="CharacterBook.All"/>.</summary>
    public IReadOnlyList<CharacterInfo> Characters
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_characterFilter))
                return CharacterBook.All;

            string q = _characterFilter.Trim();
            return CharacterBook.All
                .Where(c => c.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || c.InternalName.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || c.OriginGame.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || c.Category.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || c.SpecialMovesSummary.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || c.FinishersSummary.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    /// <summary>Filtered Kombat Zones from <see cref="StageBook.All"/>.</summary>
    public IReadOnlyList<StageInfo> Stages
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_stageFilter))
                return StageBook.All;

            string q = _stageFilter.Trim();
            return StageBook.All
                .Where(s => s.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || s.InternalName.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || s.OriginGame.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || s.Notes.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    /// <summary>All 12 Shao Kahn's Lost Treasures rewards.</summary>
    public IReadOnlyList<TreasureInfo> Treasures => TreasureBook.Treasures;

    /// <summary>Filtered Versus Kombat Kodes from <see cref="TreasureBook.KombatKodes"/>.</summary>
    public IReadOnlyList<KombatKodeInfo> KombatKodes
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_kodeFilter))
                return TreasureBook.KombatKodes;

            string q = _kodeFilter.Trim();
            return TreasureBook.KombatKodes
                .Where(k => k.Code.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || k.Effect.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || k.Category.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
