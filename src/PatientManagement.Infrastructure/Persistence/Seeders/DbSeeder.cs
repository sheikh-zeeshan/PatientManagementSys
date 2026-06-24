using PatientManagement.Domain.Entities;

namespace PatientManagement.Infrastructure.Persistence.Seeders;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (context.Patients.Any()) return;

        var patients = new List<Patient>
        {
            new() { FirstName = "John",      LastName = "Smith",    DateOfBirth = new DateTime(1985, 3, 15),  MedicalRecordNumber = "MRN-001", PhoneNumber = "555-0101", Email = "john.smith@email.com",    Address = "123 Main St, New York",         CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Jane",      LastName = "Doe",      DateOfBirth = new DateTime(1990, 7, 22),  MedicalRecordNumber = "MRN-002", PhoneNumber = "555-0102", Email = "jane.doe@email.com",       Address = "456 Oak Ave, Chicago",           CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Michael",   LastName = "Johnson",  DateOfBirth = new DateTime(1978, 11, 8),  MedicalRecordNumber = "MRN-003", PhoneNumber = "555-0103", Email = "m.johnson@email.com",      Address = "789 Pine Rd, Houston",           CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Emily",     LastName = "Williams", DateOfBirth = new DateTime(1995, 1, 30),  MedicalRecordNumber = "MRN-004", PhoneNumber = "555-0104", Email = "emily.w@email.com",        Address = "321 Elm St, Phoenix",            CreatedAt = DateTime.UtcNow },
            new() { FirstName = "David",     LastName = "Brown",    DateOfBirth = new DateTime(1968, 9, 12),  MedicalRecordNumber = "MRN-005", PhoneNumber = "555-0105", Email = "d.brown@email.com",        Address = "654 Maple Dr, Philadelphia",     CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Sarah",     LastName = "Jones",    DateOfBirth = new DateTime(1982, 5, 4),   MedicalRecordNumber = "MRN-006", PhoneNumber = "555-0106", Email = "sarah.j@email.com",        Address = "987 Cedar Ln, San Antonio",      CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Robert",    LastName = "Miller",   DateOfBirth = new DateTime(1973, 12, 19), MedicalRecordNumber = "MRN-007", PhoneNumber = "555-0107", Email = "r.miller@email.com",       Address = "147 Birch Blvd, Dallas",         CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Jennifer",  LastName = "Davis",    DateOfBirth = new DateTime(1988, 8, 27),  MedicalRecordNumber = "MRN-008", PhoneNumber = "555-0108", Email = "j.davis@email.com",        Address = "258 Walnut St, San Jose",        CreatedAt = DateTime.UtcNow },
            new() { FirstName = "William",   LastName = "Garcia",   DateOfBirth = new DateTime(1960, 4, 3),   MedicalRecordNumber = "MRN-009", PhoneNumber = "555-0109", Email = "w.garcia@email.com",       Address = "369 Spruce Ave, Austin",         CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Jessica",   LastName = "Martinez", DateOfBirth = new DateTime(1993, 6, 14),  MedicalRecordNumber = "MRN-010", PhoneNumber = "555-0110", Email = "j.martinez@email.com",     Address = "741 Poplar Dr, Jacksonville",    CreatedAt = DateTime.UtcNow },
            new() { FirstName = "James",     LastName = "Anderson", DateOfBirth = new DateTime(1970, 2, 28),  MedicalRecordNumber = "MRN-011", PhoneNumber = "555-0111", Email = "james.a@email.com",        Address = "852 Ash St, Columbus",           CreatedAt = DateTime.UtcNow },
            new() { FirstName = "Ashley",    LastName = "Taylor",   DateOfBirth = new DateTime(1997, 10, 5),  MedicalRecordNumber = "MRN-012", PhoneNumber = "555-0112", Email = "ashley.t@email.com",       Address = "963 Willow Way, Charlotte",      CreatedAt = DateTime.UtcNow },
        };

        await context.Patients.AddRangeAsync(patients);
        await context.SaveChangesAsync();
    }
}
