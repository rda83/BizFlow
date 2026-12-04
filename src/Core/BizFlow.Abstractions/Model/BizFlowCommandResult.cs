namespace BizFlow.Abstractions.Model
{
    /// <summary>
    /// Represents the standard result of a command executed within the BizFlow library.
    /// </summary>
    /// <remarks>
    /// This class is used by command handlers to communicate the outcome of an operation 
    /// (such as creating or deleting a pipeline) back to the caller. 
    /// It indicates success, provides optional error messages, and can carry execution identifiers 
    /// or validation details.
    /// </remarks>
    public class BizFlowCommandResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the command executed successfully.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets an optional message providing details about the result (usually an error message).
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the execution instance (launch), if applicable.
        /// </summary>
        /// <remarks>
        /// Typically populated for commands that initiate a run (e.g., StartNow), 
        /// rather than configuration commands like Add or Delete.
        /// </remarks>
        public string? LaunchId { get; set; }

        /// <summary>
        /// Gets or sets a collection of validation errors related to specific pipeline items.
        /// </summary>
        public List<CheckItemsError> CheckItemsErrors { get; set; } = [];

        /// <summary>
        /// Creates a successful result.
        /// </summary>
        /// <returns>A <see cref="BizFlowCommandResult"/> indicating success.</returns>
        public static BizFlowCommandResult Ok() => new() { Success = true };

        /// <summary>
        /// Creates a successful result with an associated launch identifier.
        /// </summary>
        /// <param name="launchId">The unique identifier of the execution instance.</param>
        /// <returns>A <see cref="BizFlowCommandResult"/> indicating success with the provided launch ID.</returns>
        public static BizFlowCommandResult OkWithLaunchId(string launchId) => new() { Success = true, LaunchId = launchId };

        /// <summary>
        /// Creates a failed result with an error message.
        /// </summary>
        /// <param name="message">The message describing the failure.</param>
        /// <returns>A <see cref="BizFlowCommandResult"/> indicating failure.</returns>
        public static BizFlowCommandResult Fail(string message) => new() { Success = false, Message = message };

        /// <summary>
        /// Creates a failed result containing a list of pipeline item validation errors.
        /// </summary>
        /// <param name="errors">The collection of validation errors.</param>
        /// <returns>A <see cref="BizFlowCommandResult"/> indicating failure due to validation errors.</returns>
        public static BizFlowCommandResult Fail(List<CheckItemsError> errors) => new() { Success = false, CheckItemsErrors = errors };
    }
}
