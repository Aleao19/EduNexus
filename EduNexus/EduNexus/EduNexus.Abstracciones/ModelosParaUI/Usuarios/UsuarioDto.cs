using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EduNexus.Abstracciones.ModelosParaUI.Usuarios
{
    public class UsuarioDto
    {
        public string id_usuario { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(20, ErrorMessage = "La cédula no puede superar los 20 caracteres.")]
        [DisplayName("Cédula")]
        [RegularExpression(@"^\d-\d{4}-\d{4}$", ErrorMessage = "La cédula debe tener el formato 0-0000-0000.")]
        public string cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [DisplayName("Nombre")]
        [StringLength(100, ErrorMessage = "No puede superar los 100 caracteres.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' \-]+$", ErrorMessage = "Solo se permiten letras.")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [DisplayName("Primer apellido")]
        [StringLength(100, ErrorMessage = "No puede superar los 100 caracteres.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' \-]+$", ErrorMessage = "Solo se permiten letras.")]
        public string apellido1 { get; set; }

        [DisplayName("Segundo apellido")]
        [StringLength(100, ErrorMessage = "No puede superar los 100 caracteres.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' \-]+$", ErrorMessage = "Solo se permiten letras.")]
        public string apellido2 { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        [DisplayName("Correo electrónico")]
        public string correo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [DisplayName("Rol")]
        public string id_rol { get; set; }

        [DisplayName("Rol")]
        public string nombreRol { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [DisplayName("Estado")]
        public string estado { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [DisplayName("Contraseña")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string contrasenna { get; set; }
    }
}
