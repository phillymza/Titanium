using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Titanium.Framework.Samples;

public interface ISampleAppService : IApplicationService
{
    Task<SampleDto> GetAsync();

    Task<SampleDto> GetAuthorizedAsync();
}
