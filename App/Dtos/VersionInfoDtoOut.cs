
namespace App.Dtos;

public record VersionInfoDtoOut
{
    public required string EnvironmentName { get; init; }
    public required string Commit { get; init; }
    public required string Tag { get; init; }
    public required DateTime Timestamp { get; init; }
}