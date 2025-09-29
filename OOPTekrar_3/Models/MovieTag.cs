using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Models
{
    public class MovieTag
    {
        public int MovieId { get; set; }
        public int TagId { get; set; }

        //relational properties
        public virtual Movie Movie { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
