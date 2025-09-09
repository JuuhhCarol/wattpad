namespace wattpad.Models;


public class User 
{  
    public Guid UserId { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string ProfileBio { get; set; }
    public DateTime CriationDate { get; set; }
    public ICollection<Fanfic> Fanfics { get; set; }
    public ICollection<List> Lists { get; set; }
}