using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.Models
{
    public class AplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "El nombre es Obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage ="La carrera es Obligatoria")]
        public string Carrera { get; set; }


        [Required(ErrorMessage = "El periodo es Obligatorio")]
        public string Periodo { get; set; }
    }
}
