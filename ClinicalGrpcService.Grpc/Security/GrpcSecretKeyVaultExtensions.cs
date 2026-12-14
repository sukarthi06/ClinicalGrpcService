using Azure;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace ClinicalGrpcService.Grpc.Security;

public static class GrpcSecretKeyVaultExtensions
{
    // Reads only the gRPC secrets, not everything in the vault
    public static IHostApplicationBuilder AddGrpcSecretFromKeyVault(this IHostApplicationBuilder builder)
    {
        var vaultUri = builder.Configuration["KeyVault:Uri"]
            ?? throw new InvalidOperationException("KeyVault:Uri is not configured.");

        var client = new SecretClient(new Uri(vaultUri), new DefaultAzureCredential());

        var values = new Dictionary<string, string?>
        {
            ["GrpcAuth:Secret"] = client.GetSecret("GrpcAuth--Secret").Value.Value
        };

        // NextSecret exists only during a rotation
        try
        {
            values["GrpcAuth:NextSecret"] = client.GetSecret("GrpcAuth--NextSecret").Value.Value;
        }
        catch (RequestFailedException ex) when (ex.Status is 403 or 404)
        {
            // Not rotating: the secret doesn't exist, or there is no role on it yet
        }

        builder.Configuration.AddInMemoryCollection(values);

        builder.Services.AddOptions<GrpcAuthOptions>()
            .Bind(builder.Configuration.GetSection(GrpcAuthOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Secret),
                "GrpcAuth:Secret is missing (Key Vault secret GrpcAuth--Secret).")
            .ValidateOnStart();

        return builder;
    }
}