using Api.Features.Telegram.Features.Command.Abstractions;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Arguments;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Extensions;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Enums;
using Api.Features.Telegram.Features.Command.Services.CommandArgument;
using Api.Infrastructure.FileSystem.Abstractions;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices;

internal sealed class SnapshotUtilityServicesTelegramCommandArgsBuilder : ITelegramCommandArgsBuilder
{
    private readonly IImageClassificationService _imageClassificationService;
    private readonly ITelegramBotClient _telegramBotClient;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ICommandArgumentService _commandArgumentService;
    private readonly IFileBufferService _fileBufferService;

    private string? _nextArgMessage;
    private bool _argsFilledIn = false;

    public SnapshotUtilityServicesTelegramCommandArgsBuilder(
        IImageClassificationService imageClassificationService,
        ITelegramBotClient telegramBotClient,
        IWebHostEnvironment webHostEnvironment,
        ICommandArgumentService commandArgumentService,
        IFileBufferService fileSBufferService)
    {
        _imageClassificationService = imageClassificationService;
        _telegramBotClient = telegramBotClient;
        _webHostEnvironment = webHostEnvironment;
        _commandArgumentService = commandArgumentService;
        _fileBufferService = fileSBufferService;
    }

    public async ValueTask AddAgrumentAsync(Message message)
    {
        FillChatArg(message);

        if ("ok".Equals(message.Text, StringComparison.InvariantCultureIgnoreCase))
        {
            _argsFilledIn = true;
            return;
        }

        var fileId = message.GetFileId();
        if (string.IsNullOrWhiteSpace(fileId))
        {
            _nextArgMessage = "Upload photos";
            return;
        }

        var filePath = await GetBufferFilePathAsync(fileId);
        var absoluteFilePath = Path.Combine(_webHostEnvironment.ContentRootPath, "tg", "files", filePath);
        var classificationResult = _imageClassificationService.Classify(absoluteFilePath);

        switch (classificationResult.Category)
        {
            case ImageCategory.HotWaterCounter:
                await UpsertFile<HotWaterCounterImageCommandArg>(filePath);
                break;
            case ImageCategory.ColdWaterCounter:
                await UpsertFile<ColdWaterCounterImageCommandArg>(filePath);
                break;
            case ImageCategory.ElectricityCounter:
                await UpsertFile<ElectricityCounterImageCommandArg>(filePath);
                break;
            case ImageCategory.UtilityServicesBill:
                await UpsertFile<UtilityServicesBillImageCommandArg>(filePath);
                break;
            case ImageCategory.CommunityServicesBill:
                await UpsertFile<CommunityServicesBillImageCommandArg>(filePath);
                break;
            default:
                await _fileBufferService.DeleteFileAsync(filePath);
                throw new NotSupportedException($"{classificationResult.Category} is not supported");
        }

        await _telegramBotClient.SendPhoto(message.Chat.Id, message.GetRequiredFileId(), $"{classificationResult.Category}: {classificationResult.Accuracy}%");
    }

    public Task RequestNextAgrumentAsync()
    {
        if (_nextArgMessage == null)
        {
            return Task.CompletedTask;
        }

        var chatArg = _commandArgumentService.GetRequired<ChatTelegramCommandArg>();
        return _telegramBotClient.SendMessage(chatArg.Id, _nextArgMessage);
    }

    public bool IsArgumentsFilledIn() => _argsFilledIn;

    private void FillChatArg(Message message)
    {
        var chatArg = _commandArgumentService.Get<ChatTelegramCommandArg>();
        if (chatArg == null)
        {
            _commandArgumentService.Set<ChatTelegramCommandArg>(message.Chat.Id);
        }
    }

    private async Task<string> GetBufferFilePathAsync(string fileId)
    {
        var chatArg = _commandArgumentService.GetRequired<ChatTelegramCommandArg>();

        var fileInfo = await _telegramBotClient.GetFile(fileId);

        using var fileStream = new MemoryStream();
        var filePath = fileInfo.FilePath
            ?? throw new InvalidOperationException($"File path is null for fileId {fileId} in chat {chatArg.Id}");
        await _telegramBotClient.DownloadFile(filePath, fileStream);
        fileStream.Seek(0, SeekOrigin.Begin);

        var relativeFilePath = $"{chatArg.Id}/{fileInfo.FileUniqueId}{Path.GetExtension(fileInfo.FilePath)}";
        await _fileBufferService.SaveFileAsync(fileStream, relativeFilePath);

        return relativeFilePath;
    }

    private async ValueTask UpsertFile<T>(T newArg) where T : IPathCommandArg
    {
        var currentFilePath = _commandArgumentService.Get<T>();
        _commandArgumentService.Set(newArg);
        if (currentFilePath != null)
        {
            await _fileBufferService.DeleteFileAsync(currentFilePath.Path);
        }
    }
}