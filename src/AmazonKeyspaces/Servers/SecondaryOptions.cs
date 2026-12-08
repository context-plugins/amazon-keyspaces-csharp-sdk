using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Servers;

public class SecondaryOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("region", Production.Region)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://cassandra-streams.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
