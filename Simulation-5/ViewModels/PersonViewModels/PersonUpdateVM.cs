using System.ComponentModel.DataAnnotations;

namespace Simulation_5.ViewModels.PersonViewModels
{
    public class PersonUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required, MaxLength(1000), MinLength(3)]
        public string? ImagePath { get; set; }
        [Required]
        public IFormFile? Image { get; set; }
        [Required]
        public int IsiId { get; set; }
    }
}
