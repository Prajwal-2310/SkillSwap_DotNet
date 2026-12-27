using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Skill> Skills { get; set; } = null!;
        public DbSet<UserSkill> UserSkills { get; set; } = null!;
        public DbSet<ExchangeRequest> ExchangeRequests { get; set; } = null!;
        public DbSet<LearningSession> LearningSessions { get; set; } = null!;
        public DbSet<Feedback> Feedbacks { get; set; } = null!;
        public DbSet<UserReport> UserReports { get; set; } = null!;
        public DbSet<AdminAuditLog> AdminAuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Skill>()
                        .HasIndex(s => s.Name)
                        .IsUnique();

            //UserSkill Relationships
            modelBuilder.Entity<UserSkill>().
                HasOne(us => us.User). //Each UserSkill Belongs to one User
                WithMany(u => u.UserSkills). //Each User can have many UserSkills
                HasForeignKey(us => us.UserId). //Has a foreign key in UserSkill that references the User
                OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserSkill>().
                HasOne(us => us.Skill). //Each UserSkill Belongs to one Skill
                WithMany(s => s.UserSkills). //Each Skill can have many UserSkills
                HasForeignKey(us => us.SkillId). //Has a foreign key in UserSkill that references the Skill
                OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserSkill>()
                        .HasIndex(us => new { us.UserId, us.SkillId, us.SkillType })
                        .IsUnique();

            //ExchangeRequest Relationships
            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(er => er.Sender) // Each ExchangeRequest has one Sender 
                .WithMany(u => u.SentRequests) // Each ApplicationUser can have many SentRequests
                .HasForeignKey(er => er.SenderId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(er => er.Receiver)// Each ExchangeRequest has one Receiver
                .WithMany(u => u.ReceivedRequests) // Each ApplicationUser can have many ReceivedRequests
                .HasForeignKey(er => er.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict); //

            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(er => er.OfferedSkill) // Each ExchangeRequest has one OfferedSkill
                .WithMany(s => s.OfferedInRequests) // Each Skill can be offered in many ExchangeRequests
                .HasForeignKey(er => er.OfferedSkillId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(er => er.RequestedSkill) // Each ExchangeRequest has one RequestedSkill
                .WithMany(s => s.RequestedInRequests) // Each Skill can be requested in many ExchangeRequests
                .HasForeignKey(er => er.RequestedSkillId)
                .OnDelete(DeleteBehavior.Restrict);

            //LearningSession Relationships
            modelBuilder.Entity<LearningSession>()
                .HasOne(ls => ls.CreatedByUser) // Each LearningSession has one CreatedByUser
                .WithMany(u => u.CreatedSessions) // Each ApplicationUser can have many CreatedSessions
                .HasForeignKey(ls => ls.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LearningSession>()
                .HasOne(ls => ls.ExchangeRequest) // Each LearningSession has one ExchangeRequest
                .WithMany(er => er.LearningSessions) // Each ExchangeRequest can have many LearningSessions
                .HasForeignKey(ls => ls.ExchangeRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            //Feedback Relationships

            modelBuilder.Entity<Feedback>()
                .HasOne(fb => fb.Reviewer)
                .WithMany(u => u.GivenFeedbacks)
                .HasForeignKey(fb => fb.ReviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(fb => fb.Reviewee)
                .WithMany(u => u.ReceivedFeedbacks)
                .HasForeignKey(fb => fb.RevieweeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(fb => fb.LearningSession)
                .WithMany(ls => ls.Feedbacks)
                .HasForeignKey(fb => fb.LearningSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(fb => fb.Skill)
                .WithMany(s => s.Feedbacks)
                .HasForeignKey(fb => fb.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(fb => fb.ExchangeRequest)
                .WithMany(er => er.Feedbacks)
                .HasForeignKey(fb => fb.ExchangeRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasIndex(f => new
                {
                    f.ReviewerId,
                    f.RevieweeId,
                    f.SkillId,
                    f.LearningSessionId
                }).IsUnique();

            //UserReport Relationships

            modelBuilder.Entity<UserReport>()
                .HasOne(ur => ur.Feedback)
                .WithMany(f => f.Reports)
                .HasForeignKey(ur => ur.FeedbackId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserReport>()
                .HasOne(fb => fb.ReportedByUser)
                .WithMany(ur => ur.SubmittedReports)
                .HasForeignKey(fb => fb.ReportedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            //AdminAuditLog Relationships

            modelBuilder.Entity<AdminAuditLog>()
                .HasOne(log => log.AdminUser)
                .WithMany(au => au.AdminAuditLogs)
                .HasForeignKey(log => log.AdminUserId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
