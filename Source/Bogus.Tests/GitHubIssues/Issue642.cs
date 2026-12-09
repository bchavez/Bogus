using Bogus.DataSets;
using FluentAssertions;
using Xunit;

namespace Bogus.Tests.GitHubIssues;

public class Issue642 : SeededTest
{
    [Fact]
    public void turkish_iban_reserve_digit_is_always_numeric()
    {
        var finance = new Finance();

        for (var i = 0; i < 1000; i++)
        {
            var iban = finance.Iban(countryCode: "TR");

            iban.Should().HaveLength(26);
            iban.Substring(0, 2).Should().Be("TR");
            char.IsDigit(iban[9]).Should().BeTrue();
        }
    }
}
