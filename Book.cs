using System.ComponentModel.DataAnnotations;

public class Book
{
    [Key]
    public string ISBN { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Author { get; set; }
    public string Description { get; set; }
}
