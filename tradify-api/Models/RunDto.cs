namespace tradify_api.Models;

public record RunDto(string Id, string Strategy, string Result, int Trades, string Status, string Duration);
