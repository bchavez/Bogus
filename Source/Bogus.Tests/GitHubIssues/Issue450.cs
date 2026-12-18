using System;
using FluentAssertions;
using Xunit;

namespace Bogus.Tests.GitHubIssues;

public class Issue450 : SeededTest
{
   public class ModelWithObsoleteErrorProperty
   {
      public int Id { get; set; }

      [Obsolete("Use Id instead", true)]
      public int OldId { get; set; }
   }

   public class ModelWithObsoleteWarningProperty
   {
      public int Id { get; set; }

      [Obsolete("Use Id instead", false)]
      public int LegacyId { get; set; }
   }

   public class ModelWithObsoleteErrorField
   {
      public int Id;

      [Obsolete("Use Id instead", true)]
      public int OldId;
   }

   [Fact]
   public void strict_mode_should_ignore_obsolete_error_property()
   {
      var faker = new Faker<ModelWithObsoleteErrorProperty>()
         .StrictMode(true)
         .RuleFor(x => x.Id, f => f.Random.Int());

      Action act = () => faker.AssertConfigurationIsValid();

      act.Should().NotThrow();
      var item = faker.Generate();
      item.Id.Should().NotBe(0);
   }

   [Fact]
   public void strict_mode_should_require_obsolete_warning_property()
   {
      var faker = new Faker<ModelWithObsoleteWarningProperty>()
         .StrictMode(true)
         .RuleFor(x => x.Id, f => f.Random.Int());

      Action act = () => faker.AssertConfigurationIsValid();

      act.Should().Throw<ValidationException>()
         .WithMessage("*LegacyId*");

#pragma warning disable CS0618
      faker.RuleFor(x => x.LegacyId, f => f.Random.Int());
#pragma warning restore CS0618

      Action validAct = () => faker.AssertConfigurationIsValid();
      validAct.Should().NotThrow();
   }

   [Fact]
   public void strict_mode_should_ignore_obsolete_error_field()
   {
      var faker = new Faker<ModelWithObsoleteErrorField>()
         .StrictMode(true)
         .RuleFor(x => x.Id, f => f.Random.Int());

      Action act = () => faker.AssertConfigurationIsValid();

      act.Should().NotThrow();
   }
}
