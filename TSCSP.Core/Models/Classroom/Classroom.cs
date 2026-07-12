using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TSCSP.Core.Models.Classroom;

[PrimaryKey(nameof(Classroom.Id))]
public class Classroom
{
    [Display(Name = "Classroom ID")]
    public int Id { get; set; }

    public string RoomLabel { get; set; } = string.Empty;

    public ICollection<ClassSection> ClassSections { get; set; } = new List<ClassSection>();
}
