using Titanium.Books;
using Xunit;

namespace Titanium.EntityFrameworkCore.Applications.Books;

[Collection(TitaniumTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<TitaniumEntityFrameworkCoreTestModule>
{

}