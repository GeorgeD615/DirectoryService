using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record LocationTimezone
{
    public string Value { get; }

    private LocationTimezone(string value)
    {
        Value = value;
    }

    public static Result<LocationTimezone, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty timezone";

        value = value.Trim();
        
        if(!TimeZoneInfo.TryFindSystemTimeZoneById(value, out _))
            return "Timezone doesn't exist";
        
        return new LocationTimezone(value);
    }
}