using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace net_form.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionBank> QuestionBanks { get; set; }

    public virtual DbSet<QuestionEssayConfig> QuestionEssayConfigs { get; set; }

    public virtual DbSet<QuestionFeedback> QuestionFeedbacks { get; set; }

    public virtual DbSet<QuestionMatch> QuestionMatches { get; set; }

    public virtual DbSet<QuestionOption> QuestionOptions { get; set; }

    public virtual DbSet<QuestionType> QuestionTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Initial Catalog=CanvasQuestionBankDB;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__question__3213E83F27FCDCD2");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Points).HasDefaultValue(1m);
            entity.Property(e => e.Status).HasDefaultValue("inactive");

            entity.HasOne(d => d.Bank).WithMany(p => p.Questions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_questions_bank");

            entity.HasOne(d => d.Type).WithMany(p => p.Questions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_questions_type");
        });

        modelBuilder.Entity<QuestionBank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__question__3213E83F534930F9");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<QuestionEssayConfig>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__question__2EC215493AEB4B29");

            entity.Property(e => e.QuestionId).ValueGeneratedNever();
            entity.Property(e => e.AllowFileUpload).HasDefaultValue(false);

            entity.HasOne(d => d.Question).WithOne(p => p.QuestionEssayConfig)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_essay_question");
        });

        modelBuilder.Entity<QuestionFeedback>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__question__2EC215493032763C");

            entity.Property(e => e.QuestionId).ValueGeneratedNever();

            entity.HasOne(d => d.Question).WithOne(p => p.QuestionFeedback)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_feedback_question");
        });

        modelBuilder.Entity<QuestionMatch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__question__3213E83F531CA89C");

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionMatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_matches_question");
        });

        modelBuilder.Entity<QuestionOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__question__3213E83F0C6A5D64");

            entity.Property(e => e.IsCorrect).HasDefaultValue(false);

            entity.HasOne(d => d.Question).WithMany(p => p.QuestionOptions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_options_question");
        });

        modelBuilder.Entity<QuestionType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__question__3213E83FF5A9C629");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
