using DataAccess.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities.Abstracts
{
    internal interface IEntity<T>
    {
        public int ID { get; set; } 

        public T MasterId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ComputerName { get; set; }

        public string ModifiedComputerName { get; set; }

        public string IpAddress { get; set; }

        public DataStatus Status { get; set; }
    }
}
