using BizFlow.Abstractions;
using BizFlow.Abstractions.Features.DeletePipeline;
using BizFlow.Abstractions.Model;
using Microsoft.Extensions.Logging;

namespace BizFlow.Core.Features
{
    /// <inheritdoc/>
    public class DeletePipelineHandler : IDeletePipelineHandler
    {
        private readonly IPipelineRegistry _pipelineRegistry;
        private readonly ILogger<DeletePipelineHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletePipelineHandler"/> class.
        /// </summary>
        /// <param name="pipelineRegistry">The registry used to manage pipeline definitions.</param>
        /// <param name="logger">The logger used for diagnostics and auditing.</param>
        public DeletePipelineHandler(IPipelineRegistry pipelineRegistry, ILogger<DeletePipelineHandler> logger)
        {
            _pipelineRegistry = pipelineRegistry;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<BizFlowCommandResult> DeletePipelineAsync(DeletePipelineCommand command, 
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(command.Name))
            {
                return BizFlowCommandResult.Fail("Pipeline name is required.");
            }

            var exist = await _pipelineRegistry.ExistAsync(command.Name, ct);
            if (!exist)
            {
                return BizFlowCommandResult.Fail($"Pipeline '{command.Name}' not found.");
            }

            try
            {
                var removed = await _pipelineRegistry.RemoveAsync(command.Name, ct);

                if (!removed)
                {
                    _logger.LogWarning("Cannot delete pipeline '{PipelineName}' because it is currently running.", command.Name);

                    return BizFlowCommandResult.Fail(
                        $"Pipeline '{command.Name}' cannot be deleted because it is currently running. Please cancel it first.");
                }

                _logger.LogInformation("Successfully deleted pipeline '{PipelineName}'", command.Name);
                return BizFlowCommandResult.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting pipeline '{PipelineName}'", command.Name);
                return BizFlowCommandResult.Fail(ex.Message);
            }
        }
    }
}
