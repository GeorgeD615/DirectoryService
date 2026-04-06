using CSharpFunctionalExtensions;

namespace DirectoryService.Domain.ValueObjects;

public record LocationAddress
{
    public string City { get; }
    
    public string Street { get; }
    
    public string House { get; }
    
    public int RoomNumber { get; }

    private LocationAddress(string city, string street, string house, int roomNumber)
    {
        City = city;
        Street = street;
        House = house;
        RoomNumber = roomNumber;
    }

    public static Result<LocationAddress, string> Create(string city, string street, string house, int roomNumber)
    {
        if (string.IsNullOrWhiteSpace(city))
            return $"Empty city.";
        
        if (string.IsNullOrWhiteSpace(street))
            return $"Empty street.";
        
        if (string.IsNullOrWhiteSpace(house))
            return $"Empty house.";
        
        return new LocationAddress(city, street, house, roomNumber);
    }
}