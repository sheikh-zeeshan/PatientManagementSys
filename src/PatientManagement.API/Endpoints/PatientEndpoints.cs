using MediatR;
using PatientManagement.Application.Features.Patients.Queries;

namespace PatientManagement.API.Endpoints;

public static class PatientEndpoints
{
    public static void MapPatientEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/patients")
            .WithTags("Patients");

        group.MapGet("/search", async (
            string? name,
            DateTime? dateOfBirth,
            string? mrn,
            string? phone,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            // Require at least one search parameter
            if (string.IsNullOrWhiteSpace(name)
                && !dateOfBirth.HasValue
                && string.IsNullOrWhiteSpace(mrn)
                && string.IsNullOrWhiteSpace(phone))
            {
                return Results.BadRequest(new
                {
                    error = "At least one search parameter is required: name, dateOfBirth, mrn, or phone."
                });
            }

            var query = new SearchPatientsQuery(name, dateOfBirth, mrn, phone);
            var result = await mediator.Send(query, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("SearchPatients")
        .WithSummary("Search patients")
        .WithDescription(
            "Search patient records by any combination of: " +
            "name (first or last, partial match), " +
            "dateOfBirth (exact), " +
            "mrn (Medical Record Number, exact), " +
            "phone (partial match).")
        .WithOpenApi();
    }
}
