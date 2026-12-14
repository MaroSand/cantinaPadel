using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cantinaPadel.Models
{
    [Table("canchas")]
    public class Cancha
    {
        [Key]
        [Column("id_cancha")]
        public int IdCancha { get; set; }

        [Column("nombre")]
        [Required]
        public string Nombre { get; set; } = string.Empty;

        // FK opcional conservada para compatibilidad con canchas existentes vinculadas a un producto.
        [Column("id_producto")]
        public int? IdProducto { get; set; }

        [Column("activa")]
        public bool Activa { get; set; } = true;

        [ForeignKey("IdProducto")]
        public Producto? Producto { get; set; }

        // la pantalla de Canchas solo conoce "precio por hora"
        [NotMapped]
        public decimal PrecioHora
        {
            get => Producto?.PrecioVenta ?? 0m;
            set
            {
                if (Producto == null)
                    Producto = new Producto();

                Producto.PrecioVenta = value;
            }
        }

        public void Normalizar()
        {
            Nombre = Nombre?.Trim() ?? string.Empty;
        }

        public void Validar()
        {
            Normalizar();

            if (string.IsNullOrWhiteSpace(Nombre))
                throw new ArgumentException("El nombre de la cancha es obligatorio.");

            if (Nombre.Length > 100)
                throw new ArgumentException("El nombre de la cancha no puede superar los 100 caracteres.");
        }
    }
}