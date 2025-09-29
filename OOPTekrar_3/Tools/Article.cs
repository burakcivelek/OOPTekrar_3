using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class Article
    {
        public string ArticleName { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int EditorId { get; set; } 

        //relational properties
        public virtual Category Category { get; set; }
        public virtual Author Author { get; set; }
        public virtual Editor Editor { get; set; }
        public virtual List<ArticleTag> ArticleTags { get; set; }
        public virtual List<ArticleComment> ArticleComments { get; set; } 
    }
}
