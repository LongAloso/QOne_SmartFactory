using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddRabbitMqMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly consumerAssembly)
    {
        var section = configuration.GetSection(RabbitMqOptions.SectionName);
        var options = new RabbitMqOptions
        {
            Host = section[nameof(RabbitMqOptions.Host)] ?? "localhost",
            VirtualHost = section[nameof(RabbitMqOptions.VirtualHost)] ?? "/",
            Username = section[nameof(RabbitMqOptions.Username)] ?? "guest",
            Password = section[nameof(RabbitMqOptions.Password)] ?? "guest"
        };

        services.AddMassTransit(registration =>
        {
            registration.AddConsumers(consumerAssembly);
            registration.UsingRabbitMq((context, bus) =>
            {
                bus.Host(options.Host, options.VirtualHost, host =>
                {
                    host.Username(options.Username);
                    host.Password(options.Password);
                });
                bus.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
