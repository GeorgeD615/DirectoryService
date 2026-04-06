namespace DirectoryService.Domain.Entities;

public class DepartmentPosition
{
    public DepartmentPosition(
        Guid? id, 
        Guid departmentId, 
        Guid positionId)
    {
        Id = id ?? Guid.NewGuid();
        DepartmentId = departmentId;
        PositionId = positionId;
    }
    
    // EF CORE
    private DepartmentPosition() { }
    
    public Guid Id { get; }
    
    public Guid DepartmentId { get; private set; }
    
    public Guid PositionId { get; private set; }
}