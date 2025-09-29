using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class Author
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //relational properties
        public virtual List<Article> Articles { get; set; } 
    }
}
