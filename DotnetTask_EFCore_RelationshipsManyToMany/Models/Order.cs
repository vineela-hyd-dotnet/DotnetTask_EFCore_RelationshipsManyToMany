using ManyToManyAPI_Demo.Models;
using System.ComponentModel.DataAnnotations;

namespace DotnetTask_EFCore_RelationshipsManyToMany.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public string CustomerName { get; set; }
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        public ICollection<BookOrder> Books { get; set; } = new List<BookOrder>();
       
    }
}
