namespace ModularMonolith.SharedKernel.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }

    protected BaseEntity() { }

    protected void MarkUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
