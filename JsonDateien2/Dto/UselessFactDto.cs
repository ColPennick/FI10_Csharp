using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JsonDateien2.Dto
{
    public class UselessFactDto
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public string Source { get; set; }

        [JsonPropertyName("source_url")]
        public string SourceUrl { get; set; }
        public string Language { get; set; }
        public string Permalink { get; set; }
    }
}
