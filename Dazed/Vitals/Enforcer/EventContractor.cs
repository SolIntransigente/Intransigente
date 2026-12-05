namespace Dazed.Vitals.Enforcer;

public sealed class EventContractor
{
    internal readonly LoggingDomain logDom = new("EventContracting", "SIN");

    private readonly Dictionary<ContractInfo, List<ContractHolder>> AvailableContracts = []; 

    /// <summary>
    /// Exists only to prevent dumb behaviors from executing engine contracts, not really for security or similar 
    /// </summary>
    internal bool AllowNextEngineContract = false;

    internal void CreateContract(ContractHolder contractHolder)
    {
        foreach (Contract con in contractHolder.m_contracts.Values)
        {
            if (AvailableContracts.TryGetValue(con.Info, out List<ContractHolder>? list))
            {
                list.Add(contractHolder);
                AvailableContracts[con.Info] = list;
                continue;
            }
            AvailableContracts.Add(con.Info, [contractHolder]);
        }
    }

    /// <summary>
    /// Will call every <seealso cref="ContractHolder"/> that is listed for that contract info, will only call contracts if any are subscribed at all to that info
    /// </summary>
    /// <param name="info">The contract to call</param>
    public void CallContracts(ContractInfo info)
    {
        if (info.EngineContract && !AllowNextEngineContract)
        {
            if (DebugState.DebugMedium) Scriptorium.Warn("An engine contract is trying to be ran whilst these are not enabled by the engine", logDom);
            return;
        }
        AllowNextEngineContract = false;
        if (!AvailableContracts.TryGetValue(info, out var list))
        {
            if (!info.EngineContract && DebugState.DebugMedium) Scriptorium.Warn(string.Format("No contract has yet been subscribed to info: {0}", info.MethodName), logDom);
            return;
        }
        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].ExecuteContract(info, out var ex))
            {
                //TODO: Implement PRISON, for misbehaving behaviors
                Scriptorium.LogException(ex, logDom);
                continue;
            }
        }
    }

    internal void CloseContract(ContractHolder contractHolder)
    {
        try
        {
            foreach (Contract con in contractHolder.m_contracts.Values)
            {
                var list = AvailableContracts[con.Info];
                list.Remove(contractHolder);
                AvailableContracts[con.Info] = list;
                return;
            }
        }
        catch (KeyNotFoundException){ return; }
    }
}