namespace PolestarArenden.Domain.Entities;

// En verkstad som skickar in ärenden.
public class Workshop
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";

    public List<User> Users { get; set; } = new();
}
