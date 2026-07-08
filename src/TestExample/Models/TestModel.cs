using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestExample.Models;

public class TestModel : Generic
{
    [Required]
    [StringLength(10, MinimumLength = 5)]
    public string Name { get; set; } = default!;
    [ForeignKey("TypeId")]
    public int TypeId { get; set; }
    public List<Types> Type { get; } = [];
}
