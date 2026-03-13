using Newtonsoft.Json;

namespace MvcCoreN8NExample.Models
{
    public class Response
    {
        [JsonProperty("comas")]
        public string DatosBrutos { get; set; }

        [JsonProperty("imagenes")]
        public List<string> Imagenes { get; set; }
    }
}
