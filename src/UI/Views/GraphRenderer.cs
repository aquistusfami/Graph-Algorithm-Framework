using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.UI;

// Chỉ vẽ: đọc IReadOnlyGraph (và snapshot phiên chạy nếu có) rồi dựng hình lên Canvas, không gọi controller.
public static class GraphRenderer
{
    public const double VertexRadius = 20;
    private const double ArrowLength = 12;
    private const double ArrowHalfWidth = 6;
    private const double ParallelOffset = 6;
    private const double WeightLabelOffset = 12;

    private static readonly IBrush VertexFill = new SolidColorBrush(Color.Parse("#3B5BDB"));
    private static readonly IBrush SelectedStroke = new SolidColorBrush(Color.Parse("#F59F00"));
    private static readonly IBrush EdgeStroke = new SolidColorBrush(Color.Parse("#868E96"));
    private static readonly IBrush HighlightStroke = new SolidColorBrush(Color.Parse("#E03131"));

    // Màu theo VertexStatus, phải khớp với chú thích màu trong MainWindow.axaml.
    private static readonly IBrush QueuedFill = new SolidColorBrush(Color.Parse("#F08C00"));
    private static readonly IBrush VisitingFill = new SolidColorBrush(Color.Parse("#E03131"));
    private static readonly IBrush FinishedFill = new SolidColorBrush(Color.Parse("#2F9E44"));
    private static readonly IBrush OnPathFill = new SolidColorBrush(Color.Parse("#9C36B5"));

    // Mỗi đỉnh vẽ ra có Tag = nhãn đỉnh, để phần xử lý sự kiện biết đã bấm vào đỉnh nào (e.Source).
    // run == null: chế độ soạn. run != null: tô màu đỉnh theo trạng thái, vẽ ghi chú và cạnh nổi bật.
    public static void Render(Canvas canvas, IReadOnlyGraph graph, string? selectedLabel, RunStateSnapshot? run = null)
    {
        canvas.Children.Clear();

        // Kích thước nội dung = đỉnh xa nhất + lề; MinWidth/MinHeight (khung nhìn) lo phần còn lại.
        const double extentPadding = 60;
        canvas.Width = graph.Vertices.Count == 0 ? 0 : graph.Vertices.Max(v => v.X) + VertexRadius + extentPadding;
        canvas.Height = graph.Vertices.Count == 0 ? 0 : graph.Vertices.Max(v => v.Y) + VertexRadius + extentPadding;

        foreach (var edge in graph.Edges)
        {
            var hasReverse = graph.IsDirected
                && graph.Edges.Any(other => other.From == edge.To && other.To == edge.From);
            var note = run?.EdgeNotes.GetValueOrDefault((edge.From.Label, edge.To.Label));
            DrawEdge(canvas, edge, graph.IsDirected, graph.IsWeighted, hasReverse, note,
                IsHighlighted(edge, graph.IsDirected, run?.HighlightedEdge));
        }

        foreach (var vertex in graph.Vertices)
        {
            VertexStatus? status = null;
            string? note = null;
            if (run is not null)
            {
                status = run.VertexStatuses.TryGetValue(vertex.Label, out var s) ? s : VertexStatus.Unvisited;
                note = run.VertexNotes.TryGetValue(vertex.Label, out var n) ? n : null;
            }

            DrawVertex(canvas, vertex, run is null && vertex.Label == selectedLabel, status, note);
        }
    }

    // Đồ thị vô hướng: cạnh nổi bật (u, v) khớp cả cạnh lưu theo chiều (v, u).
    private static bool IsHighlighted(Edge edge, bool isDirected, (string From, string To)? highlighted)
    {
        if (highlighted is not { } h)
        {
            return false;
        }

        return (edge.From.Label == h.From && edge.To.Label == h.To)
            || (!isDirected && edge.From.Label == h.To && edge.To.Label == h.From);
    }

    private static void DrawEdge(Canvas canvas, Edge edge, bool isDirected, bool isWeighted, bool hasReverse, string? note,
        bool isHighlighted)
    {
        var stroke = isHighlighted ? HighlightStroke : EdgeStroke;
        var from = new Point(edge.From.X, edge.From.Y);
        var to = new Point(edge.To.X, edge.To.Y);
        var delta = to - from;
        var length = Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y);
        if (length < 1e-6)
        {
            return;
        }

