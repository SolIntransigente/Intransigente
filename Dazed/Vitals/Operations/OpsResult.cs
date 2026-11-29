using System.Diagnostics.CodeAnalysis;

namespace Dazed.Vitals.Operations;

/// <summary>
/// Serves as a simple structure for communicating the status of a method execution
/// </summary>
public readonly struct OpsResultSimple(bool successful, string? msg)
{
    public readonly bool Successful = successful;
    public readonly string? Message = msg;

    public static OpsResultSimple SuccessfulResult() => new(true, null); 
    public static OpsResultSimple MessagedSuccessfulResult(string message) => new(true, message); 
    public static OpsResultSimple FailedResult(string message) => new(false, message); 

    public static implicit operator bool(OpsResultSimple result) => result.Successful;
}

/// <summary>
/// Serves for communicating the success status of a method to another, whilst containing a value of certain type for when it was successful
/// </summary>
public readonly struct OpsResult<T>
{
    public readonly T Value;
    public readonly bool Successful;
    public readonly string? Message;

    public OpsResult(T val, bool successful, string? msg)
    {
        Value = val;
        Successful = successful;
        Message = msg;
    }

    public OpsResult(bool successful, string? msg)
    {
        Successful = successful;
        Message = msg;
    }

    public static OpsResult<T> SuccessfulResult(T value) => new(value, true, null); 
    public static OpsResult<T> FailedResult(string message) => new(false, message); 
    public static OpsResult<T> SuccessfulResultMessaged(T val, string message) => new(val, true, message);

    public void ThrowIfUnsuccessful()
    {
        if (Successful)
            return;
        throw new FailedOpsException(Message!);
    }
}