namespace AT_SistemaTuristico.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public int CapacidadeMaxima { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataInicio { get; set; }
        public virtual ICollection<Destino> Destinos { get; set; } = new List<Destino>();
    }
}
