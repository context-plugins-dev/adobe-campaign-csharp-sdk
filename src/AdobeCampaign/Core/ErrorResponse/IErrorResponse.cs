using System.Threading;
using System.Threading.Tasks;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
