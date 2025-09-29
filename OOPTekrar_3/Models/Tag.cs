using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Models
{
    public class Tag
    {
        public string TagName { get; set; }

        //relational properties
        public virtual List<MovieTag> MovieTags { get; set; } 
    }
}
