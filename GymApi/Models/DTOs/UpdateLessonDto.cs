namespace GymApi.Models.DTOs
{
    public class UpdateLessonDto
    {
        public string Name { get; set; } = null!;

        public string Trainer { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
        public Guid MemberId { get; set; }
    }
}
