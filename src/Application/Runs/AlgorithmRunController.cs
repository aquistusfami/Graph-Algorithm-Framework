using GraphAlgorithmFramework.Core.Runs;

namespace GraphAlgorithmFramework.Application.Runs;

public sealed class AlgorithmRunController
{
    private readonly double defaultRunSpeed;
    private readonly object syncRoot = new();

    public AlgorithmRunController(double defaultRunSpeed)
    {
        if (!double.IsFinite(defaultRunSpeed) || defaultRunSpeed <= 0)
        {
            throw new RunRuleException("Tốc độ chạy mặc định phải là số hữu hạn lớn hơn 0.");
        }
        this.defaultRunSpeed = defaultRunSpeed;
    }

    public bool HasSession
    {
        get
        {
            lock (syncRoot)
            {
                // trả tạm false ở phiên bản này
                return false;
            }
        }
    }
}
