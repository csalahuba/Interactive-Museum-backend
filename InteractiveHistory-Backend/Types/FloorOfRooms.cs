using Microsoft.EntityFrameworkCore;


[Owned]
public class FloorOfRooms
{
    public required int Floor { get; set; }
    public required int Room { get; set; }
}