using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using TrueCustomDifficulty.Services;
using TrueCustomDifficulty.ViewModels;

namespace TrueCustomDifficulty.Controls;

/// <summary>
/// ZONE SCARCITY CURVE board (three level chips and a per-rank table) and the
/// grey cover drawn over every board or card the curve replaces.
/// </summary>
public sealed partial class AggregateVisualControl
{
    private const double ZoneScarcityBoardHeight = 262.0;
    private const double ZoneScarcityChipTop = 42.0;
    private const double ZoneScarcityTableTop = 92.0;
    private const double ZoneScarcityRowHeight = 28.0;

    private readonly List<(Rect Rect, int Level)> _scarcityChips = new();
    private readonly List<Rect> _scarcityLocks = new();

    private void DrawZoneScarcityBoard(
        DrawingContext dc, Brush text, Brush muted, Brush border, Brush accent, Brush panel)
    {
        _scarcityChips.Clear();
        DrawCenteredText(dc, "ZONE SCARCITY CURVE", new Point(ActualWidth / 2.0, 21.0),
            VisualControlTypography.BoardTitle, accent, FontWeights.Bold);
        if (P(ZoneScarcityPolicy.ParameterId) is not { } parameter)
            return;

        var level = ZoneScarcityPolicy.LevelIndex(parameter.CurrentNumber);
        const double chipWidth = 110.0;
        const double chipGap = 8.0;
        var count = ZoneScarcityPolicy.Levels.Count;
        var chipLeft = (ActualWidth - count * chipWidth - (count - 1) * chipGap) / 2.0;
        for (var i = 0; i < count; i++)
        {
            var chip = new Rect(chipLeft + i * (chipWidth + chipGap), ZoneScarcityChipTop, chipWidth, 32.0);
            var selected = i == level;
            dc.DrawTrackedRoundedRectangle(selected ? CloneWithOpacity(accent, 0.14) : panel,
                new Pen(selected ? accent : border, selected ? 1.6 : 0.9), chip, 4.0, 4.0);
            DrawCenteredText(dc, ZoneScarcityPolicy.Levels[i].ToUpperInvariant(),
                new Point(chip.Left + chip.Width / 2.0, chip.Top + chip.Height / 2.0),
                10.5, selected ? accent : text, FontWeights.Bold);
            _scarcityChips.Add((chip, i));
        }

        var curve = ZoneScarcityPolicy.ForLevel(level);
        var rows = new (string Label, double[] Values)[]
        {
            ("MEDS ON BODIES", curve.BodyMeds),
            ("OTHER SUPPLIES ON BODIES", curve.BodySupplies),
            ("STASH SUPPLIES", curve.Stashes),
            ("QUEST COUPONS", curve.Coupons)
        };
        var columns = new (string Rank, string When)[]
        {
            ("NEWBIE", "START"), ("EXPERIENCED", "AFTER THE LESSER ZONE"),
            ("VETERAN", "AFTER SIRCAA"), ("MASTER", "LATE STORY")
        };
        var width = Math.Min(660.0, ActualWidth - 28.0);
        var left = (ActualWidth - width) / 2.0;
        var labelWidth = width * 0.29;
        var cellWidth = (width - labelWidth) / columns.Length;
        for (var c = 0; c < columns.Length; c++)
        {
            var middle = left + labelWidth + (c + 0.5) * cellWidth;
            DrawCenteredText(dc, columns[c].Rank, new Point(middle, ZoneScarcityTableTop),
                9.4, text, FontWeights.Bold);
            DrawCenteredText(dc, columns[c].When, new Point(middle, ZoneScarcityTableTop + 13.0),
                7.6, muted, FontWeights.SemiBold);
        }
        for (var r = 0; r < rows.Length; r++)
        {
            var middle = ZoneScarcityTableTop + 38.0 + r * ZoneScarcityRowHeight;
            DrawText(dc, rows[r].Label, new Point(left, middle - 7.0), 9.4, text, FontWeights.SemiBold);
            for (var c = 0; c < columns.Length; c++)
            {
                var value = rows[r].Values[c];
                var track = new Rect(left + labelWidth + c * cellWidth + 8.0, middle - 8.0, cellWidth - 16.0, 16.0);
                dc.DrawRoundedRectangle(CloneWithOpacity(border, 0.30), null, track, 3.0, 3.0);
                dc.DrawRoundedRectangle(CloneWithOpacity(level == 0 ? muted : accent, 0.42), null,
                    new Rect(track.Left, track.Top, track.Width * value, track.Height), 3.0, 3.0);
                DrawCenteredText(dc, $"{value * 100.0:0}%",
                    new Point(track.Left + track.Width / 2.0, middle), 9.6, text, FontWeights.Bold);
            }
        }
        DrawCenteredText(dc, level == 0
                ? "SHARE OF THE VANILLA AMOUNT LEFT AT EACH RANK"
                : "GREY BOARDS KEEP THEIR SETTINGS AND RETURN ON VANILLA",
            new Point(ActualWidth / 2.0, ZoneScarcityBoardHeight - 18.0), 8.6, muted, FontWeights.SemiBold);
    }

    private bool ZoneScarcityMouseDown(Point point)
    {
        if (IsZoneScarcityLockedAt(point))
            return true;
        if (Family != ZoneScarcityPolicy.Family || P(ZoneScarcityPolicy.ParameterId) is not { } parameter)
            return false;
        Focus();
        _selectedParameter = parameter;
        _selectedHitKind = null;
        RaiseParameterSelected(parameter);
        foreach (var (rect, level) in _scarcityChips)
            if (rect.Contains(point))
                parameter.CurrentNumber = level;
        InvalidateVisual();
        return true;
    }

    private bool ZoneScarcityRightClick()
    {
        if (Family != ZoneScarcityPolicy.Family)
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
            DrawCenteredText(dc, rect.Width >= 260.0 ? "SET BY ZONE SCARCITY CURVE" : "SET BY CURVE",
                new Point(rect.Left + rect.Width / 2.0, rect.Top + Math.Min(rect.Height / 2.0, 90.0)),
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
