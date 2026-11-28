using System;
using System.Collections.Generic;

namespace EduNexus.Abstracciones.ModelosParaUI.Boletin
{
    public class BoletinDto
    {
        public string institucion { get; set; }
        public string estudiante { get; set; }
        public string identificacion { get; set; }
        public string grado { get; set; }
        public string seccion { get; set; }
        public string periodo { get; set; }
        public string anioLectivo { get; set; }
        public DateTime fechaEmision { get; set; }
        public decimal? promedioGeneral { get; set; }
        public List<BoletinMateriaDto> materias { get; set; } = new List<BoletinMateriaDto>();
    }
}

