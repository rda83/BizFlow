using BizFlow.Abstractions;
using BizFlow.Abstractions.Features.CancelPipeline;
using BizFlow.Abstractions.Model;
using Microsoft.Extensions.Logging;

namespace BizFlow.Core.Features
{
    /// <inheritdoc/>
    public class CancelPipelineHandler : ICancelPipelineHandler
    {
        private readonly ICancellationService _cancellationService;
        private readonly ILogger<CancelPipelineHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelPipelineHandler"/> class.
        /// </summary>
        /// <param name="cancellationService">The service used to send cancellation requests to running pipelines.</param>
        /// <param name="logger">The logger used for diagnostics and auditing.</param>
        public CancelPipelineHandler(ICancellationService cancellationService, ILogger<CancelPipelineHandler> logger)
        {
            _cancellationService = cancellationService;
            _logger = logger;
        }

        /// <inheritdoc/>
        public Task<BizFlowCommandResult> CancelPipelineAsync(CancelPipelineCommand command, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(command.PipelineName))
            {
                return Task.FromResult(BizFlowCommandResult.Fail("Pipeline name is required."));
            }

            var cancelled = _cancellationService.Cancel(command.PipelineName);

            if (cancelled)
            {
                _logger.LogInformation("Successfully sent cancellation request for pipeline '{PipelineName}'", command.PipelineName);
                return Task.FromResult(BizFlowCommandResult.Ok());
            }

            _logger.LogWarning("Failed to cancel pipeline '{PipelineName}': it is not running or does not exist.", command.PipelineName);
            return Task.FromResult(BizFlowCommandResult.Fail($"Pipeline '{command.PipelineName}' is not running or does not exist."));
        }
    }
}
