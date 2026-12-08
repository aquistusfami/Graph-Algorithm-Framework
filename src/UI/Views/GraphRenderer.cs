using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using GraphAlgorithmFramework.Core.Graphs;

namespace GraphAlgorithmFramework.UI;

// Chỉ vẽ: đọc IReadOnlyGraph và dựng hình lên Canvas, không sửa đồ thị, không gọi controller.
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

    // Mỗi đỉnh vẽ ra có Tag = nhãn đỉnh, để phần xử lý sự kiện biết đã bấm vào đỉnh nào (e.Source).
    public static void Render(Canvas canvas, IReadOnlyGraph graph, string? selectedLabel)
    {
        canvas.Children.Clear();

        foreach (var edge in graph.Edges)
        {
            var hasReverse = graph.IsDirected
                && graph.Edges.Any(other => other.From == edge.To && other.To == edge.From);
            DrawEdge(canvas, edge, graph.IsDirected, graph.IsWeighted, hasReverse);
        }

        foreach (var vertex in graph.Vertices)
        {
            DrawVertex(canvas, vertex, vertex.Label == selectedLabel);
        }
    }

    private static void DrawEdge(Canvas canvas, Edge edge, bool isDirected, bool isWeighted, bool hasReverse)
    {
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
            Stroke = EdgeStroke,
            StrokeThickness = 2,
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
                Fill = EdgeStroke,
                IsHitTestVisible = false
            });
        }

        if (isWeighted)
        {
            var middle = (start + end) / 2 + normal * WeightLabelOffset;
            var label = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(4, 0),
                IsHitTestVisible = false,
                Child = new TextBlock
                {
                    Text = edge.Weight.ToString("0.##", CultureInfo.CurrentCulture),
                    Foreground = Brushes.Black,
                    FontSize = 12
                }
            };
            label.Measure(Size.Infinity);
            Canvas.SetLeft(label, middle.X - label.DesiredSize.Width / 2);
            Canvas.SetTop(label, middle.Y - label.DesiredSize.Height / 2);
            canvas.Children.Add(label);
        }
    }

    private static void DrawVertex(Canvas canvas, Vertex vertex, bool isSelected)
    {
        var marker = new Border
        {
            Tag = vertex.Label,
            Width = VertexRadius * 2,
            Height = VertexRadius * 2,
            CornerRadius = new CornerRadius(VertexRadius),
            Background = VertexFill,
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
    }
}
