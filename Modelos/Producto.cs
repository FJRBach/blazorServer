using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Modelos
{
    public class Producto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "El nombre debe ser entre 4 y 20 carácteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(40, MinimumLength = 10, ErrorMessage = "La descripción debe ser entre 10 y 40 carácteres")]
        public string Descripcion { get; set; }
        [Range(1, 100, ErrorMessage= "El rango de cantidad debe ser entre 1 y 100")]
        public int Cantidad { get; set; }
        [Range(typeof(bool), "true", "true", ErrorMessage ="Debe ser un producto en disponibilidad (True)")]
        public bool Activo { get; set; }
    }
}
