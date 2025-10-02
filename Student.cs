namespace SchoolApp.Models
{
    public class Student
    {
        public string Name { get; set; } = null!;
        public int Id { get; set; }
        public int Age { get; set; }
        public int DepartmentId { get; set; }

        public Department Department { get; set; } = new Department();

        public ICollection<Teacher> Teachers { get; set; } = new HashSet<Teacher>();
        public ICollection<StuCrsRes> StuCrsRes { get; set; } = new HashSet<StuCrsRes>();
    }
}
