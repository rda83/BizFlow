using BizFlow.Abstractions;
using BizFlow.Abstractions.Model;
using System.Text.Json;

namespace BizFlow.Samples.WebApi.Workers
{
    [TypeOperationId("not-process-cancellation-token-2")]
    public class NotProcessCancellationToken2Worker : IWorker
    {
        public async Task ExecuteAsync(WorkerContext ctx, CancellationToken ct)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"[ - {i} - ] Current UTC time: {DateTime.UtcNow}. not-process-cancellation-token-2");
                await Task.Delay(1000);
            }
        }

        public T? GetOptions<T>(JsonElement? options) where T : class
        {
            throw new NotImplementedException();
        }
    }
}
