using CSharpFunctionalExtensions;
using DirectoryService.Domain.Entities;

namespace DirectoryService.Domain.ValueObjects;

public record DepartmentDepth
{
    public short Value { get; }
    
    private DepartmentDepth(short value)
    {
        Value = value;
    }

    public static Result<DepartmentDepth> Create(Department? parent)
    {
        if (parent == null)
            return new DepartmentDepth(0);

        return new DepartmentDepth((short)(parent.Depth.Value + 1));
    }
}