using Simulation_5.Models.Common;

namespace Simulation_5.Models
{
    public class Isi:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Person> People { get; set; } = []; 
    }
}
