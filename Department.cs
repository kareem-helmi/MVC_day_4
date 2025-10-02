namespace SchoolApp.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MgrName { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public ICollection<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
