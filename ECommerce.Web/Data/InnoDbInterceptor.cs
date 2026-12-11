using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ECommerce.Web.Data;

// WAMP ships with MyISAM as the default engine (no foreign keys, no transactions).
// Forcing InnoDB per connection means the app works without editing my.ini.
public class InnoDbInterceptor : DbConnectionInterceptor
{
    private const string Sql = "SET SESSION default_storage_engine = InnoDB;";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = Sql;
        cmd.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = Sql;
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}
