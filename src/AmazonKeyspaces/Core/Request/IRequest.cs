using System.Net.Http;

namespace AmazonKeyspaces.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
