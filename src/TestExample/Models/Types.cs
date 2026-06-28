using System.ComponentModel.DataAnnotations;

namespace TestExample.Models
{
    public class Types : Generic
    {
        [Required]
        [StringLength(10, MinimumLength = 5)]
        public string TypeName { get; set; } = "Default";
    }
}