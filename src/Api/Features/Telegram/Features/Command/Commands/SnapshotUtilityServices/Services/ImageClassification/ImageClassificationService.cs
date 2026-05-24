using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Enums;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;
using Microsoft.Extensions.ML;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification;

internal sealed class ImageClassificationService : IImageClassificationService
{
    private readonly PredictionEnginePool<ImageData, ImagePrediction> _predictionEngine;

    public ImageClassificationService(PredictionEnginePool<ImageData, ImagePrediction> predictionEngine)
    {
        _predictionEngine = predictionEngine;
    }

    public ClassificationResult Classify(string absoluteLocalPath)
    {
        var data = new ImageData
        {
            ImagePath = absoluteLocalPath
        };

        var prediction = _predictionEngine.Predict(data);

        var imageCategory = GetCategory(prediction.PredictedLabelValue);
        var accuracy = GetAccuracy(prediction.Score);

        return new()
        {
            Category = imageCategory,
            Accuracy = accuracy
        };
    }

    private ImageCategory GetCategory(string predictedLabelValue)
    {
        if (!int.TryParse(predictedLabelValue, out var intCategory))
        {
            throw new InvalidOperationException($"Unable to parse PredictedLabelValue: {predictedLabelValue}");
        }

        var category = (ImageCategory)intCategory;

        if (!Enum.IsDefined(category))
        {
            throw new InvalidOperationException($"Unable to parse PredictedLabelValue: {predictedLabelValue}");
        }

        return category;
    }

    private static double GetAccuracy(IReadOnlyCollection<float> scores)
    {
        return Math.Round(scores.OrderDescending().First() * 100, 2);
    }
}
