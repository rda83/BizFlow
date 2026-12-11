using BizFlow.Abstractions.Model;

namespace BizFlow.Abstractions.Features.StatusPipeline
{
    public interface IStatusPipelineHandler
    {
        Task<StatusPipelineResult> StatusPipeline(StatusPipelineCommand command,
            CancellationToken cancellationToken = default);
    }
}
