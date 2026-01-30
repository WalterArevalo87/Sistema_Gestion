using System.ComponentModel.DataAnnotations;

namespace Sistema_Gestion.Models
{
    public class eventosModel
    {

        public int id { get; set; }

        [Required(ErrorMessage = "Nombre Reqerido")]
        [MinLength(3, ErrorMessage = "El Nombre del Evento debe tener Minimo 3 caracteres")]
        [Display(Name = "Nombre del Evento")] // Nombre de la vista

        public string nombre { get; set; }
        [Required(ErrorMessage = "Fecha Reqerido")]
        [MinLength(3, ErrorMessage = "La Fecha debe tener Minimo 3 caracteres")]
        [Display(Name = "Fecha del Evento")] // Nombre de la vista
        public string fecha { get; set; }
        [Required(ErrorMessage = "Ubicacion Reqerido")]
        [MinLength(3, ErrorMessage = "La Ubicacion debe tener Minimo 3 caracteres")]
        [Display(Name = "Ubicacion del Evento")]// Nombre de la vista
        public string ubicacion { get; set; }


        [Required(ErrorMessage = "Descripcion Reqerido")]
        [MinLength(3, ErrorMessage = "La Descripcion debe tener Minimo 3 caracteres")]
        [Display(Name = "Descripcion del Evento")] // Nombre de la vista
        public string descripcion { get; set; }
    }
}
