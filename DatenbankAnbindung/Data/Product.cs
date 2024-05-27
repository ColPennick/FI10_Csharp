using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace DatenbankAnbindung.Data
{
    public class Product
    {

        public int Id { get; set; }

        //Soll der Primärschlüssel anders als "Id" lauten, so muss
        // ein [Key] über dieser Eigenschaft stehen
        //[Key]
        //public int ProductId { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }
    }
}
