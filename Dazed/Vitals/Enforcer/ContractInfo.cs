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

    public override int GetHashCode() => MethodName.GetHashCode();
    public static ContractInfo UpdateInfo => new("update", true);
    public static ContractInfo QuitInfo => new("quit", true);
}