namespace JuniorFootball.Domain.Entities;

public class Drill
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Repetitions { get; set; } // عدد التكرار (مثلا: 10 مرات)
    public string? VideoUrl { get; set; } // فيديو بيشرح التمرين بيتعمل إزاي
    public int OrderIndex { get; set; } // ترتيب التمرين جوه الجلسة (عشان الموبايل يعرضهم بالترتيب)

    // العلاقة بجلسة التدريب الأم
    public string TrainingSessionId { get; set; } = string.Empty;
    public virtual TrainingSession TrainingSession { get; set; } = null!;
}