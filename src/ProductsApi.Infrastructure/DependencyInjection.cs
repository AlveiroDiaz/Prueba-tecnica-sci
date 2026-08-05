using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using ProductsApi.Application.Interfaces;
using ProductsApi.Domain.Interfaces;
using ProductsApi.Infrastructure.ExternalServices;
using ProductsApi.Infrastructure.Options;
using ProductsApi.Infrastructure.Persistence;
using ProductsApi.Infrastructure.Repositories;

namespace ProductsApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDapperContext, DapperContext>();
        services.AddScoped<IProductRepository, ProductRepository>();

        services.Configure<ExchangeRateApiOptions>(configuration.GetSection(ExchangeRateApiOptions.SectionName));

        services.AddHttpClient<ICurrencyExchangeService, ExchangeRateService>((sp, client) =>
            {
                var options = configuration.GetSection(ExchangeRateApiOptions.SectionName).Get<ExchangeRateApiOptions>()
                    ?? new ExchangeRateApiOptions();

                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            })
            .AddPolicyHandler(GetRetryPolicy());

        return services;
    }

    /// <summary>Retries transient HTTP failures 3 times with exponential backoff.</summary>
    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() =>
        HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));
}
