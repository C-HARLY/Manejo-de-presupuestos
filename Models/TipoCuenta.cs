using System.ComponentModel.DataAnnotations;

namespace ManejoPresupuesto.Models
{
    public class TipoCuenta
    {
        public int Id { get; set; }  // el {0} toma el nombre del campo para no ponerlo manual
        [Required(ErrorMessage ="El campo {0} es requerido")] // esto hace que el campo Nombre sea requerido
        [StringLength(maximumLength: 100, MinimumLength = 3, ErrorMessage ="la longitud del campo {0} debe ser entre {2} y {1}")] //este limita el ancho de caracteres
        [Display(Name ="Nombre de la cuenta")] // aqui indico que mensaje saldra encima del label donde va el nombre
        public string Nombre { get; set; }
        public int UsuarioID { get; set; }
        public int Orden { get; set; }


        /*Pruebas de otras validaciones*/
        [Required(ErrorMessage ="El Campo {0} no puede ser vacio")]
        [EmailAddress(ErrorMessage ="El Campo debe ser un correo electronico valido ")] //valida que sea un correo electronico y no otra cosa
        public string Email { get; set; }

        [Range(minimum:18, maximum:130, ErrorMessage ="El valor de {0} valido es entre {1} y {2}")] //valida que el rango de edad sea valido    
        public int Edad { get; set; }
        [Url(ErrorMessage ="la {0} debe ser valida")] //valida que la URL sea valida
        public string URL { get; set; }
        [CreditCard(ErrorMessage ="La tarjeta de credito no es valida")]  //valida que la tarjeta sea valida 
        public string TarjetaDeCredito { get; set; }
    }   

}
