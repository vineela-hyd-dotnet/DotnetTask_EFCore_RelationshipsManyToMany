using ManyToManyAPI_Demo.Models;
using System.ComponentModel.DataAnnotations;

namespace DotnetTask_EFCore_RelationshipsManyToMany.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        public string Title { get; set; }

        [Required]
        [Range(0, (double)decimal.MaxValue)]

        public decimal Price { get; set; }

        public ICollection<BookOrder> Orders { get; set; } = new List<BookOrder>();
    }
}
