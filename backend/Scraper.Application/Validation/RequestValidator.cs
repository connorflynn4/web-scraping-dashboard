using System.ComponentModel.DataAnnotations;
using ApplicationValidationException = Scraper.Application.Exceptions.ValidationException;

namespace Scraper.Application.Validation;

public static class RequestValidator
{
    public static void ValidateAndThrow<T>(T instance)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(instance);

        var validationContext = new ValidationContext(instance);
        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            instance,
            validationContext,
            validationResults,
            validateAllProperties: true);

        if (isValid)
        {
            return;
        }

        var errors = validationResults
            .GroupBy(result => result.MemberNames.FirstOrDefault() ?? "request")
            .ToDictionary(
                group => ToCamelCase(group.Key),
                group => group
                    .Select(result => result.ErrorMessage ?? "Invalid value.")
                    .Distinct()
                    .ToArray());

        throw new ApplicationValidationException("One or more validation errors occurred.", errors);
    }

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "request";
        }

        if (value.Length == 1)
        {
            return value.ToLowerInvariant();
        }

        return char.ToLowerInvariant(value[0]) + value[1..];
    }
}
