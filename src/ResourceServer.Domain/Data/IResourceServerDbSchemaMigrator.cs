using System.Threading.Tasks;

namespace ResourceServer.Data;

public interface IResourceServerDbSchemaMigrator
{
    Task MigrateAsync();
}
