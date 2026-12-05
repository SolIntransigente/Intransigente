namespace Dazed.Vitals;

/// <summary>
/// Logging domain is used by the Scriptorium class as to give further information 
/// as to where the message comes from, e.j. [Cereal : SIN] means that an error occurred on serialization and 
/// the messages comes from that section.<br></br>
/// It's recommended to have a single static readonly structure for each section, for example, a single LoggingDomain for the entirety of an EnemyBehavior namespace.
/// </summary>
public readonly struct LoggingDomain(string domainName, string author)
{
    public readonly string DomainName = domainName;
    public readonly string Author = author;

    public override string ToString()
    {
        return $"[{DomainName} : {Author}] ";
    }
}