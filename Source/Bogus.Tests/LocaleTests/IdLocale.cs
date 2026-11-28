using System.Linq;
using Bogus.Bson;
using FluentAssertions;
using Xunit;

namespace Bogus.Tests.LocaleTests;

public class IdLocale : SeededTest
{
   [Fact]
   public void state_lists_all_38_provinces()
   {
      var states = ((BArray)Database.Get("address", "state", "id_ID"))
         .Cast<BValue>()
         .Select(v => v.StringValue)
         .ToArray();

      states.Should().HaveCount(38).And.OnlyHaveUniqueItems();

      // The four provinces created in 2022 (UU 14, 15, 16 and 29 of 2022)
      states.Should().Contain(new[] {"Papua Tengah", "Papua Pegunungan", "Papua Selatan", "Papua Barat Daya"});
   }
}
