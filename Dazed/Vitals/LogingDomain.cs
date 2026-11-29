namespace Dazed.Vitals;

public readonly struct LoggingDomain(string domainName, string author)
{
    public readonly string DomainName = domainName;
    public readonly string Author = author;

    public override string ToString()
    {
        return $"[{DomainName} : {Author}] ";
    }
}