using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.DTOs;

public class TelemetryAroundRequestDto : IValidatableObject
{
    [Required]
    public string DroneId { get; init; } = string.Empty;

    [BindRequired]
    public DateTime Utc { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Utc.Kind != DateTimeKind.Utc)
        {
            yield return new ValidationResult(ValidationMessages.UtcTimeZoneMissing);
        }
    }
}
