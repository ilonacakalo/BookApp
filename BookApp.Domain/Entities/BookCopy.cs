namespace BookApp.Domain.Entities;

public class BookCopy
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
