namespace RadzendDemo.Models
{
    // Mock model for student weekly schedule items.
    // Mirrors legacy ISMS timetable records: Day, Period/Time, Course, Teacher, Room.
    // Added StudentId to support filtering by selected student in the UI.
    public class ScheduleItem
    {
        public int StudentId { get; set; }
        public string Day { get; set; } = string.Empty;
        public string PeriodOrTime { get; set; } = string.Empty; // e.g., "Period 1" or "08:00 - 09:00"
        public string Subject { get; set; } = string.Empty;
        public string Teacher { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
    }
}