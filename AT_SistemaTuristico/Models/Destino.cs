namespace AT_SistemaTuristico.Models
{
    public class Destino
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;

        // PARA O EXERCÍCIO 12
        public bool isDeleted { get; set; } = false;
    }
}
