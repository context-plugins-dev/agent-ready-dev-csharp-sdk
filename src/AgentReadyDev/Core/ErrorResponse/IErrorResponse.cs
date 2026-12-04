using System.Threading;
using System.Threading.Tasks;
using AgentReadyDev.Core.Models;

namespace AgentReadyDev.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
