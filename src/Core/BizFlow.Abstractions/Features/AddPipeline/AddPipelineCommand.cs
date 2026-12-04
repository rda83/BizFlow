using System.Text.Json;

namespace BizFlow.Abstractions.Features.AddPipeline
{
    /// <summary>
    /// Represents a command to register a new pipeline in the system.
    /// </summary>
    /// <remarks>
    /// This is a Data Transfer Object (DTO). 
    /// It carries the necessary data from the client to the <see cref="IAddPipelineHandler"/>.
    /// </remarks>
    public class AddPipelineCommand
    {
        /// <summary>
        /// Gets or sets the unique name of the pipeline to be created.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the schedule that dictates when the pipeline should run.
        /// </summary>
        public required ISchedule Schedule { get; set; }

        /// <summary>
        /// Gets or sets an optional description providing more context about the pipeline's purpose.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the entire pipeline should be created in a blocked state.
        /// </summary>
        public bool Blocked { get; set; }

        /// <summary>
        /// Gets or sets the collection of items (steps) that make up this pipeline.
        /// </summary>
        /// <value>
        /// A list of <see cref="AddPipelineItemCommand"/> objects. Defaults to an empty list.
        /// </value>
        public List<AddPipelineItemCommand> PipelineItems { get; set; } = [];
    }

    /// <summary>
    /// Represents a command containing the configuration for a single item within a new pipeline.
    /// </summary>
    public class AddPipelineItemCommand
    {
        /// <summary>
        /// Gets or sets the operation type identifier used to resolve the specific <see cref="IWorker"/> 
        /// implementation for this item.
        /// </summary>
        public required string TypeOperationId { get; set; }

        /// <summary>
        /// Gets or sets the order in which this item should be executed relative to other items in the pipeline.
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Gets or sets an optional description of the item's purpose.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this specific item should be created in a blocked state.
        /// </summary>
        public bool Blocked { get; set; }

        /// <summary>
        /// Gets or sets the JSON configuration options passed to the worker during execution.
        /// </summary>
        public JsonElement Options { get; set; }
    }
}
