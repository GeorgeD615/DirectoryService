using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Entities;

public record DepartmentId(Guid Value);

public class Department
{
    private List<Department> _children = [];
    private List<DepartmentLocation> _departmentLocations = [];
    private List<DepartmentPosition> _departmentPositions = [];
    
    public Department(
        DepartmentId id, 
        DepartmentName name, 
        DepartmentIdentifier identifier, 
        Department? parent)
    {
        Id = id;
        Name = name;
        Identifier = identifier;
        Parent = parent;
        ParentId = parent?.Id;
        Path = DepartmentPath.Create(Parent, Identifier.Value).Value;
        Depth = DepartmentDepth.Create(Parent).Value;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    // EF CORE
    private Department() { }
    
    public DepartmentId Id { get; }

    public DepartmentName Name { get; private set; }

    public DepartmentIdentifier Identifier { get; private set; }

    public DepartmentId? ParentId { get; private set; }
    
    public Department? Parent { get; private set; }

    public IReadOnlyCollection<Department> Children => _children;
    
    public IReadOnlyCollection<DepartmentLocation> DepartmentLocations => _departmentLocations;
    
    public IReadOnlyCollection<DepartmentPosition> DepartmentPositions => _departmentPositions;

    public DepartmentPath Path { get; private set; }

    public DepartmentDepth Depth { get; private set; }
    
    public bool IsActive { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime UpdatedAt { get; private set; }
}