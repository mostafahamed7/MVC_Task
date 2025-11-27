using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DAL.Entities
{
    public class ModelBase<TKey>
    {
        public TKey ID { get; set; }
        
    }
}
