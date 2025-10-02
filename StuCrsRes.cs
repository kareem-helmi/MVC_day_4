namespace SchoolApp.Models
{
    public class StuCrsRes
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = new Student();

        public int CourseId { get; set; } = 0;
        public Course Course { get; set; } = new Course();

        public int Grade { get; set; }
    }
}
