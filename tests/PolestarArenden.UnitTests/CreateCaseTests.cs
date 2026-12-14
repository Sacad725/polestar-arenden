using PolestarArenden.Application.Cases;
using PolestarArenden.Application.Common;
using PolestarArenden.Domain.Entities;
using PolestarArenden.Domain.Exceptions;

namespace PolestarArenden.UnitTests;

// US-1.1 Skapa ärende
public class CreateCaseTests
{
    private static readonly DateTime Now = new(2026, 12, 14, 9, 0, 0, DateTimeKind.Utc);
    private readonly CurrentUser _johan = new(1, Role.Workshop, 1);

    private static CreateCaseRequest ValidRequest() => new()
    {
        Vin = "TESTVIN0000000099",
        CarModel = "Modell 2",
        FirstRegistrationDate = new DateOnly(2022, 5, 10),
        MileageKm = 45000,
        FaultDescription = "Laddluckan öppnas inte.",
        EstimatedCost = 8500,
        ProposedType = ClaimType.Warranty,
    };

    [Fact]
    public void Nytt_arende_far_status_inskickat_och_handelsen_skapat()
    {
        var claim = ClaimCase.Submit(1, 1, "testvin0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, Now);

        Assert.Equal(CaseStatus.Submitted, claim.Status);
        var ev = Assert.Single(claim.Events);
        Assert.Equal(EventType.Created, ev.EventType);
        Assert.Equal(1, ev.UserId);
        Assert.Equal(Now, ev.CreatedAt);
        Assert.Equal("TESTVIN0000000099", claim.Vin);
    }

    [Fact]
    public async Task Arendet_kopplas_till_min_verkstad_och_far_nummer()
    {
        var repo = new FakeCaseRepository();
        var service = new CaseService(repo, new FakeClock(Now));

        var dto = await service.CreateAsync(_johan, ValidRequest());

        Assert.Equal(1, repo.Cases[0].WorkshopId);
        Assert.Equal("A-1001", dto.CaseNumber);
        Assert.Equal("Submitted", dto.Status);
    }

    [Fact]
    public async Task Forsta_registrering_i_framtiden_nekas()
    {
        var service = new CaseService(new FakeCaseRepository(), new FakeClock(Now));
        var request = ValidRequest();
        request.FirstRegistrationDate = new DateOnly(2027, 1, 1);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(_johan, request));
        Assert.Equal("FirstRegistrationDate", ex.Field);
    }

    [Fact]
    public async Task Handlaggare_kan_inte_skapa_arende()
    {
        var repo = new FakeCaseRepository();
        var service = new CaseService(repo, new FakeClock(Now));

        await Assert.ThrowsAsync<ForbiddenException>(() => service.CreateAsync(new CurrentUser(3, Role.Handler, null), ValidRequest()));
        Assert.Empty(repo.Cases);
    }
}
