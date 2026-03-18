namespace CrudBaseDatos.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public List<Auto> Autos { get; set; } = new();
    }
}
