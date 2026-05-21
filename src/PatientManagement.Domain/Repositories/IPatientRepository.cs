using PatientManagement.Domain.Entities;

namespace PatientManagement.Domain.Repositories;

public interface IPatientRepository
{
    Task<IEnumerable<Patient>> SearchAsync(
        string? name,
        DateTime? dateOfBirth,
        string? mrn,
        string? phone,
        CancellationToken cancellationToken = default);
}
