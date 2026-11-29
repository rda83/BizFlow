using BizFlow.Abstractions;
using BizFlow.Abstractions.Model;
using System.Text.Json;

namespace BizFlow.Samples.WebApi.Workers
{
    [TypeOperationId("delay-3min")]
    public class Delay3MinWorker : IWorker
    {
        public async Task ExecuteAsync(WorkerContext ctx, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            Console.WriteLine($"DELAY 3 MIN WORKER START: сurrent UTC time: {DateTime.UtcNow}.");

            await Task.Delay(120_000, ct);

            Console.WriteLine($"DELAY 3 MIN WORKER END: сurrent UTC time: {DateTime.UtcNow}.");
        }

        public T? GetOptions<T>(JsonElement? options) where T : class
        {
            throw new NotImplementedException();
        }
    }
}
