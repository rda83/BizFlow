using BizFlow.Abstractions.Model;

namespace BizFlow.Abstractions.Features.StartNowPipeline
{
    public interface IStartNowPipelineHandler
    {
        Task<BizFlowCommandResult> StartNowPipelineAsync(StartNowPipelineCommand command,
            CancellationToken ct = default);
    }
}
