using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class Category
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }

        //relational properties
        public virtual List<Article> Articles { get; set; }
    }
}
