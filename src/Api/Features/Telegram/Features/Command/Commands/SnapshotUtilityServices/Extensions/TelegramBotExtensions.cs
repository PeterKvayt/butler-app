using Telegram.Bot;
using Telegram.Bot.Types;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Extensions;

internal static class TelegramBotExtensions
{
    public static async Task<TGFile> GetRequiredFileInfoAsync(this ITelegramBotClient telegramBotClient, string fileId)
    {
        var fileInfo = await telegramBotClient.GetFile(fileId);

        return fileInfo ?? throw new InvalidOperationException($"File info is null for fileId {fileId}");
    }

    public static async Task<MemoryStream> DownloadFileAsync(this ITelegramBotClient telegramBotClient, TGFile fileInfo)
    {
        var fileStream = new MemoryStream();

        await telegramBotClient.DownloadFile(fileInfo, fileStream);
        fileStream.Seek(0, SeekOrigin.Begin);

        return fileStream;
    }
}
