using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record DepartmentName
{
    public const int MAXLENGHT = 150;
    public const int MINLENGHT = 3;
    
    public string Value { get; }

    private DepartmentName(string value)
    {
        Value = value;
    }

    public static Result<DepartmentName, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty name.";
        
        value = value.Trim();
        if(value.Length < MINLENGHT || value.Length > MAXLENGHT)
            return $"Invalid name length {value.Length}.";
        
        return new DepartmentName(value);
    }
}