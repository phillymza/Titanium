using Xunit;

namespace Titanium.EntityFrameworkCore;

[CollectionDefinition(TitaniumTestConsts.CollectionDefinitionName)]
public class TitaniumEntityFrameworkCoreCollection : ICollectionFixture<TitaniumEntityFrameworkCoreFixture>
{

}
