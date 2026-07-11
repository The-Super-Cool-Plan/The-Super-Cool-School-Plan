namespace MiguelStandaloneClassroom.Models;

public class Classroom
{
    public int ClassroomId { get; set; }

    public string RoomLabel { get; set; } = string.Empty;

    public ICollection<ClassSection> ClassSections { get; set; } = new List<ClassSection>();
}
