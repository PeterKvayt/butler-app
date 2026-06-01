using Api.Features.Telegram.Features.Command.Providers.TelegramCommandInfo;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Api.Features.Telegram.Features.Infrastructure.Installers;

internal sealed class TelegramCommandsInstaller : IHostedService
{
	private readonly ITelegramCommandInfoProvider _telegramCommandInfoProvider;
	private readonly ITelegramBotClient _telegramBotClient;
	private readonly ILogger<TelegramCommandsInstaller> _logger;

	public TelegramCommandsInstaller(
		ITelegramCommandInfoProvider telegramCommandInfoProvider,
		ITelegramBotClient telegramBotClient,
		ILogger<TelegramCommandsInstaller> logger)
	{
		_telegramCommandInfoProvider = telegramCommandInfoProvider;
		_telegramBotClient = telegramBotClient;
		_logger = logger;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		var botCommands = _telegramCommandInfoProvider.CommandInfos.Select(e => new BotCommand(e.Name, e.Description));
		// docs: https://core.telegram.org/bots/api#setmycommands
		await _telegramBotClient.SetMyCommands(botCommands);
		
		foreach (var botCommand in botCommands)
		{
			_logger.LogInformation("Telegram bot command {CommandName} has been registered", botCommand.Command);
		}
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		return Task.CompletedTask;
	}
}
