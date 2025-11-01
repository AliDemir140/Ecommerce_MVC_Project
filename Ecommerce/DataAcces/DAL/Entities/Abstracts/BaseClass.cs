using DataAccess.Entities.Enums;
using DataAccess.Utils;

namespace DataAccess.Entities.Abstracts
{
    public class BaseClass
    {
        protected BaseClass()
        {
            MasterId = Guid.NewGuid();
            CreatedDate = DateTime.Now;
            ComputerName = System.Environment.MachineName;

            IpAddress = IpAddressFinder.GetHostName();
        }
        public int ID { get; set; }
        public Guid MasterId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ComputerName { get; set; }
        public string ModifiedComputerName { get; set; }
        public string IpAddress { get; set; }
        public DataStatus DataStatus { get; set; }

    }
}
