namespace ProductReference.Shared.Entities;

public class Property : AuditableEntity
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public int KeyId { get; set; }
    public string Value { get; set; } = string.Empty;
    public string TabDisplayName { get; set; } = string.Empty;
    public string TabHtmlId { get; set; } = string.Empty;
}
