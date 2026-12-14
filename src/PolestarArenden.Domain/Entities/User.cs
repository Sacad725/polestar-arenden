namespace PolestarArenden.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }

    // Bara för rollen Workshop. Handläggare och teamledare har ingen verkstad.
    public int? WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
}
