using System;
using System.Collections.Generic;
using ChemLens.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.DAL;

public partial class ChemLensDbContext : DbContext
{
    public ChemLensDbContext(DbContextOptions<ChemLensDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<FeedbackSurvey> FeedbackSurveys { get; set; }

    public virtual DbSet<AssessmentBatch> AssessmentBatches { get; set; }

    public virtual DbSet<Flashcard> Flashcards { get; set; }

    public virtual DbSet<GameTemplatePreset> GameTemplatePresets { get; set; }

    public virtual DbSet<KnowledgeEntry> KnowledgeEntries { get; set; }

    public virtual DbSet<EntryTypeDefinition> EntryTypeDefinitions { get; set; }

    public virtual DbSet<LearningLog> LearningLogs { get; set; }

    public virtual DbSet<LearningModule> LearningModules { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<LessonEntry> LessonEntries { get; set; }

    public virtual DbSet<ModuleLesson> ModuleLessons { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<QuizAttempt> QuizAttempts { get; set; }

    public virtual DbSet<QuizQuestion> QuizQuestions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<StudentSession> StudentSessions { get; set; }

    public virtual DbSet<StudyGroup> StudyGroups { get; set; }

    public virtual DbSet<StudyGroupMember> StudyGroupMembers { get; set; }

    public virtual DbSet<Topic> Topics { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPermission> UserPermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EntryTypeDefinition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("entry_types_pkey");
            entity.ToTable("entry_types");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Key).HasMaxLength(64).HasColumnName("key");
            entity.Property(e => e.LabelVi).HasMaxLength(128).HasColumnName("label_vi");
            entity.Property(e => e.LabelEn).HasMaxLength(128).HasColumnName("label_en");
            entity.Property(e => e.Icon).HasMaxLength(64).HasColumnName("icon");
            entity.Property(e => e.Color).HasMaxLength(32).HasColumnName("color");
            entity.Property(e => e.SchemaTemplateJson).HasColumnName("schema_template_json").HasColumnType("jsonb");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsPublished).HasDefaultValue(false).HasColumnName("is_published");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("updated_at");
            entity.HasIndex(e => e.Key).IsUnique();
        });

