using AuthService.Application.Common.Interfaces;

namespace AuthService.Infrastructure.Services;

/// <summary>
/// Implementation of the date and time service.
/// </summary>
public class DateTimeService : IDateTime
{
    /// <summary>
    /// Gets the current local date and time.
    /// </summary>
    public DateTime Now => DateTime.Now;

    /// <summary>
    /// Gets the current UTC date and time.
    /// </summary>
    public DateTime UtcNow => DateTime.UtcNow;
}
