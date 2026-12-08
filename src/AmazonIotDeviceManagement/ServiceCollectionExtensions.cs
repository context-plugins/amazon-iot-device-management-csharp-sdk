using System;
using System.Net.Http;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace AmazonIotDeviceManagement;

public static class ServiceCollectionExtensions
{
    public const string HttpClientName = nameof(AmazonIotDeviceManagementClient);

    extension(IServiceCollection services)
    {
        public IHttpClientBuilder AddAmazonIotDeviceManagementClient(Action<AmazonIotDeviceManagementClientOptions>? configure = null)
        {
            var httpClientBuilder = services.AddHttpClient(HttpClientName)
                .ConfigureHttpClient(static httpClient => httpClient.Timeout = Timeout.InfiniteTimeSpan)
                .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
            services.TryAddSingleton(sp =>
            {
                var options = new AmazonIotDeviceManagementClientOptions
                {
                    TimeProvider = sp.GetService<TimeProvider>() ?? TimeProvider.System,
                };
                configure?.Invoke(options);
                options.Logging =
                    options.Logging with
                    {
                        LoggerFactory = options.Logging.LoggerFactory ?? sp.GetService<ILoggerFactory>()
                    };
                var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName);
                return new AmazonIotDeviceManagementClient(httpClient, options);
            });
            return httpClientBuilder;
        }
    }
}
