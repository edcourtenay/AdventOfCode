namespace AdventOfCode.Execution;

public sealed record NotImplemented;

public sealed record Incomplete;

public sealed record PartValue(string Text);

public union PartOutcome(NotImplemented, Incomplete, PartValue);
