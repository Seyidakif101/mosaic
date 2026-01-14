using System.ComponentModel.DataAnnotations;

namespace Simulation_5.ViewModels.PersonViewModels
{
    public class PersonCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(256), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]
        public int IsiId { get; set; }
    }
}
