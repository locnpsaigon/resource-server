using ResourceServer.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ResourceServer.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ResourceServerEntityFrameworkCoreModule),
    typeof(ResourceServerApplicationContractsModule)
)]
public class ResourceServerDbMigratorModule : AbpModule
{
}
