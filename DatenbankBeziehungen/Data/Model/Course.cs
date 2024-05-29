namespace DatenbankBeziehungen.Data.Model
{
    public class Course
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string RoomDesignation { get; set; }

        // Hier ist die Referenz auf den Fremdschlüssel
        public int TeacherId { get; set; }

        // "Nur" eine sogenannte Navigation-Property
        public Teacher Teacher { get; set; }

        public List<Student> Students { get; set; }

        public Course()
        {
            this.Students = new List<Student>();
        }
    }
}
