using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;
using Api.Features.Telegram.Features.Command.Extensions;
using Api.Features.Telegram.Features.Commands.Constants;
using Microsoft.Extensions.ML;

namespace Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices;

internal static class Composition
{
    internal static string MlModelPath = Path.Combine(
            Environment.CurrentDirectory,
            "Features", 
            "Telegram", 
            "Features", 
            "Command", 
            "Commands",
            "SnapshotUtilityServices",
            "Services",
            "ImageClassification",
            "image-classifier-model--2026-04-21T11-51-08.onnx.zip"
        );

    internal static IServiceCollection AddSnapshotUtilityServicesTelegramCommand(this IServiceCollection services)
    {
        services
            .AddCommand<SnapshotUtilityServicesTelegramCommand, SnapshotUtilityServicesTelegramCommandArgsBuilder, SnapshotUtilityServicesTelegramCommandArgsDestroyer>(CommandNames.SnapshotUtilityServices);

        services.AddPredictionEnginePool<ImageData, ImagePrediction>().FromFile(MlModelPath);

        services.AddScoped<IImageClassificationService, ImageClassificationService>();

        return services;
    }
}
