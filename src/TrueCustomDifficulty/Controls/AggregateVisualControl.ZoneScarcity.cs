using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Controls;

/// <summary>
/// ZONE SCARCITY CURVE board (four level chips and a per-rank table) and the
/// grey cover drawn over every board or card the curve replaces.
/// </summary>
public sealed partial class AggregateVisualControl
{
    private const double ZoneScarcityBoardHeight = 268.0;
    private const double ZoneScarcityChipTop = 46.0;
    private const double ZoneScarcityTableTop = 94.0;
    private const double ZoneScarcityRowHeight = 28.0;

    private readonly List<(Rect Rect, int Level)> _scarcityChips = new();
    private readonly List<Rect> _scarcityLocks = new();

    private static readonly string[] ZoneScarcityRowLabels =
        { "MEDS ON BODIES", "OTHER SUPPLIES ON BODIES", "STASH SUPPLIES", "QUEST COUPONS" };
    private static readonly (string Rank, string When)[] ZoneScarcityColumns =
    {
        ("NEWBIE", "START"), ("EXPERIENCED", "AFTER THE LESSER ZONE"),
        ("VETERAN", "AFTER SIRCAA"), ("MASTER", "LATE STORY")
    };

    // DrawText / DrawCenteredText take the TOP of the line. These two take its
    // vertical middle, so captions line up with chips and bars at any font size.
    private void DrawScarcityCentered(DrawingContext dc, string value, double x, double middle,
        double size, Brush brush, FontWeight weight)
        => DrawCenteredText(dc, value,
            new Point(x, middle - CreateText(value, size, brush, weight).Height / 2.0), size, brush, weight);

    private void DrawScarcityLeft(DrawingContext dc, string value, double x, double middle,
        double size, Brush brush, FontWeight weight)
        => DrawText(dc, value,
            new Point(x, middle - CreateText(value, size, brush, weight).Height / 2.0), size, brush, weight);

    private double ZoneScarcityCell(string id) => P(id)?.CurrentNumber ?? 1.0;

