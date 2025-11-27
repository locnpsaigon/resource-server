using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ResourceServer.Data;

/* This is used if database provider does't define
 * IResourceServerDbSchemaMigrator implementation.
 */
public class NullResourceServerDbSchemaMigrator : IResourceServerDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
