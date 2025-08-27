using System.Text.Json.Serialization;

namespace WebApi8_PrimeiraApi.Models
{
    public class AutorModel
    {
        public int id { get; set; }
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        [JsonIgnore]
        public ICollection<LivroModel> Livros { get; set; }
    }
}
