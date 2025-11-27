using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ResourceServer.Data;
using Volo.Abp.DependencyInjection;

namespace ResourceServer.EntityFrameworkCore;

public class EntityFrameworkCoreResourceServerDbSchemaMigrator
    : IResourceServerDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreResourceServerDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the ResourceServerDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<ResourceServerDbContext>()
            .Database
            .MigrateAsync();
    }
}
