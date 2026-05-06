namespace DemoMVC.Models
{
    public class StudentModel
    {
        public int Id { get; set; }

        public required string Name { get; set; }  // mandatory field

        public int Age { get; set; }
    }
}
