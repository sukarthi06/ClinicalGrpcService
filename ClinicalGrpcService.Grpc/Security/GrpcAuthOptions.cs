namespace ClinicalGrpcService.Grpc.Security;

public sealed class GrpcAuthOptions
{
    public const string SectionName = "GrpcAuth";

    public string Secret { get; init; } = string.Empty;

    // Set only while rotating: callers may send either value
    public string? NextSecret { get; init; }
}