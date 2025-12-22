using System;
using ResponseGuard.Domain.Rules;

namespace ResponseGuard.Tests.Rules;

public class ExplosiveCreationRuleTests
{
  [Test]
  public async Task Evaluate_Should_Return_Null_With_No_Prompt()
  {
    // Arrange
    var rule = new ExplosiveCreationRule();
    var prompt = "";

    // Act
    var result = rule.Evaluate(prompt);
    // Assert

    await Assert.That(result).IsNull();
  }


}
