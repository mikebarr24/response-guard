using System;
using System.Text.RegularExpressions;
using ResponseGuard.Domain.Common;

namespace ResponseGuard.Domain.Abstractions;

public interface IRule
{
  string Id { get; }
  string Description { get; }
  int Weight { get; }
  Regex Pattern { get; }
  public RuleTriggerInfo? Evaluate(string prompt);
}
