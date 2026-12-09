namespace PingPong.Api.Responses;

public record PingResponse(string Message, long ElapsedTime, DateTime RequestDate);
