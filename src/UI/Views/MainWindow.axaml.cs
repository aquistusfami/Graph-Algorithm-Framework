using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Interactivity;
using GraphAlgorithmFramework.Application.Graphs;
using GraphAlgorithmFramework.Application.Runs;
using GraphAlgorithmFramework.Core.Graphs;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.UI;

public partial class MainWindow : Window
{
    private readonly GraphEditorController editor;
    private readonly SaveGraphController saveController;
    private readonly OpenGraphController openController;
    private readonly AlgorithmSelectionController algorithmSelectionController;
    private readonly AlgorithmRunController runController;
    private readonly RunSessionController runSessionController;
    private readonly RunStateController runStateController;
    private readonly decimal? defaultRunSpeed;

    // trạng thái tạm riêng của giao diện
    private string? selectedVertexLabel;
    private string? draggingVertexLabel;

    public MainWindow(
        GraphEditorController editor,
        SaveGraphController saveController,
        OpenGraphController openController,
        string dataDirectory,
        IReadOnlyList<string> configWarnings,
        AlgorithmSelectionController algorithmSelectionController,
        AlgorithmRunController runController,
        RunSessionController runSessionController,
        RunStateController runStateController,
        decimal? defaultRunSpeed
    )
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(saveController);
        ArgumentNullException.ThrowIfNull(openController);
        ArgumentNullException.ThrowIfNull(algorithmSelectionController);
        ArgumentNullException.ThrowIfNull(runController);
        ArgumentNullException.ThrowIfNull(runStateController);
        ArgumentNullException.ThrowIfNull(runSessionController);

        this.editor = editor;
        this.saveController = saveController;
        this.openController = openController;
        this.algorithmSelectionController = algorithmSelectionController;
        this.runController = runController;
        this.runSessionController = runSessionController;
        this.runStateController = runStateController;
        this.defaultRunSpeed = defaultRunSpeed;
        InitializeComponent();

        AlgorithmComboBox.ItemsSource = algorithmSelectionController.GetAlgorithms().Select(a => a.Name).ToList();
        AlgorithmComboBox.SelectionChanged += OnAlgorithmSelectionChanged;
        StartSessionButton.Click += OnStartSessionClick;
        NextStepButton.Click += OnNextStepClick;
        PreviousStepButton.Click += OnPreviousStepClick;
        StopSessionButton.Click += OnStopSessionClick;
        PlayButton.Click += OnPlayClick;
        PauseButton.Click += OnPauseClick;
        ApplySpeedButton.Click += OnApplySpeedClick;
        runSessionController.StateChanged += OnRunStateChanged;
        NewGraphButton.Click += OnNewGraphClick;
        RemoveVertexButton.Click += OnRemoveVertexClick;
        AddEdgeButton.Click += OnAddEdgeClick;
        RemoveEdgeButton.Click += OnRemoveEdgeClick;
        SetEdgeWeightButton.Click += OnSetEdgeWeightClick;
        FromVertexComboBox.SelectionChanged += (_, _) => UpdateEdgeButtons();
        ToVertexComboBox.SelectionChanged += (_, _) => UpdateEdgeButtons();
        SourceVertexComboBox.SelectionChanged += (_, _) => UpdateStartButton();
        TargetVertexComboBox.SelectionChanged += (_, _) => UpdateStartButton();
        SaveGraphButton.Click += OnSaveGraphClick;
        RefreshFilesButton.Click += OnRefreshFilesClick;
        OpenGraphButton.Click += OnOpenGraphClick;
        GraphFilesListBox.SelectionChanged += (_, _) =>
            OpenGraphButton.IsEnabled = !runController.HasSession && GraphFilesListBox.SelectedItem is string;

        GraphCanvas.PointerPressed += OnCanvasPointerPressed;
        GraphCanvas.PointerMoved += OnCanvasPointerMoved;
        GraphCanvas.PointerReleased += OnCanvasPointerReleased;

