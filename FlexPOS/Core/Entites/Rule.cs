using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexPOS.Core.Entites
{
    [Table("Rules")]
    public class Rule: IEntity
    {
        public Rule()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }

        public Guid? TenantId { get; set; }

        public string Code { get; set; }  
        public string Name { get; set; }  
        public bool Value { get; set; }   

        public DateTime UpdatedAt { get; set; }
    }
}
