namespace ProductReference.Shared.Entities;

public class Category : AuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UniqueNameInUrl { get; set; } = string.Empty;
    public List<Product> Products = [];
}