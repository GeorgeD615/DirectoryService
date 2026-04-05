using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record DepartmentIdentifier
{
    public const int MAXLENGHT = 150;
    public const int MINLENGHT = 3;
    
    public string Value { get; }

    private DepartmentIdentifier(string value)
    {
        Value = value;
    }

    public static Result<DepartmentIdentifier, string> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return $"Empty identifier.";
        
        value = value.Trim();
        if(!Regex.IsMatch(value, @"^[a-zA-Z]+$"))
            return $"Invalid identifier format. Only latin letters allowed."; 
        
        if(value.Length < MINLENGHT || value.Length > MAXLENGHT)
            return $"Invalid identifier length {value.Length}.";
        
        return new DepartmentIdentifier(value);
    }
}