using FluentAssertions;
using Xunit;

namespace EducationAPI.IntegrationTests;

public class SmokeTest : BaseIntegrationTest
{
    public SmokeTest(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public void DbContext_ShouldBeInitialized()
    {
        DbContext.Should().NotBeNull();
    }
}
