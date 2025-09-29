using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Models
{
    public class Actor
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        //relatioanal properties
        public virtual List<MovieActor> MovieActors { get; set; }
    }
}
