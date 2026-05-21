using System;
using System.Collections.Generic;
using _2026OODExamS00273073;

namespace _2026OODExamS00273073.Properties
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        public string MembershipType { get; set; }

        // One-to-many: a Member can have many TrainingSession entries
        public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();


        private static List<Member> members = new List<Member>();
        
            Member member1 = new Member
            {
                FirstName = "Niamh",
                Surname = "Kelly",
                DateOfBirth = new DateTime(1998, 3, 14),
                ContactNumber = "087 333 4455",
                MembershipType = "Senior"
            };

            Member member2 = new Member
            {
                FirstName = "Ciarán",
                Surname = "Murphy",
                DateOfBirth = new DateTime(2005, 7, 22),
                ContactNumber = "083 444 5566",
                MembershipType = "Junior"
            };

            Member member3 = new Member
            {
                FirstName = "Fiona",
                Surname = "Walsh",
                DateOfBirth = new DateTime(1975, 11, 5),
                ContactNumber = "089 555 6677",
                MembershipType = "Veteran"
            };

    
        
    }
}
