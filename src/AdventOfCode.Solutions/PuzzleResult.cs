namespace AdventOfCode.Solutions;

public union PuzzleResult(int, long, ulong, string, PartStatus);


public closed record PartStatus;
public record PartNotSet : PartStatus;
public record NotImplemented : PartStatus;