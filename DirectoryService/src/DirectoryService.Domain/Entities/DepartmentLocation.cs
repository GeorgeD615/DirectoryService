namespace DirectoryService.Domain.Entities;

public class DepartmentLocation
{
    public DepartmentLocation(
        Guid? id, 
        Guid departmentId, 
        Guid locationId)
    {
        Id = id ?? Guid.NewGuid();
        DepartmentId = departmentId;
        LocationId = locationId;
    }
    
    // EF CORE
    private DepartmentLocation() { }
    
    public Guid Id { get; }
    
    public Guid DepartmentId { get; private set; }
    
    public Guid LocationId { get; private set; }
}