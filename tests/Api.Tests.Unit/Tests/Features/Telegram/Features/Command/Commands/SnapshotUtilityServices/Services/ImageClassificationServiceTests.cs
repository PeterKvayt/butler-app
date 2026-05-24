using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Enums;
using Api.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services.ImageClassification.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;

namespace Api.Tests.Unit.Tests.Features.Telegram.Features.Command.Commands.SnapshotUtilityServices.Services;

public sealed class ImageClassificationServiceTestsFixture 
{
    internal ImageClassificationService ImageClassificationService { get; }

    public ImageClassificationServiceTestsFixture()
    {
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddPredictionEnginePool<ImageData, ImagePrediction>().FromFile(Composition.MlModelPath);
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var predictionEnginePool = serviceProvider.GetRequiredService<PredictionEnginePool<ImageData, ImagePrediction>>();
        ImageClassificationService = new(predictionEnginePool);
    }
}

public sealed class ImageClassificationServiceTests : IClassFixture<ImageClassificationServiceTestsFixture>
{
    private static string _imageFolderPath = Path.Combine(
        Environment.CurrentDirectory,
        "Tests",
        "Features",
        "Telegram",
        "Features",
        "Command",
        "Commands",
        "SnapshotUtilityServices",
        "Services",
        "Resources"
    );

    private readonly ImageClassificationService _imageClassificationService;

    public ImageClassificationServiceTests(ImageClassificationServiceTestsFixture fixture)
    {
        _imageClassificationService = fixture.ImageClassificationService;
    }

    [Theory]
    [InlineData("01 горячая вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("02 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("03 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("05 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("06 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("08 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("09 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("10 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("11 горячая вода.jpg", ImageCategory.HotWaterCounter)]
    [InlineData("01 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("02 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("03 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("05 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("06 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("08 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("09 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("10 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("11 холодная вода.jpg", ImageCategory.ColdWaterCounter)]
    [InlineData("01 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("02 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("03 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("04 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("05 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("06 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("07 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("08 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("09 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("10 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("12 жкх.jpg", ImageCategory.UtilityServicesBill)]
    [InlineData("01 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("02 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("03 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("04 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("05 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("06 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("07 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("08 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("09 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("10 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("12 товарищество.jpg", ImageCategory.CommunityServicesBill)]
    [InlineData("01 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("02 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("03 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("05 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("06 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("08 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("09 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("10 электричество.jpg", ImageCategory.ElectricityCounter)]
    [InlineData("11 электричество.jpg", ImageCategory.ElectricityCounter)]
    public void CorrectImage_HasImageCategory(string imageName, ImageCategory expectedCategory)
    {
        var result = GetClassificationResult(imageName);

        Assert.Equal(expectedCategory, result.Category);
    }

    [Theory]
    [InlineData("01 горячая вода.jpg", 99.35)]
    [InlineData("02 горячая вода.jpg", 99.82)]
    [InlineData("03 горячая вода.jpg", 99.63)]
    [InlineData("05 горячая вода.jpg", 99.48)]
    [InlineData("06 горячая вода.jpg", 98.9)]
    [InlineData("08 горячая вода.jpg", 99.46)]
    [InlineData("09 горячая вода.jpg", 98.78)]
    [InlineData("10 горячая вода.jpg", 99.43)]
    [InlineData("11 горячая вода.jpg", 97.06)]
    [InlineData("01 холодная вода.jpg", 98.75)]
    [InlineData("02 холодная вода.jpg", 99.49)]
    [InlineData("03 холодная вода.jpg", 97.01)]
    [InlineData("05 холодная вода.jpg", 99.59)]
    [InlineData("06 холодная вода.jpg", 92.27)]
    [InlineData("08 холодная вода.jpg", 98.57)]
    [InlineData("09 холодная вода.jpg", 98.07)]
    [InlineData("10 холодная вода.jpg", 97.33)]
    [InlineData("11 холодная вода.jpg", 97.56)]
    [InlineData("01 жкх.jpg", 99.24)]
    [InlineData("02 жкх.jpg", 99.68)]
    [InlineData("03 жкх.jpg", 98.13)]
    [InlineData("04 жкх.jpg", 99.54)]
    [InlineData("05 жкх.jpg", 99.2)]
    [InlineData("06 жкх.jpg", 98.85)]
    [InlineData("07 жкх.jpg", 98.6)]
    [InlineData("08 жкх.jpg", 97.3)]
    [InlineData("09 жкх.jpg", 97.67)]
    [InlineData("10 жкх.jpg", 99.56)]
    [InlineData("12 жкх.jpg", 98.96)]
    [InlineData("01 товарищество.jpg", 99.32)]
    [InlineData("02 товарищество.jpg", 99.42)]
    [InlineData("03 товарищество.jpg", 99.72)]
    [InlineData("04 товарищество.jpg", 99.35)]
    [InlineData("05 товарищество.jpg", 99.46)]
    [InlineData("06 товарищество.jpg", 99.42)]
    [InlineData("07 товарищество.jpg", 99.56)]
    [InlineData("08 товарищество.jpg", 98.23)]
    [InlineData("09 товарищество.jpg", 99.32)]
    [InlineData("10 товарищество.jpg", 95.35)]
    [InlineData("12 товарищество.jpg", 99.33)]
    [InlineData("01 электричество.jpg", 99.66)]
    [InlineData("02 электричество.jpg", 99.87)]
    [InlineData("03 электричество.jpg", 99.78)]
    [InlineData("05 электричество.jpg", 97.46)]
    [InlineData("06 электричество.jpg", 99.78)]
    [InlineData("08 электричество.jpg", 99.34)]
    [InlineData("09 электричество.jpg", 99.94)]
    [InlineData("10 электричество.jpg", 99.18)]
    [InlineData("11 электричество.jpg", 99.47)]
    public void CorrectImage_HasAccuracy(string imageName, double expectedAccuracy)
    {
        var result = GetClassificationResult(imageName);

        Assert.True(expectedAccuracy <= result.Accuracy);
    }

    [Fact]
    public void CorrectImage_HasSameResultForTheSameImage()
    {
        var imageName = "11 горячая вода.jpg";
        var expectedCategory = ImageCategory.HotWaterCounter;
        var expectedAccuracy = 97.06;
        var repeatsCount = 10;

        for (int i = 0; i < repeatsCount; i++)
        {
            var result = GetClassificationResult(imageName);

            Assert.Equal(expectedAccuracy, result.Accuracy);
            Assert.Equal(expectedCategory, result.Category);
        }
    }

    private ClassificationResult GetClassificationResult(string imageName)
    {
        var pathToImage = Path.Combine(_imageFolderPath, imageName);
        var result = _imageClassificationService.Classify(pathToImage);
        return result;
    }
}
