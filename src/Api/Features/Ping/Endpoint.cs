namespace Api.Features.Ping;

internal sealed class Endpoint
{
	private readonly ILogger<Endpoint> _logger;

	public const string Segment = "/ping";

	public Endpoint(ILogger<Endpoint> logger)
	{
		_logger = logger;
	}

	public IResult Handle()
    {
		_logger.LogPing();

        return Results.Ok("Pong");
    }
}

internal static partial class EndpointLoggerExtensions
{
	[LoggerMessage(
		EventId = 3,
		EventName = "PingTriggered",
		Level = LogLevel.Information,
		Message = "Ping triggered"
	)]
	public static partial void LogPing(this ILogger<Endpoint> logger);
}