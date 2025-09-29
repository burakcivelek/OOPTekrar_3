using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTekrar_3.Tools
{
    public class ArticleTag
    {
        public int ArticleId { get; set; }
        public int TagId { get; set; }

        //relational properties
        public virtual Article Article { get; set; }
        public virtual Tag Tag { get; set; }

    }
}
