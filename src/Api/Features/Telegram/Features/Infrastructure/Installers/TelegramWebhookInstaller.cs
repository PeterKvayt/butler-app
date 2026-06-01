using Api.Features.Telegram.Features.Infrastructure.Options;
using Api.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace Api.Features.Telegram.Features.Infrastructure.Installers;

internal sealed class TelegramWebhookInstaller : IHostedService
{
	private readonly TelegramOptions _telegramOptions;
	private readonly AppOptions _appOptions;
	private readonly ITelegramBotClient _telegramBotClient;
	private readonly ILogger<TelegramWebhookInstaller> _logger;

	public TelegramWebhookInstaller(
		IOptions<TelegramOptions> telegramOptions,
		IOptions<AppOptions> appOptions,
		ITelegramBotClient telegramBotClient,
		ILogger<TelegramWebhookInstaller> logger)
	{
		_telegramOptions = telegramOptions.Value;
		_appOptions = appOptions.Value;
		_telegramBotClient = telegramBotClient;
		_logger = logger;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		var webhookUrl = $"{_appOptions.BaseUrl}/{UpdateHandler.Endpoint.Segment}";

		await _telegramBotClient.SetWebhook(webhookUrl,
			allowedUpdates: [UpdateType.Message],
			dropPendingUpdates: false,
			secretToken: _telegramOptions.WebhookSecret
		);

		_logger.LogTelegramWebhookConfigured(webhookUrl);
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		return Task.CompletedTask;
	}
}

internal static partial class TelegramWebhookInstallerLoggerExtensions 
{
	[LoggerMessage(
		EventId = 2,
		EventName = "TelegramWebhookConfigured",
		Level = LogLevel.Information,
		Message = "Telegram webhook configured on {Url}"
	)]
	public static partial void LogTelegramWebhookConfigured(this ILogger<TelegramWebhookInstaller> logger, string url);
}
