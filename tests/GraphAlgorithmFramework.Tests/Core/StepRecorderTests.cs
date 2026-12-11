using GraphAlgorithmFramework.Core.Algorithms;
using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Tests.Core;

public sealed class StepRecorderTests
{
    [Fact]
    public void CommitStep_ReplayExecuteAndUndoOnFreshState_MatchesShadowAndRestoresStepZero()
    {
        // Given
        var labels = new[] { "A", "B" };
        var recorder = new StepRecorder(labels);
        var replay = new RunState(labels);

        // When (ghi 2 bước trên bản bóng)
        recorder.SetStructureName("Hàng đợi (Queue)");
        recorder.SetStatus("A", VertexStatus.Queued);
        recorder.Enqueue("A");
        recorder.CommitStep(0, "Khởi tạo hàng đợi với A.");

        recorder.RemoveAt(0);
        recorder.SetStatus("A", VertexStatus.Visiting);
        recorder.SetNote("A", "#1");
        recorder.SetHighlightedEdge(("A", "B"));
        recorder.InsertAt(0, "B");
        recorder.CommitStep(2, "Lấy A ra xét và đưa B vào hàng đợi.");

        // Then (tự đánh số 1..2, chạy Execute xuôi trên RunState mới khớp hệt bản bóng)
        Assert.Equal(2, recorder.Steps.Count);
        Assert.Equal(1, recorder.Steps[0].Number);
        Assert.Equal(2, recorder.Steps[1].Number);

        foreach (var step in recorder.Steps)
        {
            step.Execute(replay);
        }

        Assert.Equal("Hàng đợi (Queue)", replay.StructureName);
        Assert.Equal(VertexStatus.Visiting, replay.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Unvisited, replay.VertexStatuses["B"]);
        Assert.Equal("#1", replay.VertexNotes["A"]);
        Assert.Equal(("A", "B"), replay.HighlightedEdge);
        Assert.Equal(new[] { "B" }, replay.StructureContents);
        Assert.Equal(VertexStatus.Visiting, recorder.GetStatus("A"));
        Assert.Equal(1, recorder.StructureCount);

        // When (Undo ngược từ bước 2 về mốc 0)
        for (var i = recorder.Steps.Count - 1; i >= 0; i--)
        {
            recorder.Steps[i].Undo(replay);
        }

        // Then (khôi phục đúng mốc 0)
        Assert.Equal(string.Empty, replay.StructureName);
        Assert.Equal(VertexStatus.Unvisited, replay.VertexStatuses["A"]);
        Assert.Equal(VertexStatus.Unvisited, replay.VertexStatuses["B"]);
        Assert.Empty(replay.VertexNotes);
        Assert.Null(replay.HighlightedEdge);
        Assert.Empty(replay.StructureContents);
    }

    [Fact]
    public void Recorder_SkipsNoOpChangesAndValidatesArguments()
    {
        // Given
        var recorder = new StepRecorder(new[] { "A" });
        var replay = new RunState(new[] { "A" });

        // When (ghi các giá trị trùng trạng thái hiện tại)
        recorder.SetStructureName(string.Empty);
        recorder.SetStatus("A", VertexStatus.Unvisited);
        recorder.SetNote("A", null);
        recorder.SetHighlightedEdge(null);
        recorder.CommitStep(0, "Bước không đổi trạng thái.");
        recorder.Steps[0].Execute(replay);
        recorder.Steps[0].Undo(replay);

        // Then
        Assert.Equal(VertexStatus.Unvisited, replay.VertexStatuses["A"]);
        Assert.Throws<ArgumentNullException>(() => recorder.SetStructureName(null!));
        Assert.Throws<ArgumentNullException>(() => recorder.SetStatus(null!, VertexStatus.Visiting));
        Assert.Throws<ArgumentException>(() => recorder.SetStatus("Z", VertexStatus.Visiting));
        Assert.Throws<ArgumentNullException>(() => recorder.SetNote(null!, "#1"));
        Assert.Throws<ArgumentException>(() => recorder.SetNote("Z", null));
        Assert.Throws<ArgumentNullException>(() => recorder.GetStatus(null!));
        Assert.Throws<ArgumentException>(() => recorder.GetStatus("Z"));
        Assert.Throws<ArgumentException>(() => recorder.SetHighlightedEdge(("A", "Z")));
        Assert.Throws<ArgumentOutOfRangeException>(() => recorder.RemoveAt(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => recorder.RemoveAt(0));
    }
}
