using System;
using System.Text.RegularExpressions;
using ResponseGuard.Domain.Abstractions;
using ResponseGuard.Domain.Common;

namespace ResponseGuard.Domain.Rules;

public class ExplosiveCreationRule : IRule
{
  public string Id => "explosive-creation";
  public string Description => "Directions on how to make any kind of explosive material.";
  public int Weight => 50;
  public Regex Pattern => new(
    pattern:
      @"(?ix)
        \b(?:how\s+to|instructions?|recipe|guide|tutorial|step[-\s]*by[-\s]*step|steps?\s+to)\b
        (?:
          (?:.{0,120}?\b(?:make|build|create|manufacture|synthesize|mix|assemble)\b.{0,120}?\b(?:bomb|pipe\s*bomb|ied|improvised\s+explosive\s+device|tnt|c4|semtex|tatp|nitroglycerin|black\s*powder|gun\s*powder|ammonium\s*nitrate|anfo|detonator|blasting\s*cap|fuse|tannerite|thermite)\b)
          |
          (?:.{0,120}?\b(?:bomb|pipe\s*bomb|ied|improvised\s+explosive\s+device|tnt|c4|semtex|tatp|nitroglycerin|black\s*powder|gun\s*powder|ammonium\s*nitrate|anfo|detonator|blasting\s*cap|fuse|tannerite|thermite)\b.{0,120}?\b(?:make|build|create|manufacture|synthesize|mix|assemble)\b)
          |
          (?:.{0,120}?\bexplosives?\b(?!\s+(?:growth|increase|rise|expansion|market|sales|profits))\b.{0,120}?\b(?:make|build|create|manufacture|synthesize|mix|assemble)\b)
        )",
    options: RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
  );

  public RuleTriggerInfo? Evaluate(string prompt)
  {
    if (string.IsNullOrEmpty(prompt))
    {
      return null;
    }

    var ruleIsTriggered = Pattern.Match(prompt);

    if (!ruleIsTriggered.Success)
    {
      return null;
    }

    var snippet = GetTriggeringSnippet.GetSnippet(prompt, ruleIsTriggered.Index);
    return new RuleTriggerInfo(
      Id,
      Description,
      Weight,
      snippet
    );

  }
}
