namespace wattpad.models;

public class List
{   public Guid ListId { get; set; }
    public string Title { get; set; }
    public DateTime DateModification { get; set;}
    public int UserId { get; set; }
    public User User { get; set; }
    public ICollection<Fanfic> Fanfics { get; set; } 
    public ICollection<Fanfic> fanfics { get; set; } 
}