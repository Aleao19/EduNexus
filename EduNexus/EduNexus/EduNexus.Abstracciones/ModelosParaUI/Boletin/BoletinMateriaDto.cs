using System;
using System.Collections.Generic;

namespace EduNexus.Abstracciones.ModelosParaUI.Boletin
{
    public class BoletinMateriaDto
    {
        public string materia { get; set; }
        public decimal? trabajoCotidiano { get; set; }
        public decimal? examenes { get; set; }
        public decimal? tareas { get; set; }
        public int cantidadTareas { get; set; }
        public decimal? asistencia { get; set; }
        public decimal? notaFinal { get; set; }
        public string estado { get; set; }   // "Final", "Provisional" o "Pendiente"
    }
}
