using EduNexus.Abstracciones.ModelosParaUI.Boletin;
using EduNexus.UI.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduNexus.UI.Models
{
    // RNOT-13-004: cálculo del boletín de notas
    public static class BoletinServicio
    {
        public const string Institucion = "Escuela Rincón de Cacao";
        public const int TareasMinimas = 3;

        public static readonly string[] Periodos = { "Primer período", "Segundo período", "Tercer período" };

        // Pesos de la nota final
        private const decimal PesoCotidiano = 0.50m;
        private const decimal PesoExamenes = 0.35m;
        private const decimal PesoTareas = 0.10m;
        private const decimal PesoAsistencia = 0.05m;

        // Tipos de evaluación (tabla notas) que alimentan cada componente.
        // El tipo "Tarea" no entra aquí: el componente Tareas sale de las asignaciones del aula virtual.
        private static readonly string[] TiposExamen = { "Examen" };
        private static readonly string[] TiposCotidiano =
            { "Trabajo cotidiano", "Trabajo en clase", "Práctica", "Exposición", "Proyecto", "Otro" };

        // Estados de asistencia que cuentan como asistencia (la ausencia justificada no penaliza)
        private static readonly string[] EstadosQueAsistio = { "Presente", "Tardía", "Ausencia justificada" };

        private class DatosSeccion
        {
            public CalendarioEntity calendario;
            public SeccionEntity seccion;
            public string grado;
            public string periodo;
            public List<MateriaEntity> materias;
            public List<NotaEntity> notas;
            public List<AsignacionEntity> asignaciones;
            public List<AsistenciaEntity> asistencias;
        }

        public static decimal Redondear(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        // Los tres períodos dividen el año lectivo en tercios de igual duración
        public static void RangoPeriodo(CalendarioEntity calendario, string periodo, out DateTime desde, out DateTime hasta)
        {
            int indice = Math.Max(0, Array.IndexOf(Periodos, periodo));
            DateTime inicio = calendario.fecha_inicio.Date;
            double dias = (calendario.fecha_fin.Date - inicio).TotalDays + 1;
            double tercio = dias / 3.0;

            desde = inicio.AddDays(Math.Floor(tercio * indice));
            hasta = indice == 2
                ? calendario.fecha_fin.Date
                : inicio.AddDays(Math.Floor(tercio * (indice + 1)) - 1);
        }

        // Sección en la que estuvo matriculado el estudiante durante el año lectivo
        public static int? SeccionDelEstudiante(EduNexusDbContext db, string idEstudiante, int idCalendario)
        {
            List<int> idsSecciones = db.Secciones
                .Where(s => s.fk_id_calendario == idCalendario)
                .Select(s => s.id_seccion).ToList();

            int idSeccion = db.SeccionesEstudiantes
                .Where(se => se.fk_id_usuario == idEstudiante && idsSecciones.Contains(se.fk_id_seccion))
                .Select(se => se.fk_id_seccion).FirstOrDefault();

            return idSeccion == 0 ? (int?)null : idSeccion;
        }

        // Boletín de un estudiante. Si no se puede generar, devuelve null y el mensaje en "error".
        public static BoletinDto ConstruirEstudiante(EduNexusDbContext db, string idEstudiante, int idCalendario, string periodo, out string error)
        {
            error = null;

            CalendarioEntity calendario = db.Calendarios.FirstOrDefault(c => c.id_calendario == idCalendario);
            if (calendario == null)
            {
                error = "El año lectivo seleccionado no existe.";
                return null;
            }

            UsuarioEntity estudiante = db.Usuarios.FirstOrDefault(u => u.id_usuario == idEstudiante);
            if (estudiante == null)
            {
                error = "El estudiante seleccionado no existe.";
                return null;
            }

            // Escenario 11: sin matrícula en el período
            int? idSeccion = SeccionDelEstudiante(db, idEstudiante, idCalendario);
            if (!idSeccion.HasValue)
            {
                error = "El estudiante no tiene matrícula en el período seleccionado.";
                return null;
            }

            DatosSeccion datos = Cargar(db, idSeccion.Value, calendario, periodo);

            // Escenario 8: período sin notas
            if (!datos.notas.Any(n => n.fk_id_estudiante == idEstudiante))
            {
                error = "No hay notas registradas para el período seleccionado.";
                return null;
            }

            return Armar(datos, estudiante);
        }

        // Boletines de todos los estudiantes de una sección (escenario 7)
        public static List<BoletinDto> ConstruirSeccion(EduNexusDbContext db, int idSeccion, string periodo, out string error)
        {
            error = null;

            SeccionEntity seccion = db.Secciones.FirstOrDefault(s => s.id_seccion == idSeccion);
            if (seccion == null)
            {
                error = "La sección seleccionada no existe.";
                return null;
            }

            int idCalendario = seccion.fk_id_calendario;
            CalendarioEntity calendario = db.Calendarios.First(c => c.id_calendario == idCalendario);

            DatosSeccion datos = Cargar(db, idSeccion, calendario, periodo);

            if (!datos.notas.Any())
            {
                error = "No hay notas registradas para el período seleccionado.";
                return null;
            }

            List<string> ids = db.SeccionesEstudiantes
                .Where(se => se.fk_id_seccion == idSeccion)
                .Select(se => se.fk_id_usuario).ToList();

            List<UsuarioEntity> estudiantes = db.Usuarios
                .Where(u => ids.Contains(u.id_usuario)).ToList()
                .OrderBy(u => u.apellido1).ThenBy(u => u.nombre).ToList();

            if (!estudiantes.Any())
            {
                error = "La sección no tiene estudiantes matriculados.";
                return null;
            }

            return estudiantes.Select(e => Armar(datos, e)).ToList();
        }

        private static DatosSeccion Cargar(EduNexusDbContext db, int idSeccion, CalendarioEntity calendario, string periodo)
        {
            var datos = new DatosSeccion { calendario = calendario, periodo = periodo };

            datos.seccion = db.Secciones.First(s => s.id_seccion == idSeccion);

            int idGrado = datos.seccion.fk_id_grado;
            datos.grado = db.Grados.Where(g => g.id_grado == idGrado).Select(g => g.nombre).FirstOrDefault() ?? "";

            DateTime desde, hasta;
            RangoPeriodo(calendario, periodo, out desde, out hasta);
            DateTime finExclusivo = hasta.AddDays(1);
            int idCalendario = calendario.id_calendario;

            List<int> idsMaterias = db.SeccionesMaterias
                .Where(sm => sm.fk_id_seccion == idSeccion)
                .Select(sm => sm.fk_id_materia).ToList();

            datos.materias = db.Materias
                .Where(m => idsMaterias.Contains(m.id_materia))
                .OrderBy(m => m.nombre).ToList();

            // Notas vigentes: cuando el docente modifica una nota se actualiza la misma fila (RNOT-13-003)
            datos.notas = db.Notas
                .Where(n => n.fk_id_seccion == idSeccion && n.fk_id_calendario == idCalendario && n.periodo == periodo)
                .ToList();

            // Tareas calificadas del aula virtual dentro del período
            datos.asignaciones = db.Asignaciones
                .Where(a => a.fk_id_seccion == idSeccion && a.fk_id_materia != null && a.estado == "Calificada")
                .ToList()
                .Where(a =>
                {
                    DateTime? fecha = a.fecha_cierre ?? a.fecha_apertura ?? a.fecha_entrega;
                    return fecha.HasValue && fecha.Value >= desde && fecha.Value < finExclusivo;
                })
                .ToList();

            datos.asistencias = db.Asistencias
                .Where(a => a.fk_id_seccion == idSeccion && a.fecha >= desde && a.fecha < finExclusivo)
                .ToList();

            return datos;
        }

        private static BoletinDto Armar(DatosSeccion datos, UsuarioEntity estudiante)
        {
            var boletin = new BoletinDto
            {
                institucion = Institucion,
                estudiante = HorarioServicio.NombreCompleto(estudiante),
                identificacion = estudiante.identificacion,
                grado = datos.grado,
                seccion = datos.seccion.nombre,
                periodo = datos.periodo,
                anioLectivo = datos.calendario.nombre,
                fechaEmision = DateTime.Now
            };

            foreach (MateriaEntity materia in datos.materias)
            {
                boletin.materias.Add(CalcularMateria(datos, estudiante.id_usuario, materia));
            }

            List<decimal> finales = boletin.materias
                .Where(m => m.notaFinal.HasValue)
                .Select(m => m.notaFinal.Value).ToList();

            boletin.promedioGeneral = finales.Any() ? Redondear(finales.Average()) : (decimal?)null;
            return boletin;
        }

        private static BoletinMateriaDto CalcularMateria(DatosSeccion datos, string idEstudiante, MateriaEntity materia)
        {
            int idMateria = materia.id_materia;

            List<NotaEntity> notas = datos.notas
                .Where(n => n.fk_id_estudiante == idEstudiante && n.fk_id_materia == idMateria).ToList();

            decimal? cotidiano = Promedio(notas.Where(n => TiposCotidiano.Contains(n.tipo_evaluacion)).Select(n => n.nota));
            decimal? examenes = Promedio(notas.Where(n => TiposExamen.Contains(n.tipo_evaluacion)).Select(n => n.nota));

            // Tareas: promedio ponderado por el porcentaje de cada tarea
            List<AsignacionEntity> tareas = datos.asignaciones
                .Where(a => a.fk_id_usuario == idEstudiante && a.fk_id_materia == idMateria).ToList();

            decimal? promedioTareas = null;
            if (tareas.Any())
            {
                decimal sumaPesos = tareas.Sum(t => t.porcentaje_nota);
                promedioTareas = sumaPesos > 0
                    ? tareas.Sum(t => t.calificacion * t.porcentaje_nota) / sumaPesos
                    : tareas.Average(t => t.calificacion);
            }

            // Asistencia: porcentaje de clases a las que asistió en el período
            List<AsistenciaEntity> asistencias = datos.asistencias
                .Where(a => a.fk_id_usuario == idEstudiante && a.fk_id_materia == idMateria).ToList();

            decimal? porcentajeAsistencia = null;
            if (asistencias.Any())
            {
                int asistio = asistencias.Count(a => EstadosQueAsistio.Contains(a.estado));
                porcentajeAsistencia = asistio * 100m / asistencias.Count;
            }

            var resultado = new BoletinMateriaDto
            {
                materia = materia.nombre,
                trabajoCotidiano = cotidiano.HasValue ? Redondear(cotidiano.Value) : (decimal?)null,
                examenes = examenes.HasValue ? Redondear(examenes.Value) : (decimal?)null,
                tareas = promedioTareas.HasValue ? Redondear(promedioTareas.Value) : (decimal?)null,
                cantidadTareas = tareas.Count,
                asistencia = porcentajeAsistencia.HasValue ? Redondear(porcentajeAsistencia.Value) : (decimal?)null
            };

            // Escenario 5: un componente sin notas deja la materia "Pendiente" (no se asume un cero)
            if (!cotidiano.HasValue || !examenes.HasValue || !promedioTareas.HasValue || !porcentajeAsistencia.HasValue)
            {
                resultado.estado = "Pendiente";
                resultado.notaFinal = null;
                return resultado;
            }

            // Escenario 3: nota final ponderada, redondeada a dos decimales
            resultado.notaFinal = Redondear(
                cotidiano.Value * PesoCotidiano +
                examenes.Value * PesoExamenes +
                promedioTareas.Value * PesoTareas +
                porcentajeAsistencia.Value * PesoAsistencia);

            // Escenario 4: con menos de 3 tareas la nota final es provisional
            resultado.estado = tareas.Count < TareasMinimas ? "Provisional" : "Final";
            return resultado;
        }

        private static decimal? Promedio(IEnumerable<decimal> valores)
        {
            List<decimal> lista = valores.ToList();
            return lista.Any() ? lista.Average() : (decimal?)null;
        }
    }
}