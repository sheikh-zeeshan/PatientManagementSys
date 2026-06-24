using MediatR;
using PatientManagement.Application.DTOs;

namespace PatientManagement.Application.Features.Patients.Queries;

/// <summary>
/// Query to search patients by any combination of name, date of birth, MRN, or phone.
/// </summary>
public record SearchPatientsQuery(
    string? Name,
    DateTime? DateOfBirth,
    string? Mrn,
    string? Phone
) : IRequest<IEnumerable<PatientDto>>;
