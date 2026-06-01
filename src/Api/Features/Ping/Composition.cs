namespace Api.Features.Ping;

internal static class Composition
{
	internal static WebApplicationBuilder AddPing(this WebApplicationBuilder builder)
	{
		builder.Services.AddSingleton<Endpoint>();

		return builder;
	}

    internal static WebApplication UsePing(this WebApplication app)
    {
		var endpoint = app.Services.GetRequiredService<Endpoint>();
		app.MapGet(Endpoint.Segment, endpoint.Handle);

		return app;
    }
}