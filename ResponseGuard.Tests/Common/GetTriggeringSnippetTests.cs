using System;
using ResponseGuard.Domain.Common;

namespace ResponseGuard.Tests.Common;

public class GetTriggeringSnippetTests
{
  private string TestInput => "This is just a test string";

  [Test]
  public async Task Should_Return_String_Value()
  {
    //Arrange
    var position = 10;

    //Act
    var result = GetTriggeringSnippet.GetSnippet(TestInput, position, 3);

    // Assert
    await Assert.That(result).IsTypeOf<string>();
  }

  [Test]
  public async Task Should_Return_Correct_Number_Of_Chars()
  {
    // Arrange
    var position = 10;
    var context = 10;

    // Act
    var result = GetTriggeringSnippet.GetSnippet(TestInput, position, context);

    //Assert
    await Assert.That(result.Length).IsEqualTo(20);
  }
}
