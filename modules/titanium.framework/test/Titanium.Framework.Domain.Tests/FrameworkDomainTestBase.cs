using Volo.Abp.Modularity;

namespace Titanium.Framework;

/* Inherit from this class for your domain layer tests.
 * See SampleManager_Tests for example.
 */
public abstract class FrameworkDomainTestBase<TStartupModule> : FrameworkTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
