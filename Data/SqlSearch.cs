using System.ComponentModel.DataAnnotations;

namespace LisBackend.Data;

/// <summary>Helpers shared by the search (HTTP QUERY) endpoints.</summary>
public static class SqlSearch
{
    /// <summary>
    /// A "contains" filter for <c>LIKE '%' + @value + '%'</c>: blank = no filter (null);
    /// LIKE wildcards are escaped so the text is matched literally.
    /// </summary>
    public static string? Like(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    /// <summary>1 / 0 from the body as the SP's BIT; null = no filter.</summary>
    public static bool? Bit(int? value) => value.HasValue ? value == 1 : null;

    /// <summary>The date part as a SQL DATE parameter value.</summary>
    public static DateTime? Date(DateOnly? value) => value?.ToDateTime(TimeOnly.MinValue);
}

/// <summary>
/// Base of the search (QUERY) bodies: fromDate / toDate (yyyy-MM-dd) filter on createdOn,
/// both days included. Every filter is optional.
/// </summary>
public abstract class CreatedOnSearchDto : IValidatableObject
{
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
            yield return new ValidationResult("fromDate cannot be after toDate.", ["fromDate", "toDate"]);
    }
}
