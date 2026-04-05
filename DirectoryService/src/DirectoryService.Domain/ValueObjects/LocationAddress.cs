using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record LocationAddress
{
    public string Value { get; }

    private LocationAddress(string value)
    {
        Value = value;
    }

    public static Result<LocationAddress, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty address.";
        
        return new LocationAddress(value);
    }
}