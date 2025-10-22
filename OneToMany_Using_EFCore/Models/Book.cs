using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToMany_Using_EFCore.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required, StringLength(300)]
        public string Title { get; set; }

        // Foreign key
        public int AuthorId { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public Author Author { get; set; }
    }
}
