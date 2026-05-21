using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OODExam_AlexO_Donnell
{
    // Code First DbContext for the OOD Exam database
    public class ClubData : DbContext
    {
        // Database name exactly as requested
        public ClubData()
            : base("OODExam_<Alex_O'Donnell>")
        {
        }

        // DbSets for Code First
        public DbSet<Member> Members { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure Member (1) -> TrainingSession (many)
            modelBuilder.Entity<Member>()
                .HasMany(m => m.TrainingSessions)
                .WithRequired(ts => ts.Member)
                .HasForeignKey(ts => ts.MemberId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
