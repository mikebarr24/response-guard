namespace ResponseGuard.Domain.Common;

public record RuleTriggerInfo(string Id, string Description, int Weight, string TriggeringSnippet);
