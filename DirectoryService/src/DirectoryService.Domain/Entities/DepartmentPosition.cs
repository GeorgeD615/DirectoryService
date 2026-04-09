namespace DirectoryService.Domain.Entities;

public record DepartmentPositionId(Guid Value);

public class DepartmentPosition
{
    public DepartmentPosition(
        DepartmentPositionId id, 
        DepartmentId departmentId, 
        PositionId positionId)
    {
        Id = id;
        DepartmentId = departmentId;
        PositionId = positionId;
    }
    
    // EF CORE
    private DepartmentPosition() { }
    
    public DepartmentPositionId Id { get; }
    
    public DepartmentId DepartmentId { get; private set; }
    
    public PositionId PositionId { get; private set; }
}