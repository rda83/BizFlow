using BizFlow.Abstractions.Model;

namespace BizFlow.Abstractions.Features.AddPipeline
{

    /// <summary>
    /// Defines a contract for handling the <see cref="AddPipelineCommand"/>.
    /// </summary>
    public interface IAddPipelineHandler
    {
        /// <summary>
        /// Asynchronously registers a new pipeline in the system.
        /// </summary>
        /// <param name="command">The command containing the pipeline definition and its items.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A <see cref="BizFlowCommandResult"/> indicating whether the pipeline was successfully added.
        /// </returns>
        Task<BizFlowCommandResult> AddPipelineAsync(AddPipelineCommand command, CancellationToken ct = default);
    }
}
