using System.ComponentModel.DataAnnotations;

namespace Simulation_5.ViewModels.IsiViewModels
{
    public class IsiCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}
