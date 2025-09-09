namespace wattpad.Models;

public class Fanfic
{   
    public Guid FanficId { get; set; }
    public string Title { get; set; }
    public string Text { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }

    public Guid ListId { get; set; }
    public List List { get; set; }
}