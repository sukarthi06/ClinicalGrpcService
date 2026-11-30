namespace ClinicalGrpcService.Grpc.Mappers;

[Mapper]
public partial class RecordingPatientMapper : MapperBase
{
    [MapProperty(nameof(RecordingPatient.Phone), nameof(RecordingPatientDto.Phone), Use = nameof(MapOptionalText))]
    [MapProperty(nameof(RecordingPatient.Email), nameof(RecordingPatientDto.Email), Use = nameof(MapOptionalText))]
    public partial RecordingPatientDto ToDto(RecordingPatient patient);

    public RecordingId MapRecordingId(string id) => RecordingId.Of(ParseGuid(id));
    private string MapRecordingId(RecordingId id) => id.Value.ToString();

    // Protobuf strings cannot be null: send "" for a missing phone or email.
    private static string MapOptionalText(string? value) => value ?? string.Empty;
}