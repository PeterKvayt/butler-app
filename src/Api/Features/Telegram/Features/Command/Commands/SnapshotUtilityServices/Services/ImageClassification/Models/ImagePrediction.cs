using Microsoft.ML.Data;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;

public class ImagePrediction : ImageData
{
    public float[] Score;

    [ColumnName("PredictedLabelValue")]
    public string PredictedLabelValue;
}