        modelBuilder.Entity<AssessmentBatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("assessment_batches_pkey");
            entity.ToTable("assessment_batches");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasMaxLength(256).HasColumnName("name");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("updated_at");
            entity.HasOne(e => e.Topic).WithMany().HasForeignKey(e => e.TopicId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Lesson).WithMany().HasForeignKey(e => e.LessonId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.OwnerUser).WithMany().HasForeignKey(e => e.OwnerUserId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FeedbackSurvey>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("feedback_surveys_pkey");

            entity.ToTable("feedback_surveys");

            entity.HasIndex(e => new { e.UserId, e.SubmittedAt }, "ix_feedback_surveys_user_submitted");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BilingualClarityRating).HasColumnName("bilingual_clarity_rating");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.EngagementRating).HasColumnName("engagement_rating");
            entity.Property(e => e.ProvisionedByUserId).HasColumnName("provisioned_by_user_id");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("submitted_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.VisualHelpfulRating).HasColumnName("visual_helpful_rating");

            entity.HasOne(d => d.ProvisionedByUser).WithMany(p => p.FeedbackSurveyProvisionedByUsers)
                .HasForeignKey(d => d.ProvisionedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("feedback_surveys_provisioned_by_user_id_fkey");

            entity.HasOne(d => d.Session).WithMany(p => p.FeedbackSurveys)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("feedback_surveys_session_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.FeedbackSurveyUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("feedback_surveys_user_id_fkey");
        });

        modelBuilder.Entity<Flashcard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("flashcards_pkey");

            entity.ToTable("flashcards");

            entity.HasIndex(e => e.LessonId, "ix_flashcards_lesson");

            entity.HasIndex(e => new { e.LessonId, e.KnowledgeEntryId }, "ux_flashcards_lesson_entry")
                .IsUnique()
                .HasFilter("((lesson_id IS NOT NULL) AND (knowledge_entry_id IS NOT NULL))");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BackEn).HasColumnName("back_en");
            entity.Property(e => e.BackVi).HasColumnName("back_vi");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.FrontEn).HasColumnName("front_en");
            entity.Property(e => e.FrontVi).HasColumnName("front_vi");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.KnowledgeEntryId).HasColumnName("knowledge_entry_id");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.MediaJson)
                .HasColumnType("jsonb")
                .HasColumnName("media_json");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.KnowledgeEntry).WithMany(p => p.Flashcards)
                .HasForeignKey(d => d.KnowledgeEntryId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("flashcards_knowledge_entry_id_fkey");

            entity.HasOne(d => d.Lesson).WithMany(p => p.Flashcards)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("flashcards_lesson_id_fkey");
        });

        modelBuilder.Entity<KnowledgeEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("knowledge_entries_pkey");

            entity.ToTable("knowledge_entries");

            entity.HasIndex(e => e.ExtraDataJson, "ix_knowledge_entries_extra_json_gin").HasMethod("gin");

            entity.HasIndex(e => new { e.EntryType, e.IsPublished }, "ix_knowledge_entries_type_published");

            entity.HasIndex(e => e.Slug, "knowledge_entries_slug_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EntryType)
                .HasMaxLength(32)
                .HasColumnName("entry_type");
            entity.Property(e => e.ExtraDataJson)
                .HasColumnType("jsonb")
                .HasColumnName("extra_data_json");
            entity.Property(e => e.Formula)
                .HasMaxLength(128)
                .HasColumnName("formula");
            entity.Property(e => e.ImageUrl).HasColumnName("image_url");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.Slug)
                .HasMaxLength(256)
                .HasColumnName("slug");
            entity.Property(e => e.SummaryEn).HasColumnName("summary_en");
            entity.Property(e => e.SummaryVi).HasColumnName("summary_vi");
            entity.Property(e => e.TitleEn)
                .HasMaxLength(256)
                .HasColumnName("title_en");
            entity.Property(e => e.TitleVi)
                .HasMaxLength(256)
                .HasColumnName("title_vi");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.VideoEmbedUrl).HasColumnName("video_embed_url");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.KnowledgeEntries)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("knowledge_entries_author_user_id_fkey");
        });

        modelBuilder.Entity<LearningLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("learning_logs_pkey");

            entity.ToTable("learning_logs");

            entity.HasIndex(e => e.LessonId, "ix_learning_logs_lesson");

            entity.HasIndex(e => new { e.SessionId, e.OccurredAt }, "ix_learning_logs_session_occurred");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InteractionType)
                .HasMaxLength(32)
                .HasColumnName("interaction_type");
            entity.Property(e => e.KnowledgeEntryId).HasColumnName("knowledge_entry_id");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.MetadataJson)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("metadata_json");
            entity.Property(e => e.OccurredAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("occurred_at");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.KnowledgeEntry).WithMany(p => p.LearningLogs)
                .HasForeignKey(d => d.KnowledgeEntryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("learning_logs_knowledge_entry_id_fkey");

            entity.HasOne(d => d.Lesson).WithMany(p => p.LearningLogs)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("learning_logs_lesson_id_fkey");

            entity.HasOne(d => d.Session).WithMany(p => p.LearningLogs)
                .HasForeignKey(d => d.SessionId)
                .HasConstraintName("learning_logs_session_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.LearningLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("learning_logs_user_id_fkey");
        });

        modelBuilder.Entity<LearningModule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("learning_modules_pkey");

            entity.ToTable("learning_modules");

            entity.HasIndex(e => e.Slug, "learning_modules_slug_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.Slug)
                .HasMaxLength(256)
                .HasColumnName("slug");
            entity.Property(e => e.SummaryEn).HasColumnName("summary_en");
            entity.Property(e => e.SummaryVi).HasColumnName("summary_vi");
            entity.Property(e => e.TitleEn)
                .HasMaxLength(256)
                .HasColumnName("title_en");
            entity.Property(e => e.TitleVi)
                .HasMaxLength(256)
                .HasColumnName("title_vi");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Topic).WithMany(p => p.LearningModules)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("learning_modules_topic_id_fkey");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("lessons_pkey");

            entity.ToTable("lessons");

            entity.HasIndex(e => e.AuthorUserId, "ix_lessons_author");

            entity.HasIndex(e => e.StepsJson, "ix_lessons_steps_json_gin").HasMethod("gin");

            entity.HasIndex(e => new { e.TopicId, e.IsPublished }, "ix_lessons_topic_published");

            entity.HasIndex(e => e.VisualSceneJson, "ix_lessons_visual_scene_json_gin").HasMethod("gin");

            entity.HasIndex(e => e.Slug, "lessons_slug_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AnalogyJson)
                .HasColumnType("jsonb")
                .HasColumnName("analogy_json");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.MediaJson)
                .HasColumnType("jsonb")
                .HasColumnName("media_json");
            entity.Property(e => e.ContentBlocksJson)
                .HasColumnType("jsonb")
                .HasColumnName("content_blocks_json");
            entity.Property(e => e.Slug)
                .HasMaxLength(256)
                .HasColumnName("slug");
            entity.Property(e => e.StepsJson)
                .HasColumnType("jsonb")
                .HasColumnName("steps_json");
            entity.Property(e => e.SummaryEn).HasColumnName("summary_en");
            entity.Property(e => e.SummaryVi).HasColumnName("summary_vi");
            entity.Property(e => e.TitleEn)
                .HasMaxLength(256)
                .HasColumnName("title_en");
            entity.Property(e => e.TitleVi)
                .HasMaxLength(256)
                .HasColumnName("title_vi");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.VisualSceneJson)
                .HasColumnType("jsonb")
                .HasColumnName("visual_scene_json");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("lessons_author_user_id_fkey");

            entity.HasOne(d => d.Topic).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.TopicId)
                .HasConstraintName("lessons_topic_id_fkey");
        });

        modelBuilder.Entity<LessonEntry>(entity =>
        {
            entity.HasKey(e => new { e.LessonId, e.KnowledgeEntryId }).HasName("lesson_entries_pkey");

            entity.ToTable("lesson_entries");

            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.KnowledgeEntryId).HasColumnName("knowledge_entry_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");

            entity.HasOne(d => d.KnowledgeEntry).WithMany(p => p.LessonEntries)
                .HasForeignKey(d => d.KnowledgeEntryId)
                .HasConstraintName("lesson_entries_knowledge_entry_id_fkey");

            entity.HasOne(d => d.Lesson).WithMany(p => p.LessonEntries)
                .HasForeignKey(d => d.LessonId)
                .HasConstraintName("lesson_entries_lesson_id_fkey");
        });

        modelBuilder.Entity<ModuleLesson>(entity =>
        {
            entity.HasKey(e => new { e.LearningModuleId, e.LessonId }).HasName("module_lessons_pkey");

            entity.ToTable("module_lessons");

            entity.Property(e => e.LearningModuleId).HasColumnName("learning_module_id");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayOrder).HasColumnName("display_order");

            entity.HasOne(d => d.LearningModule).WithMany(p => p.ModuleLessons)
                .HasForeignKey(d => d.LearningModuleId)
                .HasConstraintName("module_lessons_learning_module_id_fkey");

            entity.HasOne(d => d.Lesson).WithMany(p => p.ModuleLessons)
                .HasForeignKey(d => d.LessonId)
                .HasConstraintName("module_lessons_lesson_id_fkey");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("permissions_pkey");

            entity.ToTable("permissions");

            entity.HasIndex(e => e.Key, "permissions_key_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DescriptionEn).HasColumnName("description_en");
            entity.Property(e => e.DescriptionVi).HasColumnName("description_vi");
            entity.Property(e => e.Key)
                .HasMaxLength(128)
                .HasColumnName("key");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quiz_attempts_pkey");

            entity.ToTable("quiz_attempts");

            entity.HasIndex(e => new { e.LessonId, e.AssessmentStage }, "ix_quiz_attempts_lesson_stage");

            entity.HasIndex(e => new { e.TopicId, e.AssessmentStage }, "ix_quiz_attempts_topic_stage");

            entity.HasIndex(e => new { e.UserId, e.SubmittedAt }, "ix_quiz_attempts_user_submitted");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AssessmentStage)
                .HasMaxLength(16)
                .HasColumnName("assessment_stage");
            entity.Property(e => e.BatchId).HasColumnName("batch_id");
            entity.Property(e => e.CorrectCount).HasColumnName("correct_count");
            entity.Property(e => e.DurationSeconds).HasColumnName("duration_seconds");
            entity.Property(e => e.FeedbackText).HasColumnName("feedback_text");
            entity.Property(e => e.IsCorrect).HasColumnName("is_correct");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.QuizQuestionId).HasColumnName("quiz_question_id");
            entity.Property(e => e.Score)
                .HasPrecision(7, 2)
                .HasColumnName("score");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.SubmittedAnswerJson)
                .HasColumnType("jsonb")
                .HasColumnName("submitted_answer_json");
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("submitted_at");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.TotalQuestions).HasColumnName("total_questions");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Lesson).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("quiz_attempts_lesson_id_fkey");

            entity.HasOne(d => d.QuizQuestion).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.QuizQuestionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("quiz_attempts_quiz_question_id_fkey");

            entity.HasOne(d => d.Session).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("quiz_attempts_session_id_fkey");

            entity.HasOne(d => d.Topic).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("quiz_attempts_topic_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("quiz_attempts_user_id_fkey");
        });

        modelBuilder.Entity<QuizQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("quiz_questions_pkey");

            entity.ToTable("quiz_questions");

            entity.HasIndex(e => e.CorrectAnswerJson, "ix_quiz_correct_answer_json_gin").HasMethod("gin");

            entity.HasIndex(e => e.InteractionConfigJson, "ix_quiz_interaction_config_json_gin").HasMethod("gin");

            entity.HasIndex(e => new { e.LessonId, e.IsPublished }, "ix_quiz_questions_lesson_stage_parent");

            entity.HasIndex(e => new { e.TopicId, e.IsPublished }, "ix_quiz_questions_topic_published");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CorrectAnswerJson)
                .HasColumnType("jsonb")
                .HasColumnName("correct_answer_json");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Difficulty)
                .HasMaxLength(32)
                .HasColumnName("difficulty");
            entity.Property(e => e.FeedbackEn).HasColumnName("feedback_en");
            entity.Property(e => e.FeedbackVi).HasColumnName("feedback_vi");
            entity.Property(e => e.HintEn).HasColumnName("hint_en");
            entity.Property(e => e.HintVi).HasColumnName("hint_vi");
            entity.Property(e => e.InteractionConfigJson)
                .HasColumnType("jsonb")
                .HasColumnName("interaction_config_json");
            entity.Property(e => e.InteractionType)
                .HasMaxLength(32)
                .HasColumnName("interaction_type");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.LessonId).HasColumnName("lesson_id");
            entity.Property(e => e.Points)
                .HasDefaultValue(1)
                .HasColumnName("points");
            entity.Property(e => e.PromptEn).HasColumnName("prompt_en");
            entity.Property(e => e.PromptVi).HasColumnName("prompt_vi");
            entity.Property(e => e.TopicId).HasColumnName("topic_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.QuizQuestions)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("quiz_questions_author_user_id_fkey");

            entity.HasOne(d => d.Lesson).WithMany(p => p.QuizQuestions)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("quiz_questions_lesson_id_fkey");

            entity.HasOne(d => d.Topic).WithMany(p => p.QuizQuestions)
                .HasForeignKey(d => d.TopicId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("quiz_questions_topic_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DescriptionEn).HasColumnName("description_en");
            entity.Property(e => e.DescriptionVi).HasColumnName("description_vi");
            entity.Property(e => e.Name)
                .HasMaxLength(32)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }).HasName("role_permissions_pkey");

            entity.ToTable("role_permissions");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("role_permissions_permission_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("role_permissions_role_id_fkey");
        });

        modelBuilder.Entity<StudentSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("student_sessions_pkey");

            entity.ToTable("student_sessions");

            entity.HasIndex(e => e.UserId, "ix_student_sessions_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.EndedAt).HasColumnName("ended_at");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.IsGuest).HasColumnName("is_guest");
            entity.Property(e => e.LanguageCode)
                .HasMaxLength(5)
                .HasDefaultValueSql("'vi'::character varying")
                .HasColumnName("language_code");
            entity.Property(e => e.StartedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("started_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.StudentSessions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("student_sessions_user_id_fkey");
        });

        modelBuilder.Entity<StudyGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("study_groups_pkey");

            entity.ToTable("study_groups");

            entity.HasIndex(e => e.Name, "study_groups_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.DescriptionEn).HasColumnName("description_en");
            entity.Property(e => e.DescriptionVi).HasColumnName("description_vi");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .HasColumnName("name");
            entity.Property(e => e.OwnerUserId).HasColumnName("owner_user_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.StudyGroups)
                .HasForeignKey(d => d.OwnerUserId)
                .HasConstraintName("study_groups_owner_user_id_fkey");
        });

        modelBuilder.Entity<StudyGroupMember>(entity =>
        {
            entity.HasKey(e => new { e.StudyGroupId, e.UserId }).HasName("study_group_members_pkey");

            entity.ToTable("study_group_members");

            entity.HasIndex(e => e.UserId, "ix_study_group_members_user");

            entity.Property(e => e.StudyGroupId).HasColumnName("study_group_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("joined_at");

            entity.HasOne(d => d.StudyGroup).WithMany(p => p.StudyGroupMembers)
                .HasForeignKey(d => d.StudyGroupId)
                .HasConstraintName("study_group_members_study_group_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.StudyGroupMembers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("study_group_members_user_id_fkey");
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("topics_pkey");

            entity.ToTable("topics");

            entity.HasIndex(e => new { e.Grade, e.IsPublished }, "ix_topics_grade_published");

            entity.HasIndex(e => e.Slug, "topics_slug_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.IsPublished).HasColumnName("is_published");
            entity.Property(e => e.Slug)
                .HasMaxLength(256)
                .HasColumnName("slug");
            entity.Property(e => e.SummaryEn).HasColumnName("summary_en");
            entity.Property(e => e.SummaryVi).HasColumnName("summary_vi");
            entity.Property(e => e.TitleEn)
                .HasMaxLength(256)
                .HasColumnName("title_en");
            entity.Property(e => e.TitleVi)
                .HasMaxLength(256)
                .HasColumnName("title_vi");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.CreatedByUserId, "ix_users_created_by_user_id");
            entity.HasIndex(e => e.BatchId, "ix_users_batch_id");

            entity.HasIndex(e => e.RoleId, "ix_users_role_id");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.StudentCode, "users_student_code_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.BatchId).HasColumnName("batch_id");
            entity.Property(e => e.Email)
                .HasMaxLength(256)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(256)
                .HasColumnName("full_name");
            entity.Property(e => e.Grade).HasColumnName("grade");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.TokenVersion)
                .HasDefaultValue(0L)
                .HasColumnName("token_version");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.StudentCode)
                .HasMaxLength(64)
                .HasColumnName("student_code");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(64)
                .HasColumnName("username");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.InverseCreatedByUser)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_created_by_user_id_fkey");

            entity.HasOne(d => d.Batch).WithMany(p => p.Users)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_batch_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        modelBuilder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.PermissionId }).HasName("user_permissions_pkey");

            entity.ToTable("user_permissions");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.GrantedByUserId).HasColumnName("granted_by_user_id");
            entity.Property(e => e.IsGranted)
                .HasDefaultValue(true)
                .HasColumnName("is_granted");

            entity.HasOne(d => d.GrantedByUser).WithMany(p => p.UserPermissionGrantedByUsers)
                .HasForeignKey(d => d.GrantedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("user_permissions_granted_by_user_id_fkey");

            entity.HasOne(d => d.Permission).WithMany(p => p.UserPermissions)
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("user_permissions_permission_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserPermissionUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_permissions_user_id_fkey");
        });

        modelBuilder.Entity<GameTemplatePreset>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("game_template_presets_pkey");
            entity.ToTable("game_template_presets");
            entity.HasIndex(e => e.PresetKey, "game_template_presets_preset_key_key").IsUnique();
            entity.HasIndex(e => new { e.InteractionType, e.IsPublished }, "ix_game_template_presets_type_published");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PresetKey).HasMaxLength(64).HasColumnName("preset_key");
            entity.Property(e => e.NameVi).HasMaxLength(256).HasColumnName("name_vi");
            entity.Property(e => e.NameEn).HasMaxLength(256).HasColumnName("name_en");
            entity.Property(e => e.InteractionType).HasMaxLength(32).HasColumnName("interaction_type");
            entity.Property(e => e.ConfigJson).HasColumnType("jsonb").HasColumnName("config_json");
            entity.Property(e => e.AnswerJson).HasColumnType("jsonb").HasColumnName("answer_json");
            entity.Property(e => e.IsPublished).HasDefaultValue(true).HasColumnName("is_published");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
