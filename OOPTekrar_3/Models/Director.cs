using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Models
{
    public class Director
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //relational properties
        public virtual List<Movie> Movies { get; set; }
    }
}
