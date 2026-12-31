namespace ProductReference.Shared.Entities;

public class Product : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UniqueNameInUrl { get; set; } = string.Empty;
    public string[] ImageUrls { get; set; } = [];
    public string Description { get; set; } = string.Empty;
    public List<Property> Properties { get; set; } = [];
}
