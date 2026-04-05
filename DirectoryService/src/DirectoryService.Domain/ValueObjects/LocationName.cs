using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record LocationName
{
    public const int MAXLENGHT = 120;
    public const int MINLENGHT = 3;
    
    public string Value { get; }

    private LocationName(string value)
    {
        Value = value;
    }

    public static Result<LocationName, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty name.";
        
        value = value.Trim();
        if(value.Length < MINLENGHT || value.Length > MAXLENGHT)
            return $"Invalid name length {value.Length}.";
        
        return new LocationName(value);
    }
}