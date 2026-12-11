//using BizFlow.Core.Contracts.Storage;
//using BizFlow.Core.Internal.Shared;
using BizFlow.Abstractions.Features.StartNowPipeline;
using BizFlow.Abstractions.Model;

namespace BizFlow.Core.Features
{
    public class StartNowPipelineHandler : IStartNowPipelineHandler
    {
        public Task<BizFlowCommandResult> StartNowPipelineAsync(StartNowPipelineCommand command, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
