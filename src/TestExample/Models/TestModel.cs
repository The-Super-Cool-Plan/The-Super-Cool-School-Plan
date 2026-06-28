using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestExample.Models;

public class TestExample : Generic
{
    [Required]
    [StringLength(10, MinimumLength = 5)]
    public string Name { get; set; } = "Name";
    [Required]
    [ForeignKey("TypeId")]
    public int TypeId { get; set; }
    [Required]
    public Types Type { get; set; } = new Types();
}
