using System.Threading;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
