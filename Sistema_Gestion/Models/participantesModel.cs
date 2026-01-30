using System.ComponentModel.DataAnnotations;

namespace Sistema_Gestion.Models
{
    public class participantesModel
    {
        public int id { get; set; }
        [Required(ErrorMessage = "Nombre Reqerido")]
        [MinLength(3, ErrorMessage = "El Nombre del participante debe tener Minimo 3 caracteres")]
        [Display(Name = "Nombre del Participante")] // Nombre de la vista

        public string nombre { get; set; }
        [Required(ErrorMessage = "Nombre Reqerido")]
        [MinLength(3, ErrorMessage = "El Nombre del participante debe tener Minimo 3 caracteres")]
        [Display(Name = "Apellido del Participanmte")] // Nombre de la vista

        public string apellido { get; set; }
        [Required(ErrorMessage = "Email Reqerido")]
        [MinLength(3, ErrorMessage = "El Email del participante debe tener Minimo 3 caracteres")]
        [Display(Name = "Email del participante")] // Nombre de la vista

        public string email { get; set; }
        [Required(ErrorMessage = "Telefono Reqerido")]
        [MinLength(3, ErrorMessage = "El Telefono del participante debe tener Minimo 3 caracteres")]
        [Display(Name = "Telefono del Evento")] // Nombre de la vista

        public string telefono { get; set; }

        // relaciones 

        [Display(Name = "Nombre del Evento")] // Nombre de la vista

        public int eventosModelId { get; set; }

        [Display(Name = "Nombre del Evento")] // Nombre de la vista
        public eventosModel eventosModel { get; set; }

    }
}