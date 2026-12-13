using Marten;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Configuration;
using Orleans.GrainDirectory;
using Orleans.Hosting;
using Orleans.Runtime.Hosting;

namespace WebNet.OrleansToolkit.MartenGrainDirectory
{
    public static class SiloBuilderExtensions
    {
        private static IServiceCollection AddMartenGrainDirectory(this IServiceCollection services, string name, Action<StoreOptions> configure)
        {
            return services.AddGrainDirectory<MartenGrainDirectory>(name, (sp, key) => ActivatorUtilities.CreateInstance<MartenGrainDirectory>(sp, sp.GetOptionsByName<StoreOptions>(name)));
        }

        public static ISiloBuilder AddMartenGrainDirectory(this ISiloBuilder builder, string name, Action<StoreOptions> configure)
        {
            return builder.ConfigureServices(services => services.AddMartenGrainDirectory(name, configure));
        }

        public static ISiloBuilder UseMartenGrainDirectoryAsDefault(this ISiloBuilder builder, Action<StoreOptions> configure)
        {
            return builder.ConfigureServices(services => services.AddMartenGrainDirectory(GrainDirectoryAttribute.DEFAULT_GRAIN_DIRECTORY, configure));
        }
    }
}
