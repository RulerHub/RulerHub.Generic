namespace RulerHub.Generic.Entities;

[Index(nameof(Name))]
[Index(nameof(CreatedAt))]
public class Items : IEntity
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
}