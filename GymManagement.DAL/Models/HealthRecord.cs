using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Models
{
    public class HealthRecord : BaseEntity
    {
        public Decimal Height { get; set; }
        public Decimal Weight { get; set; }
        public string? Note { get; set; }
        public string BloodType { get; set; }

        // last updated = updated at base entity
    }
}
