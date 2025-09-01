using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;

namespace DataAccess.Entities
{
    public class CarCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } // Напр.: "Седан", "SUV", "Електрокар"
        public ICollection<Car> Cars { get; set; }
    }
}
