using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Identity;

namespace TCSOnlineExamPortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<StudentExamAttempt> StudentExamAttempts => Set<StudentExamAttempt>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();
    public DbSet<Result> Results => Set<Result>();
    public DbSet<CheatingLog> CheatingLogs => Set<CheatingLog>();
    public DbSet<PracticeAttempt> PracticeAttempts => Set<PracticeAttempt>();
    public DbSet<PracticeAnswer> PracticeAnswers => Set<PracticeAnswer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("ApplicationUser");
        builder.Entity<Subject>().HasKey(x => x.SubjectId);
        builder.Entity<Exam>().HasKey(x => x.ExamId);
        builder.Entity<Question>().HasKey(x => x.QuestionId);
        builder.Entity<StudentExamAttempt>().HasKey(x => x.AttemptId);
        builder.Entity<StudentAnswer>().HasKey(x => x.StudentAnswerId);
        builder.Entity<Result>().HasKey(x => x.ResultId);
        builder.Entity<CheatingLog>().HasKey(x => x.LogId);
        builder.Entity<PracticeAttempt>().HasKey(x => x.PracticeAttemptId);
        builder.Entity<PracticeAnswer>().HasKey(x => x.PracticeAnswerId);

        builder.Entity<Exam>()
            .HasOne(x => x.Subject)
            .WithMany(x => x.Exams)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Question>()
            .HasOne(x => x.Subject)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Question>()
            .HasOne(x => x.Exam)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<StudentExamAttempt>()
            .HasOne(x => x.Exam)
            .WithMany(x => x.Attempts)
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StudentExamAttempt>()
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<StudentAnswer>()
            .HasIndex(x => new { x.AttemptId, x.QuestionId })
            .IsUnique();

        builder.Entity<Result>()
            .HasIndex(x => x.AttemptId)
            .IsUnique();

        builder.Entity<PracticeAnswer>()
            .HasIndex(x => new { x.PracticeAttemptId, x.QuestionId })
            .IsUnique();

        builder.Entity<Exam>().Property(x => x.TotalMarks).HasPrecision(10, 2);
        builder.Entity<Exam>().Property(x => x.PassingMarks).HasPrecision(10, 2);
        builder.Entity<Question>().Property(x => x.Marks).HasPrecision(10, 2);
        builder.Entity<Question>().Property(x => x.NegativeMarks).HasPrecision(10, 2);
        builder.Entity<StudentExamAttempt>().Property(x => x.Score).HasPrecision(10, 2);
        builder.Entity<StudentExamAttempt>().Property(x => x.Percentage).HasPrecision(5, 2);
        builder.Entity<StudentAnswer>().Property(x => x.MarksAwarded).HasPrecision(10, 2);
        builder.Entity<Result>().Property(x => x.Score).HasPrecision(10, 2);
        builder.Entity<Result>().Property(x => x.Percentage).HasPrecision(5, 2);
        builder.Entity<PracticeAttempt>().Property(x => x.Score).HasPrecision(10, 2);
    }
}
