using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class ArticleComment
    {
        public int CommentId { get; set; }
        public int ArticleId { get; set; }

        //relational properties
        public virtual Comment Comment { get; set; }
        public virtual Article Article { get; set; } 
    }
}
