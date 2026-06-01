using Api.Features.Telegram.Features.Infrastructure.Installers;
using Api.Features.Telegram.Features.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Telegram.Bot;

namespace Api.Features.Telegram.Features.Infrastructure;

internal static class Composition
{
    internal static WebApplicationBuilder AddTelegramInfrastructure(this WebApplicationBuilder builder)
    {
		builder.Services.Configure<TelegramOptions>(builder.Configuration.GetSection("Telegram"));

		builder.Services.AddHostedService<TelegramWebhookInstaller>();
		builder.Services.AddHostedService<TelegramCommandsInstaller>();

		builder.Services.AddSingleton<ITelegramBotClient>(factory =>
		{
			var options = factory.GetRequiredService<IOptions<TelegramOptions>>().Value;
			return new TelegramBotClient(options.BotToken);
		});

		return builder;
    }
}