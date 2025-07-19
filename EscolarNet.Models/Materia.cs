using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.Models
{
    public class Materia
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingresa el Nombre de la Materia")]
        [Display(Name = "Nombre Materia")]
        public string Nombre_Materia { get; set; }

        [Required(ErrorMessage = "Selecciona una Carrera")]
        [Display(Name = "Carrera")]
        public string Nombre_Carrera { get; set; }

        [Required(ErrorMessage = "Selecciona un Tipo de Materia")]
        [Display(Name = "Tipo")]
        public string Tipo_Materia { get; set; }

        [Required(ErrorMessage = "Selecciona un Cuatrimestre")]
        [Display(Name = "Cuatrimestre")]
        public string Cuatrimestre_Materia { get; set; }
    }
}
