namespace Dazed.Vitals.Enforcer;

public sealed class Contract(Action contractAction, ContractInfo info)
{
    /// <summary>
    /// The info that will be used for comparing this contract to others
    /// </summary>
    public ContractInfo Info { get; private init; } = info;

    private readonly Action ContractAction = contractAction;

    public void ExecuteContract() => ContractAction.Invoke();
}