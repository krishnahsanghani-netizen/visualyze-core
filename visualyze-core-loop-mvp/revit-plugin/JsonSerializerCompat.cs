using System.Text.Json;

namespace System.Web.Script.Serialization
{
    internal sealed class JavaScriptSerializer
    {
        private static readonly JsonSerializerOptions DeserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly JsonSerializerOptions SerializeOptions = new JsonSerializerOptions();

        public int MaxJsonLength { get; set; } = int.MaxValue;

        public T Deserialize<T>(string input)
        {
            return JsonSerializer.Deserialize<T>(input, DeserializeOptions);
        }

        public string Serialize(object input)
        {
            return JsonSerializer.Serialize(input, SerializeOptions);
        }
    }
}
