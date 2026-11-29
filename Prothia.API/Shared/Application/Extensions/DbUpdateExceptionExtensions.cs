using Microsoft.EntityFrameworkCore;

namespace Prothia.API.Shared.Application.Extensions;

/// <summary>
///     Extension methods for inspecting <see cref="DbUpdateException" /> instances.
/// </summary>
public static class DbUpdateExceptionExtensions
{
    /// <summary>
    ///     Determines whether a <see cref="DbUpdateException" /> represents a duplicate key constraint violation.
    /// </summary>
    /// <param name="exception">The exception to inspect.</param>
    /// <returns>True if the exception is due to a MySQL duplicate key error (code 1062), false otherwise.</returns>
    public static bool IsDuplicateKeyViolation(this DbUpdateException exception)
    {
        // Walk the inner exception chain using reflection to avoid coupling the Application layer to a specific MySQL provider.
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (!string.Equals(current.GetType().Name, "MySqlException", StringComparison.Ordinal)) continue;
            var numberProperty = current.GetType().GetProperty("Number");
            if (numberProperty?.PropertyType == typeof(int) &&
                numberProperty.GetValue(current) is int errorCode &&
                errorCode == 1062)
                return true;
        }

        return false;
    }
}