using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record PositionName
{
    public const int MAXLENGHT = 100;
    public const int MINLENGHT = 3;
    
    public string Value { get; }

    private PositionName(string value)
    {
        Value = value;
    }

    public static Result<PositionName, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty name.";
        
        value = value.Trim();
        if(value.Length < MINLENGHT || value.Length > MAXLENGHT)
            return $"Invalid name length {value.Length}.";
        
        return new PositionName(value);
    }
}