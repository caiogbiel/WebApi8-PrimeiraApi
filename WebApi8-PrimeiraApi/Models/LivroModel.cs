namespace WebApi8_PrimeiraApi.Models
{
    public class LivroModel
    {
        public int id { get; set; }
        public string Título { get; set; }
        public AutorModel Autor { get; set; }
    }
}
