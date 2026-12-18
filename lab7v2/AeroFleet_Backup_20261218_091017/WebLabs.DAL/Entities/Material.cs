namespace WebLabs.DAL.Entities;

public class Material
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Html { get; set; }

    public int DirectoryEntityId { get; set; }
    public DirectoryEntity? Directory { get; set; }
}
