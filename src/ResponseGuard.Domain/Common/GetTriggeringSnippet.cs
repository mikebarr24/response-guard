using System;

namespace ResponseGuard.Domain.Common;

public class GetTriggeringSnippet
{
  public static string GetSnippet(string prompt, int position, int context = 20)
  {
    var start = Math.Max(0, position - context);
    var end = Math.Min(prompt.Length, position + context);

    return prompt[start..end];
  }
}
