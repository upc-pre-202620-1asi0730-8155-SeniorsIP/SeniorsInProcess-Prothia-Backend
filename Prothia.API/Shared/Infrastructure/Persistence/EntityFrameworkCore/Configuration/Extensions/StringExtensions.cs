using Humanizer;

namespace Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     String helpers used by EF Core model conventions for database identifier naming.
/// </summary>
public static class StringExtensions
{
    /// <summary>Converts a PascalCase or camelCase identifier to snake_case.</summary>
    public static string ToSnakeCase(this string text)
    {
        static IEnumerable<char> Convert(CharEnumerator e)
        {
            if(!e.MoveNext()) yield break;
            
            yield return char.ToLower(e.Current);
            
            while(e.MoveNext())
            {
                if(char.IsUpper(e.Current))
                {
                    yield return '_';
                    yield return char.ToLower(e.Current);
                }
                else
                {
                    yield return e.Current;
                }
            }
        }

        return new string(Convert(text.GetEnumerator()).ToArray());
    }

    /// <summary>Pluralizes a table name using Humanizer (without treating already-plural words as known).</summary>
    public static string ToPlural(this string text)
    {
        return text.Pluralize(false);
    }
}