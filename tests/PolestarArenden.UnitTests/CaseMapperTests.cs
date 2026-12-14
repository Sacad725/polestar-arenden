using PolestarArenden.Application.Cases;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-1.5 Se beslut och motivering
public class CaseMapperTests
{
    [Fact]
    public void Beslutet_och_handlaggarens_namn_foljer_med_till_verkstaden()
    {
        var now = new DateTime(2026, 12, 14, 14, 0, 0, DateTimeKind.Utc);
        var claim = ClaimCase.Submit(1, 1, "TESTVIN0000000099", "Modell 2", new DateOnly(2022, 5, 10),
            45000, "Fel", 8500, ClaimType.Warranty, false, now.AddHours(-3));
        claim.Assign(3, now.AddHours(-2));
        claim.Decide(3, DecisionOutcome.Rejected, null, "Täcks inte.", now);
        claim.Decision!.DecidedBy = new User { Id = 3, Name = "Aisha Hassan" };

        var dto = CaseMapper.ToDto(claim);

        Assert.Equal("Rejected", dto.Decision!.Outcome);
        Assert.Equal("Täcks inte.", dto.Decision.Motivation);
        Assert.Equal("Aisha Hassan", dto.Decision.DecidedByName);
        Assert.Equal(now, dto.Decision.DecidedAt);
        Assert.Equal("Rejected", CaseMapper.ToListItem(claim).DecisionOutcome);
    }
}
