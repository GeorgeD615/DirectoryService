using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Entities;

public class Location
{
    private List<DepartmentLocation> _locationDepartments = [];
    
    public Location(
        Guid? id, 
        LocationName name, 
        LocationAddress address, 
        LocationTimezone timezone)
    {
        Id = id ?? Guid.NewGuid();
        Name = name;
        Address = address;
        Timezone = timezone;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    // EF CORE
    private Location() { }
    
    public Guid Id { get; }
    
    public LocationName Name { get; private set; }
    
    public LocationAddress Address { get; private set; }
    
    public LocationTimezone Timezone { get; private set; }
    
    public IReadOnlyList<DepartmentLocation> LocationDepartments => _locationDepartments;
    
    public bool IsActive { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    
    public DateTime UpdatedAt { get; private set; }
}