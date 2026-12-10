using BizFlow.Abstractions.Model;

namespace BizFlow.Abstractions.Features.DeletePipeline
{
    public interface IDeletePipelineHandler
    {
        Task<BizFlowCommandResult> DeletePipelineAsync(DeletePipelineCommand command,
            CancellationToken cancellationToken = default);
    }
}
