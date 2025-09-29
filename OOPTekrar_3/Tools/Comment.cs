using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class Comment
    {
        public string Content { get; set; }

        //relational properties
        public virtual List<ArticleComment> ArticleComments { get; set; } 
    }
}
