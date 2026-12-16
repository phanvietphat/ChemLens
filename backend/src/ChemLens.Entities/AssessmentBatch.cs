namespace ChemLens.Entities;

public partial class AssessmentBatch
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public long? TopicId { get; set; }
    public long? LessonId { get; set; }
    public short? Grade { get; set; }
    public long? OwnerUserId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Lesson? Lesson { get; set; }
    public virtual Topic? Topic { get; set; }
    public virtual User? OwnerUser { get; set; }
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