    private void DrawZoneScarcityBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        _scarcityChips.Clear();
        DrawCenteredText(dc, "ZONE SCARCITY CURVE", new Point(ActualWidth / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        if (P(ZoneScarcityPolicy.ParameterId) is not { } parameter)
            return;

        var level = ZoneScarcityPolicy.LevelIndex(parameter.CurrentNumber);
        var custom = level == ZoneScarcityPolicy.CustomLevel;
        const double chipWidth = 108.0;
        const double chipGap = 8.0;
        var count = ZoneScarcityPolicy.Levels.Count;
        var chipLeft = (ActualWidth - count * chipWidth - (count - 1) * chipGap) / 2.0;
        for (var i = 0; i < count; i++)
        {
            var chip = new Rect(chipLeft + i * (chipWidth + chipGap), ZoneScarcityChipTop, chipWidth, 30.0);
            var selected = i == level;
            dc.DrawTrackedRoundedRectangle(selected ? CloneWithOpacity(accent, 0.14) : panel,
                new Pen(selected ? accent : border, selected ? 1.6 : 0.9), chip, 4.0, 4.0);
            DrawScarcityCentered(dc, ZoneScarcityPolicy.Levels[i].ToUpperInvariant(),
                chip.Left + chip.Width / 2.0, chip.Top + chip.Height / 2.0,
                10.5, selected ? accent : text, FontWeights.Bold);
            _scarcityChips.Add((chip, i));
        }

        var curve = ZoneScarcityPolicy.ForLevel(level, ZoneScarcityCell);
        var width = Math.Min(680.0, ActualWidth - 32.0);
        var left = (ActualWidth - width) / 2.0;
        var labelWidth = Math.Min(170.0, width * 0.30);
        var cellWidth = (width - labelWidth) / ZoneScarcityColumns.Length;
        for (var c = 0; c < ZoneScarcityColumns.Length; c++)
        {
            var center = left + labelWidth + (c + 0.5) * cellWidth;
            DrawScarcityCentered(dc, ZoneScarcityColumns[c].Rank, center, ZoneScarcityTableTop + 6.0,
                9.4, text, FontWeights.Bold);
            DrawScarcityCentered(dc, ZoneScarcityColumns[c].When, center, ZoneScarcityTableTop + 19.0,
                9.0, muted, FontWeights.Normal);
        }
        for (var r = 0; r < ZoneScarcityRowLabels.Length; r++)
        {
            var middle = ZoneScarcityTableTop + 44.0 + r * ZoneScarcityRowHeight;
            DrawScarcityLeft(dc, ZoneScarcityRowLabels[r], left, middle, 9.4, text, FontWeights.SemiBold);
            var values = ZoneScarcityPolicy.Values(curve, r);
            for (var c = 0; c < ZoneScarcityColumns.Length; c++)
            {
                var track = new Rect(left + labelWidth + c * cellWidth + 7.0, middle - 9.0, cellWidth - 14.0, 18.0);
                var fill = track.Width * values[c];
                dc.DrawRoundedRectangle(CloneWithOpacity(border, 0.30), null, track, 3.0, 3.0);
                if (fill >= 1.0)
                    dc.DrawRoundedRectangle(CloneWithOpacity(level == 0 ? muted : accent, 0.42), null,
                        new Rect(track.Left, track.Top, fill, track.Height), 3.0, 3.0);
                if (custom && P(ZoneScarcityPolicy.CellId(r, c)) is { } cell)
                {
                    dc.DrawLine(new Pen(accent, 2.0),
                        new Point(track.Left + fill, track.Top), new Point(track.Left + fill, track.Bottom));
                    if (ReferenceEquals(_selectedParameter, cell))
                        dc.DrawRoundedRectangle(null, new Pen(accent, 1.0), track, 3.0, 3.0);
                    _hitTargets.Add(new HitTarget(cell,
                        new Rect(track.Left - 4.0, track.Top - 4.0, track.Width + 8.0, track.Height + 8.0),
                        track, HitKind.Horizontal, 0.0, 1.0, false));
                }
                DrawScarcityCentered(dc, $"{values[c] * 100.0:0}%",
                    track.Left + track.Width / 2.0, middle, 9.6, text, FontWeights.Bold);
            }
        }
        DrawScarcityCentered(dc, level == 0
                ? "SHARE OF THE VANILLA AMOUNT LEFT AT EACH RANK"
                : custom ? "DRAG A BAR TO SET HOW MUCH IS LEFT · RIGHT-CLICK A BAR FOR 100%"
                : "GREY BOARDS KEEP THEIR SETTINGS AND RETURN ON VANILLA",
            ActualWidth / 2.0, ZoneScarcityBoardHeight - 22.0, 9.0, muted, FontWeights.SemiBold);
    }

    private bool ZoneScarcityMouseDown(Point point)
    {
        if (IsZoneScarcityLockedAt(point))
            return true;
        if (Family != ZoneScarcityPolicy.Family || P(ZoneScarcityPolicy.ParameterId) is not { } parameter)
            return false;
        // CUSTOM bars use the shared slider path (drag, wheel, keys, reset).
        if (_hitTargets.Any(target => target.HitRect.Contains(point)))
            return false;
        Focus();
        foreach (var (rect, level) in _scarcityChips)
            if (rect.Contains(point))
            {
                if (level == ZoneScarcityPolicy.CustomLevel)
                    SeedCustomScarcity(ZoneScarcityPolicy.LevelIndex(parameter.CurrentNumber));
                parameter.CurrentNumber = level;
            }
        _selectedParameter = parameter;
        _selectedHitKind = null;
        RaiseParameterSelected(parameter);
        InvalidateVisual();
        return true;
    }

    // An untouched CUSTOM table starts from HARD or BRUTAL when one of them was
    // on; a table the player already edited is never overwritten.
    private void SeedCustomScarcity(int from)
    {
        if (from is 0 or ZoneScarcityPolicy.CustomLevel
            || ZoneScarcityPolicy.CellIds.Any(id => P(id)?.IsValueModifiedFromReference() == true))
            return;
        var curve = ZoneScarcityPolicy.ForLevel(from, ZoneScarcityCell);
        for (var row = 0; row < ZoneScarcityPolicy.Rows.Count; row++)
            for (var rank = 0; rank < ZoneScarcityPolicy.Ranks.Count; rank++)
                if (P(ZoneScarcityPolicy.CellId(row, rank)) is { } cell)
                    cell.CurrentNumber = ZoneScarcityPolicy.Values(curve, row)[rank];
    }

    private bool ZoneScarcityRightClick(Point point)
    {
        if (Family != ZoneScarcityPolicy.Family
            || _hitTargets.Any(target => target.HitRect.Contains(point)))
            return false;
        P(ZoneScarcityPolicy.ParameterId)?.ResetToReference();
        InvalidateVisual();
        return true;
    }

    // The grey cover. Whole board when every control on it is replaced, only
    // the replaced cards on the mixed COUPONS and NPC LOOT boards.
    private void DrawZoneScarcityLocks(DrawingContext dc, Brush text, Brush panel)
    {
        _scarcityLocks.Clear();
        if (!_parameters.Values.Any(p => p.IsZoneScarcityLocked))
            return;
        if (Family == "CouponFlow")
        {
            // Same geometry as DrawCouponFlow's two reward meters.
            var width = Math.Min(620.0, ActualWidth - 28.0);
            _scarcityLocks.Add(new Rect((ActualWidth - width) / 2.0, 175.0, width,
                ActualWidth >= 390.0 ? 84.0 : 177.0));
        }
        else if (Family == "NpcLootLoadout")
        {
            var layout = CurrentNpcLootLayout(ActualWidth);
            _scarcityLocks.Add(layout.Smart);
            _scarcityLocks.Add(Rect.Union(layout.Supply, layout.Medical));
            _scarcityLocks.Add(new Rect(layout.Smart.Left, layout.ConsumablesTop - 4.0, layout.Smart.Width,
                Math.Max(1.0, layout.Height - layout.ConsumablesTop - 4.0)));
        }
        else
        {
            _scarcityLocks.Add(new Rect(6.0, 36.0, Math.Max(1.0, ActualWidth - 12.0),
                Math.Max(1.0, ActualHeight - 42.0)));
        }
        foreach (var rect in _scarcityLocks)
        {
            dc.DrawRoundedRectangle(CloneWithOpacity(panel, 0.76), null, rect, 4.0, 4.0);
            DrawScarcityCentered(dc, rect.Width >= 260.0 ? "SET BY ZONE SCARCITY CURVE" : "SET BY CURVE",
                rect.Left + rect.Width / 2.0, rect.Top + Math.Min(rect.Height / 2.0, 90.0),
                10.5, text, FontWeights.Bold);
        }
    }

    private bool IsZoneScarcityLockedAt(Point point) => _scarcityLocks.Any(rect => rect.Contains(point));

    private bool IsZoneScarcityKeyLocked()
    {
        if (_scarcityLocks.Count == 0)
            return false;
        return Family switch
        {
            "CouponFlow" => _selectedParameter?.IsZoneScarcityLocked == true,
            "NpcLootLoadout" => !_npcModFocused && _selectedParameter?.Id != "loot.droppedWeaponCondition",
            _ => true
        };
    }
}
