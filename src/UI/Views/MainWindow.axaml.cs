using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.UI;

public partial class MainWindow : Window
{
    private readonly GraphEditorController editor;
    private readonly SaveGraphController saveController;
    private readonly OpenGraphController openController;

    // trạng thái tạm riêng của giao diện
    private string? selectedVertexLabel;
    private string? draggingVertexLabel;

    public MainWindow(
        GraphEditorController editor,
        SaveGraphController saveController,
        OpenGraphController openController,
        string dataDirectory,
        IReadOnlyList<string> configWarnings
    )
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(saveController);
        ArgumentNullException.ThrowIfNull(openController);

        this.editor = editor;
        this.saveController = saveController;
        this.openController = openController;

        InitializeComponent();

        NewGraphButton.Click += OnNewGraphClick;
        RemoveVertexButton.Click += OnRemoveVertexClick;
        AddEdgeButton.Click += OnAddEdgeClick;
        RemoveEdgeButton.Click += OnRemoveEdgeClick;
        SetEdgeWeightButton.Click += OnSetEdgeWeightClick;
        FromVertexComboBox.SelectionChanged += (_, _) => UpdateEdgeButtons();
        ToVertexComboBox.SelectionChanged += (_, _) => UpdateEdgeButtons();

        SaveGraphButton.Click += OnSaveGraphClick;
        RefreshFilesButton.Click += OnRefreshFilesClick;
        OpenGraphButton.Click += OnOpenGraphClick;
        GraphFilesListBox.SelectionChanged += (_, _) =>
            OpenGraphButton.IsEnabled = GraphFilesListBox.SelectedItem is string;

        GraphCanvas.PointerPressed += OnCanvasPointerPressed;
        GraphCanvas.PointerMoved += OnCanvasPointerMoved;
        GraphCanvas.PointerReleased += OnCanvasPointerReleased;

        DataDirectoryText.Text = $"Thư mục dữ liệu: {dataDirectory}";
        if (configWarnings.Count > 0)
        {
            StatusText.Text = string.Join(" ", configWarnings);
        }

