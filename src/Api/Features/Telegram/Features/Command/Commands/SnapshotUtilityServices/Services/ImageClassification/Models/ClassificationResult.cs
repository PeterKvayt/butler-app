using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Enums;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;

internal sealed record ClassificationResult
{
    public required ImageCategory Category { get; init; }
    public required double Accuracy { get; init; }
}
