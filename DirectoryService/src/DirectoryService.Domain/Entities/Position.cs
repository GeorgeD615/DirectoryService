using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Entities;

public class Position
{
    private List<DepartmentPosition> _positionDepartments = [];
    
    public Position(
        Guid? id, 
        PositionName name, 
        PositionDescription description)
    {
        Id = id ?? Guid.NewGuid();
        Name = name;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    // EF CORE
    private Position() { }
    
    public Guid Id { get; }
    
    public PositionName Name { get; private set; }
    
    public PositionDescription Description { get; private set; }
    
    public IReadOnlyCollection<DepartmentPosition> PositionDepartments => _positionDepartments;
    
    public bool IsActive { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime UpdatedAt { get; private set; }
}