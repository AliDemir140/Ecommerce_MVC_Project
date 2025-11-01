using DataAccess.Entities.Abstracts;

namespace DataAccess.Entities.Concretes
{
    public class Category:BaseClass
    {
        public string CategoryName { get; set; }
        public string? Description { get; set; }
    }

}
