using Vixly.Operations.Domain.EmployeeDiscounts;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsEmployeeDiscountDomainTests.cs
//
// PURPOSE:
// Proves employee discounts (owner, 2026-11-05): levels, the grant and its monthly cap.
//
// RESPONSIBILITIES:
// - A level needs a name, a percent above 0 and at most 100, and a cap above 0
// - Nobody gives or changes their own level
// - The cap holds within a month and starts again the next month
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsEmployeeDiscountDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 5, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    [Theory]
    [InlineData("", 10, 100)]
    [InlineData("Staff", 0, 100)]
    [InlineData("Staff", 100.5, 100)]
    [InlineData("Staff", 10.123, 100)]
    [InlineData("Staff", 10, 0)]
    [InlineData("<b>Staff</b>", 10, 100)]
    public void ALevel_RefusesWhatIsNotAName_APercentOrACap(string name, double percent, double cap)
    {
        DomainException refused = Assert.Throws<DomainException>(() => OperationsEmployeeDiscountLevel.Create(Tenant, name, (decimal)percent, (decimal)cap, Now));

        Assert.Equal(OperationsEmployeeDiscountErrors.LevelInvalid.Code, refused.Error.Code);
    }

    [Fact]
    public void ALevel_IsKept_Changed_AndRetired()
    {
        OperationsEmployeeDiscountLevel level = OperationsEmployeeDiscountLevel.Create(Tenant, "  Staff ", 15m, 200m, Now);

        Assert.Equal("Staff", level.Name);
        level.Change("Managers", 25m, 400m, Now);
        Assert.Equal((25m, 400m), (level.Percent, level.MonthlyCap));
        level.Retire(Now);
        Assert.True(level.IsRetired);
    }

    [Fact]
    public void NobodyGivesOrChanges_TheirOwnLevel()
    {
        Guid employee = Guid.NewGuid();

        Assert.Equal(OperationsEmployeeDiscountErrors.OwnLevel.Code,
            Assert.Throws<DomainException>(() => OperationsEmployeeDiscount.Give(Tenant, employee, Guid.NewGuid(), Guid.NewGuid(), employee, Now)).Error.Code);

        OperationsEmployeeDiscount given = OperationsEmployeeDiscount.Give(Tenant, employee, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Now);

        Assert.Equal(OperationsEmployeeDiscountErrors.OwnLevel.Code,
            Assert.Throws<DomainException>(() => given.Change(Guid.NewGuid(), Guid.NewGuid(), employee, Now)).Error.Code);
    }

    [Fact]
    public void TheCap_HoldsWithinTheMonth_AndStartsAgainNextMonth()
    {
        OperationsEmployeeDiscount given = OperationsEmployeeDiscount.Give(Tenant, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Now);
        DateOnly november = new(2026, 11, 5);

        Assert.Equal(60m, given.Use(november, 60m, 100m, Now));
        Assert.Equal(40m, given.Use(november.AddDays(10), 60m, 100m, Now));
        Assert.Equal(0m, given.Left(november.AddDays(20), 100m));
        Assert.Equal(0m, given.Use(november.AddDays(20), 5m, 100m, Now));

        DateOnly december = new(2026, 12, 1);

        Assert.Equal(100m, given.Left(december, 100m));
        Assert.Equal(30m, given.Use(december, 30m, 100m, Now));
        Assert.Equal(30m, given.MonthUsed);
    }

    [Fact]
    public void TheSetting_IsOffUntilTheCompanyTurnsItOn()
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Tenant, Now);

        Assert.False(settings.EmployeeDiscounts);
        settings.ChangeEmployeeDiscounts(true, Now);
        Assert.True(settings.EmployeeDiscounts);
    }
}
