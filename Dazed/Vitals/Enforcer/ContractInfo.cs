using System.Diagnostics.CodeAnalysis;

namespace Dazed.Vitals.Enforcer;

public readonly struct ContractInfo
{
    public readonly string MethodName;
    internal readonly bool EngineContract = false;

    public ContractInfo(string methodName)
    {
        MethodName = methodName.ToLower();
    }

    internal ContractInfo(string methodName, bool engineContract)
    {
        MethodName = methodName.ToLower();
        EngineContract = engineContract;
    }

    public static ContractInfo UpdateInfo => new("update", true);
    public static ContractInfo QuitInfo => new("quit", true);

    public override int GetHashCode() => MethodName.GetHashCode();
    public override bool Equals([NotNullWhen(true)] object? obj) => obj != null && ((ContractInfo)obj).GetHashCode() == GetHashCode();
    public static bool operator ==(ContractInfo left, ContractInfo right) => left.Equals(right);
    public static bool operator !=(ContractInfo left, ContractInfo right) => !(left == right);
}