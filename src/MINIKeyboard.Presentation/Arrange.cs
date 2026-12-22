using MINIKeyboard.Domain;
using MINIKeyboard.Domain.UseCases;

namespace MINIKeyboard.Presentation;

/// <summary>A point in a layout's drawing space.</summary>
public readonly record struct LayoutPoint(double X, double Y);

/// <summary>What is being dragged over the keyboard.</summary>
internal abstract record CanvasDrag
{
    private CanvasDrag() { }

    /// <summary>A rectangle that chooses the controls it touches, from <paramref name="Start"/> to the pointer.</summary>
    public sealed record Marquee(LayoutPoint Start, LayoutPoint Current) : CanvasDrag;

    /// <summary>
    /// Controls moved by dragging <paramref name="Anchor"/> from <paramref name="Start"/>; <paramref name="Moves"/> is
    /// what dropping them now would do — each control to the control it takes its action from — or null when they
    /// can't land there.
    /// </summary>
    public sealed record Moving(
        IReadOnlySet<ControlId> Controls,
        ControlId Anchor,
        LayoutPoint Start,
        LayoutPoint Current,
        IReadOnlyDictionary<ControlId, ControlId>? Moves) : CanvasDrag;
}

// Dragging over the keyboard: a rectangle from an empty place chooses the controls it touches; a control dragged onto
// another trades actions with it, and controls chosen together move together, those they cover filling the places they
// left. Points are in the drawing's space (KeyboardDrawing), as the keyboard is drawn — turned.
public sealed partial class EditorModel
{
    /// <summary>How many controls are chosen together — nought or one when there is no group.</summary>
    public int GroupCount => state.Group.Count;

    public void DragBegan(LayoutPoint point) => Update(state =>
    {
        if (!state.IsReady || DrawnGeometry(state) is not { } geometry)
            return;
        if (ControlAt(point, geometry, state.ResolvedLayout?.Layout) is { } control)
        {
            IReadOnlySet<ControlId> controls = state.Group.Contains(control) && state.Group.Count > 1
                ? state.Group.ToHashSet()
                : new HashSet<ControlId> { control };
            if (controls.Count == 1)
            {
                state.Selection = control;
                state.Group = [];
            }
            state.Drag = new CanvasDrag.Moving(controls, control, point, point, null);
        }
        else
        {
            state.Group = [];
            state.Drag = new CanvasDrag.Marquee(point, point);
        }
    });

    public void DragMoved(LayoutPoint point) => Update(state => MoveDrag(state, point));

    public void DragEnded(LayoutPoint point) => Update(state =>
    {
        MoveDrag(state, point);
        var drag = state.Drag;
        state.Drag = null;
        switch (drag)
        {
            case CanvasDrag.Marquee:
                // One control chosen is the selection; several are a group, and none is selected.
                if (state.Group.Count == 1)
                {
                    state.Selection = state.Group.First();
                    state.Group = [];
                }
                else if (state.Group.Count > 1)
                {
                    state.Selection = null;
                }
                break;
            case CanvasDrag.Moving { Controls: var controls, Anchor: var anchor, Moves: var moves }:
                if (DrawnGeometry(state) is not { } geometry || state.ResolvedLayout?.Layout is not { } layout
                    || ControlAt(point, geometry, layout) is not { } target || target == anchor)
                {
                    return;
                }
                if (moves is null || !state.IsReady || state.Capabilities is not { } capabilities)
                {
                    state.Show(new Notice.CannotMoveThere());
                    return;
                }
                var outcome = RearrangeRule.Execute(moves, state.Configuration, state.Layer, capabilities);
                state.Report(outcome);
                if (outcome != EditOutcome.Applied)
                    return;
                // The selection follows what was moved.
                var landed = moves.Where(move => controls.Contains(move.Value)).Select(move => move.Key).ToHashSet();
                if (controls.Count == 1)
                    state.Selection = landed.Count > 0 ? landed.First() : null;
                else
                    state.Group = landed;
                break;
        }
    });

    public void DragCancelled() => Update(state =>
    {
        if (state.Drag is CanvasDrag.Marquee)
            state.Group = [];
        state.Drag = null;
    });

    /// <summary>Chooses no controls together.</summary>
    public void ClearGroup() => Update(state => state.Group = []);

