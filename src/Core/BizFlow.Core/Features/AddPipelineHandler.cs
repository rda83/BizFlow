
using BizFlow.Abstractions;
using BizFlow.Abstractions.Features.AddPipeline;
using BizFlow.Abstractions.Model;
using Microsoft.Extensions.Logging;

namespace BizFlow.Core.Features
{
    /// <inheritdoc/>
    public class AddPipelineHandler : IAddPipelineHandler
    {
        private readonly IPipelineRegistry _pipelineRegistry;
        private readonly ILogger<AddPipelineHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="AddPipelineHandler"/> class.
        /// </summary>
        /// <param name="pipelineRegistry">The registry used to store pipeline definitions.</param>
        /// <param name="logger">The logger used for diagnostics.</param>
        public AddPipelineHandler(IPipelineRegistry pipelineRegistry, ILogger<AddPipelineHandler> logger)
        {
            _pipelineRegistry = pipelineRegistry;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<BizFlowCommandResult> AddPipelineAsync(AddPipelineCommand command, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            var pipeline = new Pipeline()
            {
                Name = command.Name,
                Schedule = command.Schedule,
                Blocked = command.Blocked,
                Description = command.Description,
                PipelineItems = [ .. command.PipelineItems.Select(x => new PipelineItem()
                {
                    TypeOperationId = x.TypeOperationId,
                    SortOrder = x.SortOrder,
                    Description = x.Description,
                    Blocked = x.Blocked,
                    Options = x.Options,
                })],
            };

            try
            {
                await _pipelineRegistry.CreateAsync(pipeline, ct);
                _logger.LogInformation("Successfully created pipeline '{PipelineName}'", pipeline.Name);

                return BizFlowCommandResult.Ok();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to create pipeline '{PipelineName}': {Message}", pipeline.Name, ex.Message);
                return BizFlowCommandResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating pipeline '{PipelineName}'", pipeline.Name);
                return BizFlowCommandResult.Fail(ex.Message);
            }
        }
    }
}
