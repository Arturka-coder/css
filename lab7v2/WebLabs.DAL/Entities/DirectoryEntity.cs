namespace WebLabs.DAL.Entities;

public class DirectoryEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Html { get; set; }

    public List<Material> Materials { get; set; } = new();
}
