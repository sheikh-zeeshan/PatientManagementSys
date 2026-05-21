namespace PatientManagement.Application.DTOs;

public record PatientDto(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    DateTime DateOfBirth,
    string MedicalRecordNumber,
    string? PhoneNumber,
    string? Email,
    string? Address,
    DateTime CreatedAt
);
