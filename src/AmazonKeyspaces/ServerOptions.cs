using AmazonKeyspaces.Servers;

namespace AmazonKeyspaces;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
