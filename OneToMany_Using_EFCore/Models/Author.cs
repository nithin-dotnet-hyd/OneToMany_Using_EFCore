using System.ComponentModel.DataAnnotations;

namespace OneToMany_Using_EFCore.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        // one-to-many navigation
        public List<Book> Books { get; set; } = new();
    }
}
