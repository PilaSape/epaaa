using System.ComponentModel.DataAnnotations;

namespace epaaa.Models
{
    public class Mascota
    {
        public int id { get; set; }
        [Display(Name = "Nombre de mascota")]
        [Required(ErrorMessage = "El campo nombre es obligatorio")]
        public string NombreMascota { get; set; } = string.Empty;

        [Display(Name = "Selecciona una especie")]
        [Required(ErrorMessage = "El campo especie es obligatorio")]
        public string TipoEspecie { get; set; }

        [Display(Name = "Edad de mascota")]
        [Required(ErrorMessage = "El campo edad es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "Ingrese un numero positivo")]
        public string EdadMascota { get; set; }

        [Display(Name = "Nombre del dueño")]
        [Required(ErrorMessage = "El campo nombre es obligatorio")]
        public string NombreDuenio { get; set; } = string.Empty;
    }
}
