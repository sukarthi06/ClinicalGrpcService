using System.Security.Cryptography;
using System.Text;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Options;

namespace ClinicalGrpcService.Grpc.Security;

/// <summary>Rejects every gRPC call that does not carry the shared secret.</summary>
public sealed class GrpcSecretServerInterceptor(
    IOptions<GrpcAuthOptions> options,
    ILogger<GrpcSecretServerInterceptor> logger) : Interceptor
{
    private const string HeaderName = "x-grpc-secret";

    public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
    {
        EnsureAuthorized(context);
        return continuation(request, context);
    }

    // No streaming RPCs today. Checked anyway, so a new one is never left open.
    public override Task<TResponse> ClientStreamingServerHandler<TRequest, TResponse>(
        IAsyncStreamReader<TRequest> requestStream, ServerCallContext context,
        ClientStreamingServerMethod<TRequest, TResponse> continuation)
    {
        EnsureAuthorized(context);
        return continuation(requestStream, context);
    }

    public override Task ServerStreamingServerHandler<TRequest, TResponse>(
        TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context,
        ServerStreamingServerMethod<TRequest, TResponse> continuation)
    {
        EnsureAuthorized(context);
        return continuation(request, responseStream, context);
    }

    public override Task DuplexStreamingServerHandler<TRequest, TResponse>(
        IAsyncStreamReader<TRequest> requestStream, IServerStreamWriter<TResponse> responseStream,
        ServerCallContext context, DuplexStreamingServerMethod<TRequest, TResponse> continuation)
    {
        EnsureAuthorized(context);
        return continuation(requestStream, responseStream, context);
    }

    private void EnsureAuthorized(ServerCallContext context)
    {
        var provided = context.RequestHeaders.GetValue(HeaderName);

        if (Matches(provided, options.Value.Secret) || Matches(provided, options.Value.NextSecret))
            return;

        logger.LogWarning("Rejected gRPC call without a valid secret: {Method}", context.Method);
        throw new RpcException(new Status(StatusCode.Unauthenticated, "Unauthenticated."));
    }

    private static bool Matches(string? provided, string? expected) =>
        !string.IsNullOrEmpty(provided) && !string.IsNullOrEmpty(expected) &&
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(provided), Encoding.UTF8.GetBytes(expected));
}