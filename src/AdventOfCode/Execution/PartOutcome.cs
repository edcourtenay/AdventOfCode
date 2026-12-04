using AdventOfCode.Solutions;

namespace AdventOfCode.Execution;

public sealed record PartValue(string Text);

public sealed record PartFailed(Exception Error);

public union PartOutcome(PartStatus, PartValue, PartFailed);
