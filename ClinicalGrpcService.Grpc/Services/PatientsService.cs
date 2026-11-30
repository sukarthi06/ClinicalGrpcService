namespace ClinicalGrpcService.Grpc.Services;

public class PatientsService(
    IPatientService patientService,
    RecordingPatientMapper mapper) : Patients.PatientsBase
{
    public override async Task<GetPatientsByRecordingIdsResponse> GetPatientsByRecordingIds(
        GetPatientsByRecordingIdsRequest request, ServerCallContext context)
    {
        var recordingIds = request.RecordingIds.Select(id => mapper.MapRecordingId(id)).ToList();
        var patients = await patientService.GetByRecordingIdsAsync(recordingIds, context.CancellationToken);

        var response = new GetPatientsByRecordingIdsResponse();
        response.Patients.AddRange(patients.Select(p => mapper.ToDto(p)));
        return response;
    }
}