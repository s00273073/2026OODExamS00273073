using System;
using _2026OODExamS00273073.Properties;

namespace _2026OODExamS00273073
{
    public class TrainingSession
    {
        public int SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; }
        public int DurationMinutes { get; set; }
        public string CoachNotes { get; set; }

        // Foreign key to Member
        public int MemberId { get; set; }

        // Navigation property back to Member
        public Member Member { get; set; }


        //This woulnt work no matter where i put it
        //#region Create Training Sessions
        //TrainingSession session1 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 24, 18, 30, 0),
        //    SessionType = "Strength",
        //    DurationMinutes = 60,
        //    CoachNotes = "Good session – strong progress on squat depth. Monitor left knee.",
        //   // MemberId = member1.MemberId
        //};

        //TrainingSession session2 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 26, 7, 0, 0),
        //    SessionType = "Cardio",
        //    DurationMinutes = 45,
        //    CoachNotes = "5km time trial followed by interval work. Best 5km time to date.",
        //   // MemberId = member1.MemberId
        //};


        //// Sessions for Ciarán Murphy
        //TrainingSession session3 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 25, 17, 0, 0),
        //    SessionType = "Skills",
        //    DurationMinutes = 75,
        //    CoachNotes = "First session back after injury. Took it easy – good attitude.",
        //   // MemberId = member2.MemberId
        //};

        //TrainingSession session4 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 27, 17, 0, 0),
        //    SessionType = "Strength",
        //    DurationMinutes = 45,
        //    CoachNotes = "Light weights, focus on form. Progress from last session.",
        //   // MemberId = member2.MemberId
        //};

        //// Sessions for Fiona Walsh
        //TrainingSession session5 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 23, 9, 0, 0),
        //    SessionType = "Recovery",
        //    DurationMinutes = 30,
        //    CoachNotes = "Stretching and mobility work. Essential after Sunday's match.",
        //   // MemberId = member3.MemberId
        //};

        //TrainingSession session6 = new TrainingSession
        //{
        //    SessionDate = new DateTime(2026, 3, 29, 10, 0, 0),
        //    SessionType = "Match",
        //    DurationMinutes = 90,
        //    CoachNotes = "Strong performance throughout. Led by example in the second half.",
        //   // MemberId = member3.MemberId
        //};
    }
}

