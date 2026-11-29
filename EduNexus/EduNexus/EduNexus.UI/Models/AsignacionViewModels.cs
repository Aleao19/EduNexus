using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EduNexus.UI.Models
{
    // =========================================================================
    // MODELOS DE VISTA
    // =========================================================================

    public class CrearAsignacionVm
    {
        public int idMateria { get; set; }
        public int idSeccion { get; set; }

        public string nombre { get; set; }
        public string descripcion { get; set; }
        public string porcentaje { get; set; }
        public string fechaApertura { get; set; }
        public string fechaCierre { get; set; }

        public string nombreMateria { get; set; }
        public string etiquetaSeccion { get; set; }
        public int cantidadEstudiantes { get; set; }
        public decimal porcentajeDisponible { get; set; }
    }

    public class EntregarVm
    {
        public int id_asignacion { get; set; }
        public int idMateria { get; set; }
        public int idSeccion { get; set; }
        public string nombreMateria { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal porcentaje { get; set; }
        public decimal calificacion { get; set; }
        public DateTime? apertura { get; set; }
        public DateTime? cierre { get; set; }
        public DateTime? fechaEntrega { get; set; }
        public string estado { get; set; }
        public string archivoNombre { get; set; }
        public string instruccionesNombre { get; set; }
        public bool yaEntrego { get; set; }
        public bool puedeEntregar { get; set; }
        public string motivoBloqueo { get; set; }
        public string formatos { get; set; }
        public int tamanoMaxMb { get; set; }
    }

    public class ResumenAsignacionVm
    {
        public int total { get; set; }
        public int entregadas { get; set; }
        public int calificadas { get; set; }
    }

    public class PaginacionVm
    {
        public int pagina { get; set; }
        public int totalPaginas { get; set; }
        public int totalRegistros { get; set; }
        public string rutaBase { get; set; }
        public Dictionary<string, string> parametros { get; set; }
    }

    public class EstudianteEntregaVm
    {
        public int id_asignacion { get; set; }
        public string nombre { get; set; }
        public string identificacion { get; set; }
        public string estado { get; set; }
        public bool entrego { get; set; }
        public bool calificada { get; set; }
        public bool tieneArchivo { get; set; }
        public string archivoNombre { get; set; }
        public DateTime? fechaEntrega { get; set; }
        public decimal calificacion { get; set; }
    }

    public class DetalleAsignacionVm
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal porcentaje { get; set; }
        public DateTime? apertura { get; set; }
        public DateTime? cierre { get; set; }
        public int idMateria { get; set; }
        public int idSeccion { get; set; }
        public string nombreMateria { get; set; }
        public string etiquetaSeccion { get; set; }
        public bool puedeCalificar { get; set; }
        public int total { get; set; }
        public int entregaron { get; set; }
        public int calificadas { get; set; }
        public string q { get; set; }
        public string estado { get; set; }
        public int filtrados { get; set; }
        public List<EstudianteEntregaVm> items { get; set; }
        public PaginacionVm paginacion { get; set; }
    }

    public class HistorialItemVm
    {
        public int id_asignacion { get; set; }
        public string estudiante { get; set; }
        public string asignacion { get; set; }
        public DateTime? apertura { get; set; }
        public DateTime? cierre { get; set; }
        public string estado { get; set; }
        public DateTime? fechaEntrega { get; set; }
        public decimal porcentaje { get; set; }
        public decimal calificacion { get; set; }
        public bool calificada { get; set; }
        public bool entrego { get; set; }
    }

    public class HistorialVm
    {
        public int idMateria { get; set; }
        public int idSeccion { get; set; }
        public string nombreMateria { get; set; }
        public string etiquetaSeccion { get; set; }
        public bool esDocente { get; set; }
        public bool esEstudiante { get; set; }
        public bool hayRegistros { get; set; }
        public string estado { get; set; }
        public List<SelectListItem> estudiantes { get; set; }
        public List<SelectListItem> asignaciones { get; set; }
        public int total { get; set; }
        public List<HistorialItemVm> items { get; set; }
        public PaginacionVm paginacion { get; set; }
    }
}
