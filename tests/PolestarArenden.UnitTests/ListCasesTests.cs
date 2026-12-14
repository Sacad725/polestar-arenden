using PolestarArenden.Application.Cases;
using PolestarArenden.Application.Common;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-1.2 Se mina ärenden och MB-1
public class ListCasesTests
{
    private readonly FakeCaseRepository _repo = new();
    private readonly CaseService _service;

    public ListCasesTests()
    {
        _service = new CaseService(_repo, new FakeClock(DateTime.UtcNow));
        _repo.Cases.Add(new ClaimCase { Id = 1, CaseNumber = "A-1001", WorkshopId = 1, SubmittedAt = DateTime.UtcNow.AddDays(-2) });
        _repo.Cases.Add(new ClaimCase { Id = 2, CaseNumber = "A-1002", WorkshopId = 2, SubmittedAt = DateTime.UtcNow.AddDays(-1) });
        _repo.Cases.Add(new ClaimCase { Id = 3, CaseNumber = "A-1003", WorkshopId = 1, SubmittedAt = DateTime.UtcNow });
    }

    [Fact]
    public async Task Verkstad_ser_bara_egna_arenden_nyast_forst()
    {
        var list = await _service.ListAsync(new CurrentUser(1, Role.Workshop, 1));

        Assert.Equal(["A-1003", "A-1001"], list.Select(c => c.CaseNumber));
    }

    [Fact]
    public async Task Handlaggare_ser_alla_arenden()
    {
        var list = await _service.ListAsync(new CurrentUser(3, Role.Handler, null));

        Assert.Equal(3, list.Count);
    }
}
