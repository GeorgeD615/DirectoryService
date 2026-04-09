using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Entities;

public record PositionId(Guid Value);

public class Position
{
    private List<DepartmentPosition> _positionDepartments = [];
    
    public Position(
        PositionId id, 
        PositionName name, 
        PositionDescription description)
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    // EF CORE
    private Position() { }
    
    public PositionId Id { get; }
    
    public PositionName Name { get; private set; }
    
    public PositionDescription Description { get; private set; }
    
    public IReadOnlyCollection<DepartmentPosition> PositionDepartments => _positionDepartments;
    
    public bool IsActive { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime UpdatedAt { get; private set; }
}