        var unit = delta / length;
        var normal = new Point(-unit.Y, unit.X);

        // Cặp cạnh ngược chiều A→B, B→A: tách mỗi cạnh lệch sang một bên để không đè nhau.
        if (hasReverse)
        {
            from += normal * ParallelOffset;
            to += normal * ParallelOffset;
        }

        var start = from + unit * VertexRadius;
        var end = to - unit * VertexRadius;

        canvas.Children.Add(new Line
        {
            StartPoint = start,
            EndPoint = isDirected ? end - unit * ArrowLength : end,
            Stroke = stroke,
            StrokeThickness = isHighlighted ? 4 : 2,
            IsHitTestVisible = false
        });

        if (isDirected)
        {
            var arrowBase = end - unit * ArrowLength;
            canvas.Children.Add(new Polygon
            {
                Points =
                {
                    end,
                    arrowBase + normal * ArrowHalfWidth,
                    arrowBase - normal * ArrowHalfWidth
                },
                Fill = stroke,
                IsHitTestVisible = false
            });
        }

        if (note is not null || isWeighted)
        {
            var label = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(4, 0),
                IsHitTestVisible = false,
                Child = new TextBlock
                {
                    Text = note ?? edge.Weight.ToString("0.##", CultureInfo.CurrentCulture),
                    Foreground = Brushes.Black,
                    FontSize = 12
                }
            };
            label.Measure(Size.Infinity);
            // Chừa đủ chỗ theo pháp tuyến cho hai nhãn của cặp cung ngược chiều.
            var offset = WeightLabelOffset;
            if (hasReverse)
            {
                var size = label.DesiredSize;
                var halfExtent = (Math.Abs(normal.X) * size.Width + Math.Abs(normal.Y) * size.Height) / 2;
                offset = Math.Max(offset, halfExtent + 3);
            }
            var middle = (start + end) / 2 + normal * offset;
            Canvas.SetLeft(label, middle.X - label.DesiredSize.Width / 2);
            Canvas.SetTop(label, middle.Y - label.DesiredSize.Height / 2);
            canvas.Children.Add(label);
        }
    }

    private static void DrawVertex(Canvas canvas, Vertex vertex, bool isSelected, VertexStatus? status, string? note)
    {
        var marker = new Border
        {
            Tag = vertex.Label,
            Width = VertexRadius * 2,
            Height = VertexRadius * 2,
            CornerRadius = new CornerRadius(VertexRadius),
            Background = FillFor(status),
            BorderBrush = isSelected ? SelectedStroke : Brushes.White,
            BorderThickness = new Thickness(isSelected ? 3 : 1.5),
            Child = new TextBlock
            {
                Text = vertex.Label,
                Foreground = Brushes.White,
                FontWeight = FontWeight.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                IsHitTestVisible = false
            }
        };

        Canvas.SetLeft(marker, vertex.X - VertexRadius);
        Canvas.SetTop(marker, vertex.Y - VertexRadius);
        canvas.Children.Add(marker);

        if (!string.IsNullOrEmpty(note))
        {
            // Ghi chú (#k, d = ...) đặt ngay dưới đỉnh, không bắt chuột để không chặn kéo/chọn.
            var noteLabel = new Border
            {
                Background = Brushes.White,
                BorderBrush = EdgeStroke,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(4, 0),
                IsHitTestVisible = false,
                Child = new TextBlock
                {
                    Text = note,
                    Foreground = Brushes.Black,
                    FontSize = 11
                }
            };
            noteLabel.Measure(Size.Infinity);
            Canvas.SetLeft(noteLabel, vertex.X - noteLabel.DesiredSize.Width / 2);
            Canvas.SetTop(noteLabel, vertex.Y + VertexRadius + 4);
            canvas.Children.Add(noteLabel);
        }
    }

    private static IBrush FillFor(VertexStatus? status) => status switch
    {
        VertexStatus.Queued => QueuedFill,
        VertexStatus.Visiting => VisitingFill,
        VertexStatus.Finished => FinishedFill,
        VertexStatus.OnPath => OnPathFill,
        _ => VertexFill
    };
}
