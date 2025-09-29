using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Models
{
    public class Movie
    {
        public string MovieName { get; set; }
        public int DirectorId { get; set; }
        public int CategoryId { get; set; } 

        //relational properties
        public virtual Director Director { get; set; }
        public virtual Category Category { get; set; }
        public virtual List<MovieActor> MovieActors { get; set; }
        public virtual List<MovieTag> MovieTags { get; set; } 

    }
}
