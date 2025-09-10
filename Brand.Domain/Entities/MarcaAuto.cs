namespace Brand.Domain.Entities
{
    // MarcaAuto es la entidad que representa una marca de auto en la base de datos.
    public class MarcaAuto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
    }
}
