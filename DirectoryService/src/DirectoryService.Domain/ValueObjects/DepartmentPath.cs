using CSharpFunctionalExtensions;
using DirectoryService.Domain.Entities;

namespace DirectoryService.Domain.ValueObjects;

public record DepartmentPath
{
    public string Value { get; }

    private DepartmentPath(string value)
    {
        Value = value;
    }

    public static Result<DepartmentPath, string> Create(Department? parent, string identifier)
    {
        if(parent != null)
            identifier = $"{parent.Path}.{identifier}";
        
        return new DepartmentPath(identifier);
    }
}