namespace BizFlow.Abstractions.Model
{
    /// <summary>
    /// Represents a validation error associated with a specific pipeline item.
    /// </summary>
    /// <remarks>
    /// This class is typically used within <see cref="BizFlowCommandResult"/> to provide 
    /// detailed feedback when one or more pipeline items fail validation (e.g., when their 
    /// configuration options are invalid).
    /// </remarks>
    public class CheckItemsError
    {
        /// <summary>
        /// Gets or sets the operation type identifier of the pipeline item that failed validation.
        /// </summary>
        /// <value>
        /// The operation type identifier string, or <see langword="null"/> if not applicable.
        /// </value>
        public string? TypeOperationId { get; set; }

        /// <summary>
        /// Gets or sets the sort order of the pipeline item.
        /// </summary>
        /// <remarks>
        /// This helps to locate the exact step in the pipeline that contains the error.
        /// </remarks>
        public int SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the description of the pipeline item that failed validation.
        /// </summary>
        /// <value>
        /// The item description, or <see langword="null"/> if no description was provided.
        /// </value>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the specific error message detailing why the validation failed.
        /// </summary>
        /// <value>
        /// The validation error message, or <see langword="null"/> if not provided.
        /// </value>
        public string? Message { get; set; }
    }
}
