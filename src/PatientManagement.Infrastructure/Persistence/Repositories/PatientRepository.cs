using Microsoft.EntityFrameworkCore;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Repositories;

namespace PatientManagement.Infrastructure.Persistence.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _context;

    public PatientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Patient>> SearchAsync(
        string? name,
        DateTime? dateOfBirth,
        string? mrn,
        string? phone,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Patients.AsQueryable();

        // SQLite LIKE is case-insensitive for ASCII — Contains maps to LIKE '%...%'
        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(p =>
                p.FirstName.Contains(name) ||
                p.LastName.Contains(name));
        }

        if (dateOfBirth.HasValue)
        {
            var dob = dateOfBirth.Value.Date;
            query = query.Where(p => p.DateOfBirth == dob);
        }

        if (!string.IsNullOrWhiteSpace(mrn))
        {
            query = query.Where(p => p.MedicalRecordNumber == mrn);
        }

        if (!string.IsNullOrWhiteSpace(phone))
        {
            query = query.Where(p => p.PhoneNumber != null && p.PhoneNumber.Contains(phone));
        }

        return await query
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync(cancellationToken);
    }
}
