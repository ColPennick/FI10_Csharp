namespace DatenbankBeziehungen.Data.Model
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation-Property
        public List<Course> Courses { get; set; }

        // Konstruktor zum Erstellen von leeren Listen, damit diese automatisch geladen werden können
        public Teacher()
        {
            Courses = new List<Course>();
        }

    }
}
