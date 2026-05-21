using FluentAssertions;
using Moq;
using PatientManagement.Application.Features.Patients.Queries;
using PatientManagement.Domain.Entities;
using PatientManagement.Domain.Repositories;

namespace PatientManagement.Application.Tests.Features.Patients;

public class SearchPatientsHandlerTests
{
    private readonly Mock<IPatientRepository> _repoMock;
    private readonly SearchPatientsHandler _handler;

    // ── shared fixture data ────────────────────────────────────────────────────
    private static readonly Patient JohnSmith = new()
    {
        Id                  = 1,
        FirstName           = "John",
        LastName            = "Smith",
        DateOfBirth         = new DateTime(1985, 3, 15),
        MedicalRecordNumber = "MRN-001",
        PhoneNumber         = "555-0101",
        Email               = "john.smith@email.com",
        Address             = "123 Main St",
        CreatedAt           = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    private static readonly Patient JaneDoe = new()
    {
        Id                  = 2,
        FirstName           = "Jane",
        LastName            = "Doe",
        DateOfBirth         = new DateTime(1990, 7, 22),
        MedicalRecordNumber = "MRN-002",
        PhoneNumber         = "555-0202",
        Email               = "jane.doe@email.com",
        Address             = "456 Oak Ave",
        CreatedAt           = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc)
    };

    public SearchPatientsHandlerTests()
    {
        _repoMock = new Mock<IPatientRepository>();
        _handler  = new SearchPatientsHandler(_repoMock.Object);
    }

    // ── happy path ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_ByName_ReturnsMappedDtos()
    {
        // Arrange
        _repoMock
            .Setup(r => r.SearchAsync("John", null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith });

        // Act
        var result = await _handler.Handle(
            new SearchPatientsQuery("John", null, null, null), CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().FirstName.Should().Be("John");
        result.First().LastName.Should().Be("Smith");
    }

    [Fact]
    public async Task Handle_ByMrn_ReturnsSinglePatient()
    {
        _repoMock
            .Setup(r => r.SearchAsync(null, null, "MRN-002", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JaneDoe });

        var result = await _handler.Handle(
            new SearchPatientsQuery(null, null, "MRN-002", null), CancellationToken.None);

        result.Should().HaveCount(1);
        result.First().MedicalRecordNumber.Should().Be("MRN-002");
    }

    [Fact]
    public async Task Handle_ByDateOfBirth_ReturnsMatchingPatients()
    {
        var dob = new DateTime(1985, 3, 15);

        _repoMock
            .Setup(r => r.SearchAsync(null, dob, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith });

        var result = await _handler.Handle(
            new SearchPatientsQuery(null, dob, null, null), CancellationToken.None);

        result.Should().HaveCount(1);
        result.First().DateOfBirth.Should().Be(dob);
    }

    [Fact]
    public async Task Handle_ByPhone_ReturnsMatchingPatients()
    {
        _repoMock
            .Setup(r => r.SearchAsync(null, null, null, "555-01", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith });

        var result = await _handler.Handle(
            new SearchPatientsQuery(null, null, null, "555-01"), CancellationToken.None);

        result.Should().HaveCount(1);
        result.First().PhoneNumber.Should().Be("555-0101");
    }

    [Fact]
    public async Task Handle_MultipleResults_ReturnsAllMappedDtos()
    {
        _repoMock
            .Setup(r => r.SearchAsync("J", null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith, JaneDoe });

        var result = await _handler.Handle(
            new SearchPatientsQuery("J", null, null, null), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(p => p.FirstName).Should().Contain(new[] { "John", "Jane" });
    }

    // ── field mapping ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_MapsAllFieldsCorrectly()
    {
        _repoMock
            .Setup(r => r.SearchAsync(null, null, "MRN-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith });

        var result = await _handler.Handle(
            new SearchPatientsQuery(null, null, "MRN-001", null), CancellationToken.None);

        var dto = result.First();
        dto.Id.Should().Be(1);
        dto.FirstName.Should().Be("John");
        dto.LastName.Should().Be("Smith");
        dto.FullName.Should().Be("John Smith");
        dto.DateOfBirth.Should().Be(new DateTime(1985, 3, 15));
        dto.MedicalRecordNumber.Should().Be("MRN-001");
        dto.PhoneNumber.Should().Be("555-0101");
        dto.Email.Should().Be("john.smith@email.com");
        dto.Address.Should().Be("123 Main St");
        dto.CreatedAt.Should().Be(new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public async Task Handle_FullName_IsConcatenationOfFirstAndLastName()
    {
        _repoMock
            .Setup(r => r.SearchAsync(It.IsAny<string?>(), null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JaneDoe });

        var result = await _handler.Handle(
            new SearchPatientsQuery("Jane", null, null, null), CancellationToken.None);

        result.First().FullName.Should().Be("Jane Doe");
    }

    // ── empty / no results ─────────────────────────────────────────────────────

    [Fact]
    public async Task Handle_NoMatchingPatients_ReturnsEmptyCollection()
    {
        _repoMock
            .Setup(r => r.SearchAsync(It.IsAny<string?>(), null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Enumerable.Empty<Patient>());

        var result = await _handler.Handle(
            new SearchPatientsQuery("NonExistent", null, null, null), CancellationToken.None);

        result.Should().BeEmpty();
    }

    // ── repository delegation ──────────────────────────────────────────────────

    [Fact]
    public async Task Handle_PassesAllParametersToRepository()
    {
        var dob = new DateTime(1985, 3, 15);

        _repoMock
            .Setup(r => r.SearchAsync("John", dob, "MRN-001", "555", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { JohnSmith });

        await _handler.Handle(
            new SearchPatientsQuery("John", dob, "MRN-001", "555"), CancellationToken.None);

        // Verify repository was called with exact parameters
        _repoMock.Verify(
            r => r.SearchAsync("John", dob, "MRN-001", "555", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_CancellationToken_IsForwardedToRepository()
    {
        using var cts = new CancellationTokenSource();
        var token = cts.Token;

        _repoMock
            .Setup(r => r.SearchAsync(It.IsAny<string?>(), null, null, null, token))
            .ReturnsAsync(Enumerable.Empty<Patient>());

        await _handler.Handle(new SearchPatientsQuery("test", null, null, null), token);

        _repoMock.Verify(
            r => r.SearchAsync(It.IsAny<string?>(), null, null, null, token),
            Times.Once);
    }
}
