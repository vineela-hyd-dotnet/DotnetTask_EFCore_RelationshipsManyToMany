using DotnetTask_EFCore_RelationshipsManyToMany.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo.Models
{
    [PrimaryKey(nameof(BookId), nameof(OrderId))]
    public class BookOrder
    {
        [Key]
        public int BookId { get; set; }
        public Book Book { get; set; }
        [Key]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int Quantity { get; set; }
    }
}
