namespace ClinicalGrpcService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAppService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IPhysicianNoteRecordingService, PhysicianNoteRecordingService>();
        services.AddScoped<IPatientService, PatientService>();
        return services;
    }
}
