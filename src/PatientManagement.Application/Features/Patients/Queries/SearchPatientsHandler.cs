using MediatR;
using PatientManagement.Application.DTOs;
using PatientManagement.Domain.Repositories;

namespace PatientManagement.Application.Features.Patients.Queries;

public class SearchPatientsHandler : IRequestHandler<SearchPatientsQuery, IEnumerable<PatientDto>>
{
    private readonly IPatientRepository _patientRepository;

    public SearchPatientsHandler(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<IEnumerable<PatientDto>> Handle(
        SearchPatientsQuery request,
        CancellationToken cancellationToken)
    {
        var patients = await _patientRepository.SearchAsync(
            request.Name,
            request.DateOfBirth,
            request.Mrn,
            request.Phone,
            cancellationToken);

        return patients.Select(p => new PatientDto(
            p.Id,
            p.FirstName,
            p.LastName,
            p.FullName,
            p.DateOfBirth,
            p.MedicalRecordNumber,
            p.PhoneNumber,
            p.Email,
            p.Address,
            p.CreatedAt));
    }
}
