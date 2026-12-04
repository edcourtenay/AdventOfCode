namespace AdventOfCode;

public closed record InputError
{
    public sealed record Unavailable(int Year, int Day, string Reason) : InputError;
}
