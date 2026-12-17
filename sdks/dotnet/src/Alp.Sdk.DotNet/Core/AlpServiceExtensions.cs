using Microsoft.Extensions.DependencyInjection;

namespace Alp.Sdk.DotNet.Core;

public static class AlpServiceExtensions
{
    public static IServiceCollection AddAlp(this IServiceCollection services, Action<AlpOptions> configure)
    {
        var options = new AlpOptions();
        configure(options);
        services.AddSingleton(options);
        services.AddSingleton<IAlpAuditClient>(sp => new AlpClient(options));
        return services;
    }
}