using System.ComponentModel.DataAnnotations;

namespace Web_Cliente.Models
{
    public class ClienteModel
    {
        //PK
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "Número de Identificación")]
        [MaxLength(13, ErrorMessage = "El máximo número de caracteres es 13")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Identificaion { get; set; }

        [Display(Name = "Nombres")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombres { get; set; }

        [Display(Name = "Apellidos")]
        [MaxLength(100, ErrorMessage = "El máximo número de caracteres es 100")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Apellidos { get; set; }

        [Display(Name = "Dirección")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Direccion { get; set; }

        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "El campo es requerido")]
        [MaxLength(17, ErrorMessage = "El máximo número de caracteres es 17")]
        [MinLength(9, ErrorMessage = "El mínimo de caracteres es 9")]
        public string Telefono { get; set; }

        [Display(Name = "Correo")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public string Correo { get; set; }

        [Display(Name = "Cumpleaños")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Fecha no es válida")]
        public DateTime Cumpleanio { get; set; }

        [Display(Name = "Código Postal")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string CodigoPostal { get; set; }

        [Display(Name = "País")]
        [Required(ErrorMessage = "El campo es requerido")]
        public string Pais { get; set; }
    }
}
