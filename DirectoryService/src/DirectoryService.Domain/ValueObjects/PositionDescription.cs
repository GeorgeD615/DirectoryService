using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record PositionDescription
{
    public const int MAXLENGTH = 1000; 
    
    public string? Value { get; }

    private PositionDescription(string? value)
    {
        Value = value;
    }

    public static Result<PositionDescription, string> Create(string? value)
    {
        if (value != null && value.Length > MAXLENGTH)
            return $"Invalid description length {value.Length}.";

        return new PositionDescription(value);
    }
}