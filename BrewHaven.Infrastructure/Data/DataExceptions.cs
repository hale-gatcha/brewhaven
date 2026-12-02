using Microsoft.Data.SqlClient;

namespace BrewHaven.Infrastructure.Data;

/// <summary>A save broke a UNIQUE rule (e.g. a branch name or username that already exists).</summary>
public sealed class DuplicateRecordException(string message, Exception inner) : Exception(message, inner);

/// <summary>A delete or change was blocked because other records still point at this one (foreign key).</summary>
public sealed class RecordInUseException(string message, Exception inner) : Exception(message, inner);

internal static class SqlErrors
{
    /// <summary>Turns SQL Server duplicate-key / foreign-key errors into the app's own exceptions; other errors pass through.</summary>
    public static Exception Translate(SqlException ex) => ex.Number switch
    {
        2627 or 2601 => new DuplicateRecordException("A record with the same value already exists.", ex),
        547 => new RecordInUseException("This record is still linked to other records.", ex),
        _ => ex,
    };
}
