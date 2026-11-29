namespace Dazed.Vitals;

public sealed class FailedOpsException(string message) : Exception
{
    public override string Message => $"An operation has ended with an unsuccessful state, and an object decided to throw an exception because of this. \n With the following message: {message}";
}