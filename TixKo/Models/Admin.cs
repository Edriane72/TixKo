namespace TixKo.Models;

public class Admin
{
    public int AdminId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int CampusId { get; set; }
    public Campus? Campus { get; set; }

    public string FullName { get; set; } = string.Empty;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}