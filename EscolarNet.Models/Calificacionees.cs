using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.Models
{
    public class Calificacionees
    {

        [Key]
        public int Id { get; set; }

        // Relación con el usuario (alumno)
        [Required]
        public string IdAlumno { get; set; }

        [ForeignKey("IdAlumno")]
        public AplicationUser Alumno { get; set; }

        // Relación con la materia
        [Required]
        public int IdMateria { get; set; }

        [ForeignKey("IdMateria")]
        public Materia Materia { get; set; }

        // Valor de la calificación
        [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10")]
        public decimal Valor { get; set; }

    }
}
