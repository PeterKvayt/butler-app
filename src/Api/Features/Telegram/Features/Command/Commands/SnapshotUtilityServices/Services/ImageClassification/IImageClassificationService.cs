using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification;

internal interface IImageClassificationService
{
    public ClassificationResult Classify(string absoluteLocalPath);
}