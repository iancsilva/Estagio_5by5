namespace Universidade5by5.Models
{
    public class Registration
    {

        public int? ID { get; set; }
        public int Year { get; set; }
        public int Semester { get; set; }
        public string? Status { get; set; }
        public int FK_Student { get; set; }

        public Registration(int year, int semester, int fk_student, string? status = null, int? id = null)
        {
            ID = id;
            Year = year;
            Semester = semester;
            Status = status;
            FK_Student = fk_student;
        }

    }
}
