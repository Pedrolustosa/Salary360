using Salary360.Domain.Common;
using Salary360.Domain.Entities;
using Salary360.Domain.Enums;

namespace Salary360.UnitTests.Domain;

public sealed class FinancingPlanTests
{
    [Fact]
    public void Contract_WithoutProposals_ThrowsProposalRequired()
    {
        var plan = CreatePlan();
        var exception = Assert.Throws<DomainException>(() =>
            plan.Contract(Guid.NewGuid(), 2024, 1, DateTime.UtcNow));
        Assert.Equal("proposal_required", exception.Code);
    }

    [Fact]
    public void AddProposal_WhenContracted_ThrowsPlanContracted()
    {
        var plan = CreatePlan();
        var proposal = plan.AddProposal(
            "Bank A", AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m, null, [], DateTime.UtcNow);
        plan.Contract(proposal.Id, 2024, 1, DateTime.UtcNow);

        var exception = Assert.Throws<DomainException>(() =>
            plan.AddProposal(
                "Bank B", AmortizationSystem.Sac, RateKind.Monthly, 1.1m, 0m, 0m, null, [], DateTime.UtcNow));
        Assert.Equal("plan_contracted", exception.Code);
    }

    [Fact]
    public void Update_WhenContracted_AllowsNameAndNotesOnly()
    {
        var plan = CreatePlan();
        var proposal = plan.AddProposal(
            "Bank A", AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m, null, [], DateTime.UtcNow);
        plan.Contract(proposal.Id, 2024, 1, DateTime.UtcNow);

        plan.Update("Renamed", FinancedAssetType.Vehicle, 1m, 0m, 12, null, "notes", DateTime.UtcNow);
        Assert.Equal("Renamed", plan.Name);
        Assert.Equal("notes", plan.Notes);
        Assert.Equal(FinancedAssetType.Property, plan.AssetType);
        Assert.Equal(100000m, plan.AssetValue);
    }

    [Fact]
    public void DuplicateInstitution_IsRejected()
    {
        var plan = CreatePlan();
        plan.AddProposal("Bank A", AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m, null, [], DateTime.UtcNow);
        var exception = Assert.Throws<DomainException>(() =>
            plan.AddProposal("bank a", AmortizationSystem.Sac, RateKind.Monthly, 1.2m, 0m, 0m, null, [], DateTime.UtcNow));
        Assert.Equal("duplicate_institution", exception.Code);
    }

    [Fact]
    public void CancelContract_ClearsExtrasAndReturnsToPlanning()
    {
        var plan = CreatePlan();
        var proposal = plan.AddProposal(
            "Bank A", AmortizationSystem.Price, RateKind.Monthly, 1m, 0m, 0m, null, [], DateTime.UtcNow);
        plan.Contract(proposal.Id, 2024, 1, DateTime.UtcNow);
        plan.AddExtraPayment(2024, 1, 100m, ExtraAmortizationEffect.ReduceTerm, DateTime.UtcNow);

        plan.CancelContract(DateTime.UtcNow);
        Assert.Equal(FinancingPlanStatus.Planning, plan.Status);
        Assert.Empty(plan.ExtraPayments);
        Assert.Null(plan.ContractedProposalId);
    }

    [Fact]
    public void AddExtraPayment_WhenPlanning_ThrowsNotContracted()
    {
        var plan = CreatePlan();
        var exception = Assert.Throws<DomainException>(() =>
            plan.AddExtraPayment(2024, 1, 100m, ExtraAmortizationEffect.ReduceTerm, DateTime.UtcNow));
        Assert.Equal("plan_not_contracted", exception.Code);
    }

    private static FinancingPlan CreatePlan()
        => new(
            Guid.NewGuid(),
            "Home",
            FinancedAssetType.Property,
            100000m,
            20000m,
            120,
            null,
            null,
            DateTime.UtcNow);
}
