using BizFlow.Abstractions;
using BizFlow.Abstractions.Features.AddPipeline;
using BizFlow.Abstractions.Features.CancelPipeline;
using BizFlow.Abstractions.Features.DeletePipeline;
using BizFlow.Abstractions.Features.StartNowPipeline;
using BizFlow.Abstractions.Features.StatusPipeline;
using BizFlow.Abstractions.Model;
//using BizFlow.Core.Internal.Features.StartNowPipeline;
using BizFlow.Schedules.Cron;
using BizFlow.Schedules.Interval;
using Cronos;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BizFlow.Samples.WebApi.Controllers
{
    [ApiController]
    [Route("biz-flow")]
    public class BizFlowController : ControllerBase
    {
        public BizFlowController() { }

        #region new-api

        /// <summary>
        /// Добавление нового пайплайна (interval)
        /// </summary>
        /// <returns>Результат выполнения операции</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BizFlowCommandResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(BizFlowCommandResult))]
        [Consumes("application/json")]
        [HttpPost("new-pipeline-interval")]
        public async Task<IActionResult> CreatePipelineIntervalAsync(
            [FromServices] IAddPipelineHandler addPipelineHandler, 
            [FromBody] AddIntervalPipelineRequest request, 
            CancellationToken ct)
        {
            if (request.IntervalSeconds <= 0)
            {
                return BadRequest("IntervalSeconds must be greater than zero.");
            }

            // 1. Создаем расписание (TimeSpan.FromSeconds выбросит исключение, если вдруг что-то не так, но мы уже проверили)
            var schedule = new IntervalSchedule(TimeSpan.FromSeconds(request.IntervalSeconds));

            // 2. Формируем команду
            var command = MapToCommand(request.Name, schedule, request.Description, request.Blocked, request.PipelineItems);

            // 3. Вызываем хендлер
            var result = await addPipelineHandler.AddPipelineAsync(command, ct);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Добавление нового пайплайна (cron)
        /// </summary>
        /// <returns>Результат выполнения операции</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BizFlowCommandResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(BizFlowCommandResult))]
        [Consumes("application/json")]
        [HttpPost("new-pipeline-cron")]
        public async Task<IActionResult> CreatePipelineCronAsync(
            [FromServices] IAddPipelineHandler addPipelineHandler,
            [FromBody] AddCronPipelineRequest request,
            CancellationToken ct)
        {
            TimeZoneInfo? timeZone = null;

            // 1. Безопасно парсим часовой пояс
            if (!string.IsNullOrWhiteSpace(request.TimeZoneId))
            {
                try
                {
                    timeZone = TimeZoneInfo.FindSystemTimeZoneById(request.TimeZoneId);
                }
                catch (TimeZoneNotFoundException)
                {
                    return BadRequest($"Time zone '{request.TimeZoneId}' not found on this system.");
                }
                catch (InvalidTimeZoneException)
                {
                    return BadRequest($"Time zone '{request.TimeZoneId}' is invalid.");
                }
            }

            try
            {
                // 2. Создаем Cron-расписание (CronExpression.Parse выбросит CronFormatException, если выражение неверное)
                var schedule = new CronSchedule(request.CronExpression, timeZone);

                // 3. Формируем команду
                var command = MapToCommand(request.Name, schedule, request.Description, request.Blocked, request.PipelineItems);

                // 4. Вызываем хендлер
                var result = await addPipelineHandler.AddPipelineAsync(command, ct);

                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex) when (ex is CronFormatException || ex is ArgumentException)
            {
                return BadRequest($"Invalid CRON expression: {ex.Message}");
            }
        }

        /// <summary>
        /// Удаление пайплайна
        /// </summary>
        /// <returns>Результат выполнения операции</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BizFlowCommandResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(BizFlowCommandResult))]
        [HttpDelete("{name}")]
        public async Task<IActionResult> DeletePipelineAsync(
            [FromServices] IDeletePipelineHandler deletePipelineHandler,
            string name,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest($"Pipeline name is required.");
            }

            DeletePipelineCommand command = new DeletePipelineCommand()
            {
                Name = name,
            };

            var result = await deletePipelineHandler.DeletePipelineAsync(command, ct);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Отмена выполнения пайплайна
        /// </summary>
        /// <returns>Результат операции</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BizFlowCommandResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(BizFlowCommandResult))]
        [Consumes("application/json")]
        [HttpPost("{name}/cancel")]
        public async Task<IActionResult> CancelPipeline([FromRoute] string name,
            [FromServices] ICancelPipelineHandler handler, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest($"Pipeline name is required.");
            }

            var command = new CancelPipelineCommand()
            {
                PipelineName = name,
            };

            var result = await handler.CancelPipelineAsync(command, ct);

            return result.Success ? Ok(result) : BadRequest(result);
        }


        private static AddPipelineCommand MapToCommand(
            string name,
            ISchedule schedule,
            string? description,
            bool blocked,
            List<AddPipelineItemRequest> items)
        {
            return new AddPipelineCommand
            {
                Name = name,
                Schedule = schedule,
                Description = description,
                Blocked = blocked,
                PipelineItems = items.Select(x => new AddPipelineItemCommand
                {
                    TypeOperationId = x.TypeOperationId,
                    SortOrder = x.SortOrder,
                    Description = x.Description,
                    Blocked = x.Blocked,
                    Options = x.Options
                }).ToList()
            };
        }

        public class AddIntervalPipelineRequest
        {
            public string Name { get; set; } = string.Empty;

            /// <summary>
            /// Интервал выполнения в секундах.
            /// </summary>
            public int IntervalSeconds { get; set; }

            public string? Description { get; set; }
            public bool Blocked { get; set; }
            public List<AddPipelineItemRequest> PipelineItems { get; set; } = [];
        }

        public class AddCronPipelineRequest
        {
            public string Name { get; set; } = string.Empty;

            /// <summary>
            /// CRON-выражение (например, "*/5 * * * *").
            /// </summary>
            public string CronExpression { get; set; } = string.Empty;

            /// <summary>
            /// Идентификатор часового пояса (например, "UTC", "Europe/Moscow", "America/New_York"). 
            /// Если не указан, используется UTC.
            /// </summary>
            public string? TimeZoneId { get; set; }

            public string? Description { get; set; }
            public bool Blocked { get; set; }
            public List<AddPipelineItemRequest> PipelineItems { get; set; } = [];
        }

        public class AddPipelineItemRequest
        {
            public string TypeOperationId { get; set; } = string.Empty;
            public int SortOrder { get; set; }
            public string? Description { get; set; }
            public bool Blocked { get; set; }
            public JsonElement Options { get; set; }
        }

        #endregion


        /// И еще журнал, блокировка\разблокировка, пайплайнов\элементов


        /// <summary>
        /// Немедленный запуск пайплайна
        /// </summary>
        /// <returns>Результат выполнения операции</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BizFlowCommandResult))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Consumes("application/json")]
        [HttpPost("pipeline/{pipelineName}/startNow")]
        public async Task<IActionResult> StartNowPipeline([FromRoute] string pipelineName,
            [FromServices] IStartNowPipelineHandler handler)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await handler.StartNowPipelineAsync(new StartNowPipelineCommand() { Name = pipelineName });
            return Ok(result);
        }

        /// <summary>
        /// Получение статуса выполнения пайплайна
        /// </summary>
        /// <returns>Статус выполнения пайплайна</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StatusPipelineResult))]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Consumes("application/json")]
        [HttpPost("pipeline/{pipelineName}/statusPipeline")]
        public async Task<IActionResult> StatusPipeline([FromRoute] string pipelineName,
            [FromServices] IStatusPipelineHandler handler)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await handler.StatusPipeline(new StatusPipelineCommand() { Name = pipelineName });
            return Ok(result);
        }











    }

    public class PagedResponse<T>
    {
        public IReadOnlyCollection<T> Data { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
