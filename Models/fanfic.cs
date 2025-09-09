namespace wattpad.models;

public class Fanfic
{   
    public Guid FicId { get; set; }
    public string Title { get; set; }
    public string Text { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }

    public int ListId { get; set; }
    public List List { get; set; }
}