        Refresh();
        RefreshFileList(showErrorInStatus: configWarnings.Count == 0);
    }
    private async void OnNewGraphClick(object? sender, RoutedEventArgs e)
    {
        if (editor.HasUnsavedChanges)
        {
            var ok = await new ConfirmDialog(
                "Đồ thị hiện tại có thay đổi chưa lưu. Tạo đồ thị mới sẽ bỏ các thay đổi này. Tiếp tục?"
            ).ShowDialog<bool>(this);
            if (!ok) return;
        }

        try
        {
            editor.NewGraph(
                GraphNameTextBox.Text ?? string.Empty,
                IsDirectedCheckBox.IsChecked == true,
                IsWeightedCheckBox.IsChecked == true
            );
            selectedVertexLabel = null;
            draggingVertexLabel = null;
            StatusText.Text = $"Đã tạo đồ thị '{editor.CurrentGraph.Name}'.";
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }

    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(GraphCanvas).Properties.IsLeftButtonPressed)
        {
            return;
        }

        var pos = e.GetPosition(GraphCanvas);

        try
        {
            if (AddVertexToolRadioButton.IsChecked == true)
            {
                editor.AddVertex(pos.X, pos.Y);
                StatusText.Text = "Đã thêm đỉnh mới.";
            }
            else if (e.Source is Border { Tag: string label })
            {
                // graphrenderer gán Tag = nhãn đỉnh lên Border, chữ bên trong tắt hit-test
                selectedVertexLabel = label;
                draggingVertexLabel = label;
                e.Pointer.Capture(GraphCanvas);
                StatusText.Text = $"Đang chọn đỉnh {label}.";
            }
            else
            {
                selectedVertexLabel = null;
            }
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }
        Refresh();
    }
    private void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {
        if (draggingVertexLabel is null) return;

        var pos = e.GetPosition(GraphCanvas);
        try
        {
            editor.MoveVertex(draggingVertexLabel, pos.X, pos.Y);
            Refresh();
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            draggingVertexLabel = null;
            e.Pointer.Capture(null);
            StatusText.Text = ex.Message;
        }
    }

    private void OnCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (draggingVertexLabel is null) return;

        draggingVertexLabel = null;
        e.Pointer.Capture(null);
    }

    private void OnRemoveVertexClick(object? sender, RoutedEventArgs e)
    {
        if (selectedVertexLabel is null) return;

        var label = selectedVertexLabel;
        try
        {
            editor.RemoveVertex(label);
            selectedVertexLabel = null;
            StatusText.Text = $"Đã xóa đỉnh {label}.";
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }

    // --- Thao tác cạnh ---
    private void OnAddEdgeClick(object? sender, RoutedEventArgs e)
    {
        if (FromVertexComboBox.SelectedItem is not string from
            || ToVertexComboBox.SelectedItem is not string to)
        {
            return;
        }

        var weight = (double)(EdgeWeightInput.Value ?? 1m);
        try
        {
            editor.AddEdge(from, to, weight);
            StatusText.Text = $"Đã thêm cạnh ({from}, {to}).";
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }

    private void OnRemoveEdgeClick(object? sender, RoutedEventArgs e)
    {
        if (FromVertexComboBox.SelectedItem is not string from
            || ToVertexComboBox.SelectedItem is not string to)
        {
            return;
        }

        try
        {
            editor.RemoveEdge(from, to);
            StatusText.Text = $"Đã xóa cạnh ({from}, {to}).";
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }

    private void OnSetEdgeWeightClick(object? sender, RoutedEventArgs e)
    {
        if (FromVertexComboBox.SelectedItem is not string from
            || ToVertexComboBox.SelectedItem is not string to)
        {
            return;
        }

        var weight = (double)(EdgeWeightInput.Value ?? 1m);
        try
        {
            editor.SetEdgeWeight(from, to, weight);
            StatusText.Text = $"Đã đổi trọng số cạnh ({from}, {to}) thành {weight}.";
        }
        catch (Exception ex) when (ex is GraphRuleException or RunRuleException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }

    // --- Lưu và mở đồ thị ---
    private async void OnSaveGraphClick(object? sender, RoutedEventArgs e)
    {
        var fileName = FileNameTextBox.Text ?? string.Empty;

        // kiểm tra tồn tại (tên tệp sai ném GraphFileNameException ngay tại đây).
        bool exists;
        try
        {
            exists = saveController.FileExists(fileName);
        }
        catch (GraphFileNameException ex)
        {
            StatusText.Text = ex.Message;
            return;
        }

        if (exists)
        {
            var overwrite = await new ConfirmDialog($"Tệp '{fileName.Trim()}' đã tồn tại. Ghi đè?")
                .ShowDialog<bool>(this);
            if (!overwrite)
            {
                StatusText.Text = "Đã hủy lưu đồ thị.";
                return;
            }
        }

        // thực hiện lưu.
        try
        {
            saveController.Save(fileName);
            StatusText.Text = $"Đã lưu tệp '{fileName.Trim()}'.";
        }
        catch (Exception ex) when (ex is GraphRuleException or GraphFileNameException or GraphStorageException)
        {
            StatusText.Text = ex.Message;
            Refresh();
            return;
        }

        Refresh();

        // làm mới danh sách trong try/catch riêng để lỗi đọc thư mục không phủ nhận lần lưu thành công.
        RefreshFileList(showErrorInStatus: false);
    }

    private void OnRefreshFilesClick(object? sender, RoutedEventArgs e)
    {
        RefreshFileList(showErrorInStatus: true);
    }

    private async void OnOpenGraphClick(object? sender, RoutedEventArgs e)
    {
        if (GraphFilesListBox.SelectedItem is not string fileName) return;

        var message = editor.HasUnsavedChanges
            ? $"Đồ thị hiện tại có thay đổi chưa lưu. Mở '{fileName}' sẽ bỏ các thay đổi này. Tiếp tục?"
            : $"Thay đồ thị hiện tại bằng '{fileName}'?";

        var ok = await new ConfirmDialog(message).ShowDialog<bool>(this);
        if (!ok)
        {
            StatusText.Text = "Đã hủy mở đồ thị.";
            return;
        }

        try
        {
            openController.Open(fileName);
            selectedVertexLabel = null;
            draggingVertexLabel = null;
            StatusText.Text = $"Đã mở tệp '{fileName}'.";
        }
        catch (Exception ex) when (ex is RunRuleException or GraphFileNameException
            or GraphFileFormatException or GraphStorageException)
        {
            StatusText.Text = ex.Message;
        }

        Refresh();
    }
    private void Refresh()
    {
        var graph = editor.CurrentGraph;
        var labels = graph.Vertices.Select(v => v.Label).ToList();

        if (selectedVertexLabel is not null && !labels.Contains(selectedVertexLabel))
        {
            selectedVertexLabel = null;
        }

        GraphRenderer.Render(GraphCanvas, graph, selectedVertexLabel);

        GraphTitleText.Text = graph.Name;
        var dirText = graph.IsDirected ? "Có hướng" : "Vô hướng";
        var weightText = graph.IsWeighted ? "Có trọng số" : "Không trọng số";
        // hiển thị loại đồ thị
        GraphTypeText.Text = $"{dirText} · {weightText}";
        UnsavedChangesText.IsVisible = editor.HasUnsavedChanges;
        EmptyGraphHint.IsVisible = graph.IsEmpty();
        GraphCountsText.Text = $"{graph.Vertices.Count} đỉnh · {graph.Edges.Count} cạnh";

        SelectedVertexText.Text = selectedVertexLabel is null
            ? "Chưa chọn đỉnh nào."
            : $"Đang chọn đỉnh: {selectedVertexLabel}";
        RemoveVertexButton.IsEnabled = selectedVertexLabel is not null;

        EdgeWeightInput.IsEnabled = graph.IsWeighted;
        SyncVertexComboBox(FromVertexComboBox, labels);
        SyncVertexComboBox(ToVertexComboBox, labels);
        UpdateEdgeButtons();
    }

    private static void SyncVertexComboBox(ComboBox comboBox, List<string> labels)
    {
        var previous = comboBox.SelectedItem as string;
        comboBox.ItemsSource = labels;
        comboBox.SelectedItem = previous is not null && labels.Contains(previous) ? previous : null;
    }

    private void UpdateEdgeButtons()
    {
        var hasPair = FromVertexComboBox.SelectedItem is string && ToVertexComboBox.SelectedItem is string;

        AddEdgeButton.IsEnabled = hasPair;
        RemoveEdgeButton.IsEnabled = hasPair;
        SetEdgeWeightButton.IsEnabled = hasPair && editor.CurrentGraph.IsWeighted;
    }

    private void RefreshFileList(bool showErrorInStatus)
    {
        try
        {
            var files = openController.ListFiles();
            var previous = GraphFilesListBox.SelectedItem as string;
            GraphFilesListBox.ItemsSource = files;
            GraphFilesListBox.SelectedItem = previous is not null && files.Contains(previous) ? previous : null;
            OpenGraphButton.IsEnabled = GraphFilesListBox.SelectedItem is string;
        }
        catch (GraphStorageException ex)
        {
            if (showErrorInStatus)
            {
                StatusText.Text = ex.Message;
            }
        }
    }
}
