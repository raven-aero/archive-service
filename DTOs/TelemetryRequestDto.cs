using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.DTOs;

public class TelemetryRequestDto : IValidatableObject
{
    [Required]
    public string DroneId { get; init; } = string.Empty;

    [BindRequired]
    public DateTime From { get; init; }

    [BindRequired]
    public DateTime To { get; init; }

    // a bad range also returns 400
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From.Kind != DateTimeKind.Utc || To.Kind != DateTimeKind.Utc)
        {
            yield return new ValidationResult(ValidationMessages.TimeZoneMissing);
        }
        else if (From >= To)
        {
            yield return new ValidationResult(ValidationMessages.RangeReversed);
        }
        else if ((To - From).TotalMinutes > ValidationLimits.MaxRangeMinutes)
        {
            yield return new ValidationResult(string.Format(ValidationMessages.RangeTooLong, ValidationLimits.MaxRangeMinutes));
        }
    }
}
