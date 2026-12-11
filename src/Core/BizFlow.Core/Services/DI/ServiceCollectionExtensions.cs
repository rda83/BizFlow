using BizFlow.Abstractions;
using BizFlow.Abstractions.Features.AddPipeline;
using BizFlow.Abstractions.Features.CancelPipeline;
using BizFlow.Abstractions.Features.DeletePipeline;
using BizFlow.Abstractions.Model;
using BizFlow.Core.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace BizFlow.Core.Services.DI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBizFlow(
            this IServiceCollection services,
            Assembly assembly,
            params Assembly[] additionalAssemblies)
        {
            

            var allAssemblies = new List<Assembly> { assembly };
            allAssemblies.AddRange(additionalAssemblies);

            services.AddBizFlowWorkers(allAssemblies.ToArray());


            services.AddBizFlowCore();

            return services;
        }

        public static IServiceCollection AddBizFlowCore(this IServiceCollection services)
        {
            // Внутренния сервисы ядра
            services.AddSingleton<PipelineStateService>();
            services.TryAddSingleton<IPipelineRegistry, DefaultPipelineRegistry>();
            services.AddScoped<PipelineExecutor>();

            // Журнал по умолчанию
            services.TryAddSingleton<IExecutionJournal, NullExecutionJournal>();

            // Тайм провайдер по умолчанию
            services.TryAddSingleton<ITimeProvider, SystemTimeProvider>();

            // Регистрация планировщика как HostedService
            // регистрируем как Singleton, чтобы иметь доступ к ICancellationService

            services.AddSingleton<BizFlowScheduler>();
            services.AddHostedService(sp => sp.GetRequiredService<BizFlowScheduler>());

            // Регистрируем интерфейс отмены выполнения, который смотрит на тот же экземпляр
            services.AddSingleton<ICancellationService>(sp => sp.GetRequiredService<BizFlowScheduler>());

            services.AddScoped<IAddPipelineHandler, AddPipelineHandler>();
            services.AddScoped<IDeletePipelineHandler, DeletePipelineHandler>();
            services.AddScoped<ICancelPipelineHandler, CancelPipelineHandler>();

            return services;
        }

        public static void AddBizFlowWorkers(this IServiceCollection services, params Assembly[] assemblies)
        {
            var interfaceType = typeof(IWorker);
            foreach (var _assembly in assemblies)
            {
                var types = _assembly.GetTypes()
                    .Where(t => t.IsClass
                        && t.IsPublic
                        && !t.IsAbstract
                        && interfaceType.IsAssignableFrom(t));

                foreach (var _type in types)
                {
                    var columnAttribute = (TypeOperationIdAttribute?)Attribute.GetCustomAttribute(
                        _type, typeof(TypeOperationIdAttribute));


                    if (columnAttribute != null &&
                        !string.IsNullOrWhiteSpace(columnAttribute.TypeOperationId)) //TODO Необходима валидация TypeOperationId
                    {
                        services.AddKeyedScoped(typeof(IWorker), columnAttribute.TypeOperationId, _type);
                    }
                    else
                    {
                        throw new InvalidOperationException(
                            $"Worker '{_type.Name}' must have a valid [TypeOperationId] attribute. " +
                            $"Ensure the attribute is present and the ID is not empty.");
                    }
                }
            }
        }
    }
}
