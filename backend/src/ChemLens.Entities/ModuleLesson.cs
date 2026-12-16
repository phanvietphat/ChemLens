using System;
using System.Collections.Generic;

namespace ChemLens.Entities;

public partial class ModuleLesson
{
    public long LearningModuleId { get; set; }

    public long LessonId { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual LearningModule LearningModule { get; set; } = null!;

    public virtual Lesson Lesson { get; set; } = null!;
}
