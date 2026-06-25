using Volo.Abp.Modularity;

namespace Titanium.Framework;

/* Inherit from this class for your application layer tests.
 * See SampleAppService_Tests for example.
 */
public abstract class FrameworkApplicationTestBase<TStartupModule> : FrameworkTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
