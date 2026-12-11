using BizFlow.Abstractions.Model;

namespace BizFlow.Abstractions.Features.CancelPipeline
{
    /// <summary>
    /// Defines a contract for handling the <see cref="CancelPipelineCommand"/>.
    /// </summary>
    /// <remarks>
    /// Implementations of this interface are responsible for requesting the cancellation 
    /// of a currently running pipeline.
    /// </remarks>
    public interface ICancelPipelineHandler
    {
        /// <summary>
        /// Asynchronously requests the cancellation of a running pipeline.
        /// </summary>
        /// <param name="command">The command containing the name of the pipeline to cancel.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains 
        /// a <see cref="BizFlowCommandResult"/> indicating whether the cancellation request 
        /// was successfully processed.
        /// </returns>
        /// <exception cref="OperationCanceledException">
        /// The <paramref name="ct"/> was cancelled.
        /// </exception>
        Task<BizFlowCommandResult> CancelPipelineAsync(CancelPipelineCommand command,
            CancellationToken ct = default);
    }
}
