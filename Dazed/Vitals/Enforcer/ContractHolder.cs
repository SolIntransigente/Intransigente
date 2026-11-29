using System.Diagnostics.CodeAnalysis;

namespace Dazed.Vitals.Enforcer;

/// <summary>
/// The class that manages all contracts with the event contractor, it's an intermediate between the engine's events and the user's code
/// </summary>
internal sealed class ContractHolder : IDisposable
{
    internal readonly Dictionary<ContractInfo, Contract> m_contracts = [];

    public ContractHolder(Contract[] contracts)
    {
        for (int i = 0; i < contracts.Length; i++)
            AddContract(contracts[i]);
        DazedInstance.EventContractor.CreateContract(this);
    }

    internal bool ExecuteContract(ContractInfo contract, [NotNullWhen(false)] out Exception? ex)
    {
        ex = null;
        try
        {
            m_contracts[contract].ExecuteContract();
            return true;
        }
        catch (Exception exception)
        {
            Scriptorium.LogException(exception, DazedInstance.EventContractor.logDom);
            ex = exception;
            return false;
        }
    }

    private void AddContract(Contract contract)
    {
        if (m_contracts.ContainsKey(contract.Info))
        {
            Scriptorium.Error("There can only be method for each contract info / type", DazedInstance.EventContractor.logDom);
            return;
        }
        m_contracts.Add(contract.Info, contract);
    }

    public void Dispose()
    {
        DazedInstance.EventContractor.CloseContract(this);
    }
}