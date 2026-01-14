using Simulation_5.Models.Common;

namespace Simulation_5.Models
{
    public class Person:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int IsiId { get; set; }
        public Isi Isi { get; set; } = null!;
    }
}
