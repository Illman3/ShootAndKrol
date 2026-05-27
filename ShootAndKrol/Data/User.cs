using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShootAndKrol.Data
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public bool IsFrozen { get; set; }
        public string Login { get; set; }
    }
}