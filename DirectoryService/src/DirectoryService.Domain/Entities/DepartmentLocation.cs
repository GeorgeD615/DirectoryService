namespace DirectoryService.Domain.Entities;

public record DepartmentLocationId(Guid Value);

public class DepartmentLocation
{
    public DepartmentLocation(
        DepartmentLocationId id, 
        DepartmentId departmentId, 
        LocationId locationId)
    {
        Id = id;
        DepartmentId = departmentId;
        LocationId = locationId;
    }
    
    // EF CORE
    private DepartmentLocation() { }
    
    public DepartmentLocationId Id { get; }
    
    public DepartmentId DepartmentId { get; private set; }
    
    public LocationId LocationId { get; private set; }
}