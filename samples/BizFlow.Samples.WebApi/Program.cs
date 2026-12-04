using BizFlow.Abstractions;
using BizFlow.Core.Services.DI;
using BizFlow.ExecutionJournal.Logger;
using BizFlow.Schedules.Interval;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddBizFlow(typeof(Program).Assembly);
builder.Services.AddExecutionJournalLogger();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        //var pipelineRegistry = services.GetRequiredService<IPipelineRegistry>();
        //pipelineRegistry.Create(new BizFlow.Abstractions.Model.Pipeline()
        //{
        //    Name = "test",
        //    Schedule = new IntervalSchedule(TimeSpan.FromSeconds(15)),
        //    PipelineItems = new List<BizFlow.Abstractions.Model.PipelineItem>()
        //                {
        //                    new BizFlow.Abstractions.Model.PipelineItem()
        //                    {
        //                        TypeOperationId = "print-message",
        //                        Description = "Распечатка сообщения.",
        //                    }
        //                }
        //});

        //pipelineRegistry.Create(new BizFlow.Abstractions.Model.Pipeline()
        //{
        //    Name = "delay-3min-pipeline",
        //    Schedule = new CronSchedule("45,46,47,48 * * * *", TimeZoneInfo.Utc),
        //    PipelineItems = new List<BizFlow.Abstractions.Model.PipelineItem>()
        //    {
        //        new BizFlow.Abstractions.Model.PipelineItem()
        //        {
        //            TypeOperationId = "delay-3min",
        //            Description = "Процесс длительностью 5 минут",
        //            SortOrder = 1,
        //        },
        //    }
        //});
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while applying migrations: {ex.Message}");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
