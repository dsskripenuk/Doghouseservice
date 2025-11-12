using System.ComponentModel.DataAnnotations;

namespace Doghouseservice.Model
{
    public class Dog
    {
        [Key]
        public string Name { get; set; } = null!;

        [Required]
        public string Color { get; set; } = null!;

        [Range(0, int.MaxValue, ErrorMessage = "Tail length cannot be negative.")]
        public int Tail_Length { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Weight cannot be negative.")]
        public int Weight { get; set; }
    }
}
