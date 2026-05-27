using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShootAndKrol.Data
{
    public class AuthorBookItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string GenreName { get; set; }
        public bool IsFrozen { get; set; }
        public string FreezeText
        {
            get
            {
                return IsFrozen
                    ? "Книга заморожена"
                    : "";
            }
        }
    }
}