using Api.Features.Ping;
using Api.Features.Telegram;
using Api.Infrastructure.Cache;
using Api.Infrastructure.FileSystem;
using Api.Infrastructure.Logging;
using Api.Infrastructure.Options;
using System.Text.Json;

namespace Api.Infrastructure;

internal static class Statup 
{
    internal static WebApplicationBuilder ConfigureApp(this WebApplicationBuilder builder)
    {
        builder
            .AddLogging()
			.AddPing()
			.AddTelegram()
            .AddCache()
            .AddLFileSystem();

        builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));

        AppContext.SetSwitch("Microsoft.AspNetCore.Authentication.SuppressAutoDefaultScheme", true);
        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();

        builder.Services
            .AddHttpContextAccessor()
            .AddSingleton(new JsonSerializerOptions(JsonSerializerDefaults.Web));

        return builder;
    }

    internal static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app
            .UsePing()
            .UseTelegram();

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}