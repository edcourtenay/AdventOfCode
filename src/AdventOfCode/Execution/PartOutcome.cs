using AdventOfCode.Solutions;

namespace AdventOfCode.Execution;

public sealed record Incomplete;

public sealed record PartValue(string Text);

public union PartOutcome(PartStatus, Incomplete, PartValue);
