using GymManagmentSystem.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Data.Models
{
    public class Trainer : GymUser
    {
        //hire date = created at base entity
        public Specialty Specialty { get; set; }
        #region relationships
        public ICollection<Session> Sessions { get; set; } = default!;
        #endregion
    }
}
