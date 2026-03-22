namespace SmartAuto.Models.Entities;

public class BaseEntity
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDelete { get; set; } = false;
    public long? CreatedBy { get; set; }
    public long? UpdatedBy { get; set; }

}