    private static void MoveDrag(EditorState state, LayoutPoint point)
    {
        if (DrawnGeometry(state) is not { } geometry || state.ResolvedLayout?.Layout is not { } layout)
            return;
        switch (state.Drag)
        {
            case CanvasDrag.Marquee { Start: var start }:
                state.Drag = new CanvasDrag.Marquee(start, point);
                var area = Rect(start, point);
                state.Group =
                [
                    .. layout.Controls.Where(control =>
                        geometry.Rects.TryGetValue(control, out var rect) && Intersects(rect, area)),
                ];
                break;
            case CanvasDrag.Moving moving:
                var moves = ControlAt(point, geometry, layout) is { } target && target != moving.Anchor
                    ? Moves(moving.Controls, moving.Anchor, target, geometry, layout)
                    : null;
                state.Drag = moving with { Current = point, Moves = moves };
                break;
        }
    }

    /// <summary>Where each control is drawn, turned the way the keyboard sits.</summary>
    private static LayoutGeometry? DrawnGeometry(EditorState state) =>
        state.ResolvedLayout is { } resolved && LayoutGeometry.Of(resolved.Layout) is { } upright
            ? upright.Rotated(resolved.Rotation)
            : null;

    private static LayoutRect Rect(LayoutPoint a, LayoutPoint b) =>
        new(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    // Where controls land

    /// <summary>The control drawn at <paramref name="point"/>, a little beyond its edge included.</summary>
    internal static ControlId? ControlAt(LayoutPoint point, LayoutGeometry geometry, KeyboardLayout? layout)
    {
        var controls = layout?.Controls.AsEnumerable() ?? geometry.Rects.Keys;
        ControlId? nearest = null;
        var distance = double.MaxValue;
        foreach (var control in controls)
        {
            if (!geometry.Rects.TryGetValue(control, out var rect))
                continue;
            var slack = Math.Min(rect.Width, rect.Height) * 0.1;
            if (point.X < rect.X - slack || point.X > rect.MaxX + slack || point.Y < rect.Y - slack
                || point.Y > rect.MaxY + slack)
            {
                continue;
            }
            var away = Math.Sqrt(Math.Pow(point.X - rect.MidX, 2) + Math.Pow(point.Y - rect.MidY, 2));
            if (away < distance)
            {
                nearest = control;
                distance = away;
            }
        }
        return nearest;
    }

    /// <summary>
    /// What dropping <paramref name="controls"/>, dragged by <paramref name="anchor"/>, onto <paramref name="target"/>
    /// does: each control moves by the distance from the anchor to the target, onto the control drawn there; the
    /// controls they cover take the places they left, in the order the keyboard reads. Null when one of them lands on
    /// nothing, or two on the same control.
    /// </summary>
    internal static IReadOnlyDictionary<ControlId, ControlId>? Moves(
        IReadOnlySet<ControlId> controls, ControlId anchor, ControlId target, LayoutGeometry geometry,
        KeyboardLayout layout)
    {
        if (!geometry.Rects.TryGetValue(anchor, out var from) || !geometry.Rects.TryGetValue(target, out var to))
            return null;
        var (dx, dy) = (to.MidX - from.MidX, to.MidY - from.MidY);
        var landing = new Dictionary<ControlId, ControlId>();
        foreach (var control in controls)
        {
            if (!geometry.Rects.TryGetValue(control, out var rect)
                || ControlAt(new LayoutPoint(rect.MidX + dx, rect.MidY + dy), geometry, layout) is not { } spot)
            {
                return null;
            }
            landing[control] = spot;
        }
        var landed = landing.Values.ToHashSet();
        if (landed.Count != controls.Count)
            return null;
        (double, double) Order(ControlId control) => geometry.Rects.TryGetValue(control, out var rect)
            ? (Math.Round(rect.MidY, MidpointRounding.AwayFromZero), Math.Round(rect.MidX, MidpointRounding.AwayFromZero))
            : (0, 0);
        var left = controls.Where(control => !landed.Contains(control)).OrderBy(Order).ToList();
        var covered = landed.Where(control => !controls.Contains(control)).OrderBy(Order).ToList();
        var moves = new Dictionary<ControlId, ControlId>();
        foreach (var (control, spot) in landing)
            moves[spot] = control;
        foreach (var (place, control) in left.Zip(covered))
            moves[place] = control;
        return moves;
    }

    private static bool Intersects(LayoutRect a, LayoutRect b) =>
        a.X <= b.MaxX && b.X <= a.MaxX && a.Y <= b.MaxY && b.Y <= a.MaxY;
}
