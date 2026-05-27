using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShootAndKrol.Data
{
    public class Review
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string Text { get; set; }
        public string FreezeVisibility { get; set; }
    }
}