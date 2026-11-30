namespace ClinicalGrpcService.Infra.Models;

public sealed record RecordingPatient(
    RecordingId RecordingId,
    string Name,
    string Mrn,
    string? Phone,
    string? Email);