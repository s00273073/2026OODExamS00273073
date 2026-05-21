using System.Data.Entity;
using _2026OODExamS00273073;
using _2026OODExamS00273073.Properties;

namespace _2026OODExamS00273073.Data
{
    public class ClubData : DbContext
    {
       
        public ClubData()
            : base("OODExam_<Alex_O'Donnell>")
        {
        }

        // DbSets for Code First
        public DbSet<Member> Members { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Member (1) -> TrainingSession (many)
            modelBuilder.Entity<Member>()
                .HasMany(m => m.TrainingSessions)
                .WithRequired(ts => ts.Member)
                .HasForeignKey(ts => ts.MemberId);

            base.OnModelCreating(modelBuilder);
        }
    }
}