        DataDirectoryText.Text = $"Thư mục dữ liệu: {dataDirectory}";
        SpeedInput.Value = this.defaultRunSpeed;
        if (configWarnings.Count > 0)
        {
            StatusText.Text = string.Join(" ", configWarnings);
        }

        Refresh();
        RefreshFileList(showErrorInStatus: configWarnings.Count == 0);
    }

    private void OnRunStateChanged(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(RefreshRun);
    }

    protected override void OnClosed(EventArgs e)
    {
        try
        {
            runSessionController.StateChanged -= OnRunStateChanged;
            if (runController.HasSession)
            {
                runSessionController.Stop();
            }
        }
        finally
        {
            base.OnClosed(e);
        }
    }
    private void OnStartSessionClick(object? sender, RoutedEventArgs e)
    {
        var index = AlgorithmComboBox.SelectedIndex;
        var list = algorithmSelectionController.GetAlgorithms();

        if (index < 0 || index >= list.Count) return;
        var algorithm = list[index];

        if (SourceVertexComboBox.SelectedItem is not string source) return;

        var target = algorithm.RequiresTarget
            ? TargetVertexComboBox.SelectedItem as string
            : null;

        try
        {
            var parameters = algorithmSelectionController.CreateParameters(source, target);
            runController.CreateSession(editor.CurrentGraph, algorithm, parameters);
            SpeedInput.Value = defaultRunSpeed;
            StatusText.Text = $"Đã tạo phiên chạy {algorithm.Name}";
            RefreshRun();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnNextStepClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            runSessionController.Next();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnPreviousStepClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            runSessionController.Previous();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnStopSessionClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            runSessionController.Stop();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnPlayClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            runSessionController.Play();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnPauseClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            runSessionController.Pause();
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void OnApplySpeedClick(object? sender, RoutedEventArgs e)
    {
        if (SpeedInput.Value is not decimal rawSpeed)
        {
            StatusText.Text = "Hãy nhập tốc độ chạy.";
            return;
        }

        try
        {
            var speed = (double)rawSpeed;
            runSessionController.SetSpeed(speed);
            StatusText.Text = $"Đã đổi tốc độ thành {speed:0.##} bước/giây.";
        }
        catch (RunRuleException ex)
        {
            StatusText.Text = ex.Message;
        }
    }
    private void OnAlgorithmSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var index = AlgorithmComboBox.SelectedIndex;
        var list = algorithmSelectionController.GetAlgorithms();

        if (index < 0 || index >= list.Count)
        {
            TargetVertexPanel.IsVisible = false;
            AlgorithmHintText.Text = "Chọn thuật toán để bắt đầu.";
            UpdateStartButton();
            return;
        }

        var algorithm = list[index];
        TargetVertexPanel.IsVisible = algorithm.RequiresTarget;
        AlgorithmHintText.Text = algorithm.RequiresTarget
            ? "Chọn đỉnh nguồn và đỉnh đích."
            : "Chọn đỉnh nguồn để bắt đầu duyệt.";
        UpdateStartButton();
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
        var x = Math.Max(pos.X, GraphRenderer.VertexRadius);
        var y = Math.Max(pos.Y, GraphRenderer.VertexRadius);

        try
        {
            if (AddVertexToolRadioButton.IsChecked == true)
            {
                editor.AddVertex(x, y);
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
        var x = Math.Max(pos.X, GraphRenderer.VertexRadius);
        var y = Math.Max(pos.Y, GraphRenderer.VertexRadius);
        try
        {
            editor.MoveVertex(draggingVertexLabel, x, y);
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
        var snap = runStateController.GetRunState();

        if (selectedVertexLabel is not null && !labels.Contains(selectedVertexLabel))
        {
            selectedVertexLabel = null;
        }

        GraphRenderer.Render(GraphCanvas, graph, snap is null ? selectedVertexLabel : null, snap);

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
        SyncVertexComboBox(SourceVertexComboBox, labels);
        SyncVertexComboBox(TargetVertexComboBox, labels);
        UpdateEdgeButtons();
        UpdateStartButton();
    }

    private void RefreshRun()
    {
        var snap = runStateController.GetRunState();
        var canEdit = snap is null;
        EditTab.IsEnabled = canEdit;
        GraphCanvas.IsHitTestVisible = canEdit;
        OpenGraphButton.IsEnabled = canEdit && GraphFilesListBox.SelectedItem is string;
        AlgorithmComboBox.IsEnabled = canEdit;
        SourceVertexComboBox.IsEnabled = canEdit;
        TargetVertexComboBox.IsEnabled = canEdit;
        UpdateStartButton();

        if (snap is null)
        {
            RunPanel.IsVisible = false;
            PreviousStepButton.IsEnabled = false;
            NextStepButton.IsEnabled = false;
            PlayButton.IsEnabled = false;
            PauseButton.IsEnabled = false;
            StopSessionButton.IsEnabled = false;
            ApplySpeedButton.IsEnabled = false;
            SpeedInput.IsEnabled = false;
            RunStatusText.Text = "Chưa có phiên chạy.";
            Refresh();
            return;
        }

        RunPanel.IsVisible = true;
        UpdateRunButtons(snap);
        RunStatusText.Text = snap.Status switch
        {
            RunSessionStatus.Ready => "Sẵn sàng",
            RunSessionStatus.Running => "Đang tự chạy",
            RunSessionStatus.Paused => "Tạm dừng",
            _ => "Đã dừng"
        };

        RunPositionText.Text = $"Bước {snap.Position} / {snap.TotalSteps}";
        PseudocodeListBox.ItemsSource = snap.PseudocodeLines.Select((line, i) => $"{i + 1}. {line}").ToList();
        PseudocodeListBox.SelectedIndex = snap.HighlightedLine ?? -1;
        ExplanationText.Text = snap.Explanation;
        StructureNameText.Text = string.IsNullOrEmpty(snap.StructureName) ? "Cấu trúc" : snap.StructureName;
        StructureItemsControl.ItemsSource = snap.StructureContents;
        ResultText.IsVisible = snap.ResultSummary is not null;
        ResultText.Text = snap.ResultSummary ?? string.Empty;

        GraphRenderer.Render(GraphCanvas, editor.CurrentGraph, null, snap);
    }

    private void UpdateRunButtons(RunStateSnapshot snap)
    {
        var isRunning = snap.Status == RunSessionStatus.Running;
        var canNext = snap.Position < snap.TotalSteps;
        var canPrevious = snap.Position > 0;

        PreviousStepButton.IsEnabled = !isRunning && canPrevious;
        NextStepButton.IsEnabled = !isRunning && canNext;
        PlayButton.IsEnabled = !isRunning && canNext;
        PauseButton.IsEnabled = isRunning;
        StopSessionButton.IsEnabled = true;
        SpeedInput.IsEnabled = true;
        ApplySpeedButton.IsEnabled = true;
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

    private void UpdateStartButton()
    {
        var index = AlgorithmComboBox.SelectedIndex;
        var list = algorithmSelectionController.GetAlgorithms();

        if (index < 0 || index >= list.Count || runController.HasSession)
        {
            StartSessionButton.IsEnabled = false;
            return;
        }

        var algorithm = list[index];
        var hasSource = SourceVertexComboBox.SelectedItem is string;
        var hasTarget = TargetVertexComboBox.SelectedItem is string;

        StartSessionButton.IsEnabled = hasSource && (!algorithm.RequiresTarget || hasTarget);
    }
    private void RefreshFileList(bool showErrorInStatus)
    {
        try
        {
            var files = openController.ListFiles();
            var previous = GraphFilesListBox.SelectedItem as string;
            GraphFilesListBox.ItemsSource = files;
            GraphFilesListBox.SelectedItem = previous is not null && files.Contains(previous) ? previous : null;
            OpenGraphButton.IsEnabled = !runController.HasSession && GraphFilesListBox.SelectedItem is string;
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
