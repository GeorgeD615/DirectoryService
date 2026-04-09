using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Entities;

public record LocationId(Guid Value);

public class Location
{
    private List<DepartmentLocation> _locationDepartments = [];
    
    public Location(
        LocationId id, 
        LocationName name, 
        LocationAddress address, 
        LocationTimezone timezone)
    {
        Id = id;
        Name = name;
        Address = address;
        Timezone = timezone;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    // EF CORE
    private Location() { }
    
    public LocationId Id { get; }
    
    public LocationName Name { get; private set; }
    
    public LocationAddress Address { get; private set; }
    
    public LocationTimezone Timezone { get; private set; }
    
    public IReadOnlyList<DepartmentLocation> LocationDepartments => _locationDepartments;
    
    public bool IsActive { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime UpdatedAt { get; private set; }
}