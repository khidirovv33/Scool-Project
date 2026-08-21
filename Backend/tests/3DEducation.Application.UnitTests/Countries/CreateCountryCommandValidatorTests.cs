using _3DEducation.Application.Countries.Commands;
using _3DEducation.Application.Countries.Validators;
using _3DEducation.Domain.Entities;
using Xunit;

namespace _3DEducation.Application.UnitTests.Countries;

public class CreateCountryCommandValidatorTests
{
    [Fact]
    public async Task Validate_ValidCommand_IsValid()
    {
        await using var context = TestDbContextFactory.Create();
        var continent = await TestDbContextFactory.SeedContinentAsync(context);

        var validator = new CreateCountryCommandValidator(context);
        var command = new CreateCountryCommand("Tajikistan", "TJ", "Dushanbe", 143100, 9_750_000, "desc", 38.861, 71.276, continent.Id);

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_DuplicateCode_IsInvalid()
    {
        await using var context = TestDbContextFactory.Create();
        var continent = await TestDbContextFactory.SeedContinentAsync(context);

        context.Countries.Add(new Country
        {
            Name = "Tajikistan", Code = "TJ", Capital = "Dushanbe",
            Area = 143100, Population = 9_750_000, Latitude = 38.861, Longitude = 71.276,
            ContinentId = continent.Id, Continent = continent
        });
        await context.SaveChangesAsync();

        var validator = new CreateCountryCommandValidator(context);
        var command = new CreateCountryCommand("Duplicate", "TJ", "SomeCapital", 1000, 1000, null, 0, 0, continent.Id);

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Code");
    }

    [Theory]
    [InlineData(-91, 0)]
    [InlineData(91, 0)]
    [InlineData(0, -181)]
    [InlineData(0, 181)]
    public async Task Validate_OutOfRangeCoordinates_IsInvalid(double latitude, double longitude)
    {
        await using var context = TestDbContextFactory.Create();
        var continent = await TestDbContextFactory.SeedContinentAsync(context);

        var validator = new CreateCountryCommandValidator(context);
        var command = new CreateCountryCommand("Country", "XX", "Capital", 1000, 1000, null, latitude, longitude, continent.Id);

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_NonExistentContinent_IsInvalid()
    {
        await using var context = TestDbContextFactory.Create();

        var validator = new CreateCountryCommandValidator(context);
        var command = new CreateCountryCommand("Country", "XX", "Capital", 1000, 1000, null, 0, 0, 999);

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "ContinentId");
    }
}
