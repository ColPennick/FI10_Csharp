using System.Text.Json.Serialization; // Braucht man für die Annotation

namespace JsonDateien
{
    public class Popup
    {

        // Annotation nur notwendig, wenn der Bezeichner der C#-Eigenschaft sich unterscheidet von dem Key in der JSON
        [JsonPropertyName("menuitem")] // Bezeichner in der Json = menuitem (ohne "s")
        public List<MenuItem> MenuItems { get; set; }
    }
}
