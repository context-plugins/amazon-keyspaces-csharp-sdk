using System.Threading;
using System.Threading.Tasks;
using AmazonKeyspaces.Core.Models;

namespace AmazonKeyspaces.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
