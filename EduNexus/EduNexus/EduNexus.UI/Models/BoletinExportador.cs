using ClosedXML.Excel;
using EduNexus.Abstracciones.ModelosParaUI.Boletin;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace EduNexus.UI.Models
{
    public static class BoletinExportador
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-CR");

        private static readonly string[] Encabezados =
            { "Materia", "Trabajo cotidiano (50%)", "Exámenes (35%)", "Tareas (10%)", "Asistencia (5%)", "Nota final", "Estado" };

        private static string Numero(decimal? valor)
        {
            return valor.HasValue ? valor.Value.ToString("0.00", Cultura) : "—";
        }

        private static string TextoTareas(BoletinMateriaDto m)
        {
            if (!m.tareas.HasValue) { return "—"; }
            if (m.cantidadTareas < BoletinServicio.TareasMinimas)
            {
                return "Incompleto (" + m.cantidadTareas + " de " + BoletinServicio.TareasMinimas + ")";
            }
            return Numero(m.tareas);
        }

        public static List<string> NotasAlPie(BoletinDto b)
        {
            var notas = new List<string>();

            if (b.materias.Any(m => m.tareas.HasValue && m.cantidadTareas < BoletinServicio.TareasMinimas))
            {
                notas.Add("Tareas incompleto: se requieren al menos " + BoletinServicio.TareasMinimas
                    + " tareas calificadas en el período. Si la materia está como Provisional, su nota final puede cambiar.");
            }

            if (b.materias.Any(m => m.estado == "Pendiente"))
            {
                notas.Add("Pendiente: al menos un componente no tiene notas registradas en el período. No se asume un cero.");
            }

            notas.Add("El promedio general se calcula con las materias que tienen nota final (incluye las provisionales).");
            return notas;
        }

        // ===================== PDF (una página por estudiante) =====================

        public static byte[] ToPdf(List<BoletinDto> boletines)
        {
            using (var ms = new MemoryStream())
            {
                var documento = new Document(PageSize.A4.Rotate(), 30, 30, 30, 30);
                PdfWriter.GetInstance(documento, ms);
                documento.Open();

                for (int i = 0; i < boletines.Count; i++)
                {
                    if (i > 0) { documento.NewPage(); }
                    AgregarBoletinPdf(documento, boletines[i]);
                }

                documento.Close();
                return ms.ToArray();
            }
        }

        private static void AgregarBoletinPdf(Document documento, BoletinDto b)
        {
            Font titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 15);
            Font subtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            Font negrita = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            Font pequena = FontFactory.GetFont(FontFactory.HELVETICA, 8);

            documento.Add(new Paragraph(b.institucion, titulo));
            documento.Add(new Paragraph("Boletín de calificaciones", subtitulo));
            documento.Add(new Paragraph(" ", normal));

            documento.Add(new Paragraph("Estudiante: " + b.estudiante, normal));
            documento.Add(new Paragraph("Identificación: " + b.identificacion, normal));
            documento.Add(new Paragraph("Grado: " + b.grado + "     Sección: " + b.seccion, normal));
            documento.Add(new Paragraph("Período: " + b.periodo + " (año lectivo " + b.anioLectivo + ")", normal));
            documento.Add(new Paragraph("Fecha de emisión: " + b.fechaEmision.ToString("dd/MM/yyyy"), normal));
            documento.Add(new Paragraph(" ", normal));

            var tabla = new PdfPTable(7) { WidthPercentage = 100 };
            tabla.SetWidths(new float[] { 26f, 14f, 12f, 16f, 12f, 10f, 10f });

            foreach (string encabezado in Encabezados)
            {
                tabla.AddCell(new PdfPCell(new Phrase(encabezado, negrita))
                {
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_CENTER
                });
            }

            foreach (BoletinMateriaDto m in b.materias)
            {
                tabla.AddCell(new Phrase(m.materia, normal));
                tabla.AddCell(Centrado(Numero(m.trabajoCotidiano), normal));
                tabla.AddCell(Centrado(Numero(m.examenes), normal));
                tabla.AddCell(Centrado(TextoTareas(m), normal));
                tabla.AddCell(Centrado(Numero(m.asistencia), normal));
                tabla.AddCell(Centrado(m.notaFinal.HasValue ? Numero(m.notaFinal) : "Pendiente", negrita));
                tabla.AddCell(Centrado(m.estado, normal));
            }

            tabla.AddCell(new PdfPCell(new Phrase("Promedio general", negrita)) { Colspan = 5 });
            tabla.AddCell(new PdfPCell(new Phrase(Numero(b.promedioGeneral), negrita))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_CENTER
            });

            documento.Add(tabla);
            documento.Add(new Paragraph(" ", pequena));

            foreach (string nota in NotasAlPie(b))
            {
                documento.Add(new Paragraph(nota, pequena));
            }
        }

        private static PdfPCell Centrado(string texto, Font fuente)
        {
            return new PdfPCell(new Phrase(texto, fuente)) { HorizontalAlignment = Element.ALIGN_CENTER };
        }

        // ===================== Excel =====================

        // Un estudiante: una hoja por período, una fila por materia y una columna por componente
        public static byte[] ToExcelEstudiante(List<BoletinDto> boletines)
        {
            using (var libro = new XLWorkbook())
            {
                foreach (BoletinDto b in boletines)
                {
                    AgregarHojaEstudiante(libro, b);
                }

                return Guardar(libro);
            }
        }

        // Sección: una hoja por período, una fila por estudiante y las notas finales por materia
        public static byte[] ToExcelSeccion(List<List<BoletinDto>> porPeriodo)
        {
            using (var libro = new XLWorkbook())
            {
                foreach (List<BoletinDto> boletines in porPeriodo)
                {
                    AgregarHojaSeccion(libro, boletines);
                }

                return Guardar(libro);
            }
        }

        private static string NombreHoja(string periodo)
        {
            string nombre = periodo ?? "Boletín";
            return nombre.Length > 31 ? nombre.Substring(0, 31) : nombre;
        }

        private static void AgregarHojaEstudiante(XLWorkbook libro, BoletinDto b)
        {
            IXLWorksheet hoja = libro.Worksheets.Add(NombreHoja(b.periodo));
            int fila = 1;

            hoja.Cell(fila, 1).Value = b.institucion;
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            hoja.Cell(fila, 1).Style.Font.FontSize = 14;
            fila++;

            hoja.Cell(fila, 1).Value = "Boletín de calificaciones";
            fila++;

            string[,] datos =
            {
                { "Estudiante", b.estudiante },
                { "Identificación", b.identificacion },
                { "Grado", b.grado },
                { "Sección", b.seccion },
                { "Período", b.periodo + " (año lectivo " + b.anioLectivo + ")" },
                { "Fecha de emisión", b.fechaEmision.ToString("dd/MM/yyyy") }
            };

            for (int i = 0; i < datos.GetLength(0); i++)
            {
                hoja.Cell(fila, 1).Value = datos[i, 0];
                hoja.Cell(fila, 1).Style.Font.Bold = true;
                hoja.Cell(fila, 2).Value = datos[i, 1];
                fila++;
            }

            fila++;
            for (int c = 0; c < Encabezados.Length; c++)
            {
                hoja.Cell(fila, c + 1).Value = Encabezados[c];
                hoja.Cell(fila, c + 1).Style.Font.Bold = true;
            }
            fila++;

            foreach (BoletinMateriaDto m in b.materias)
            {
                hoja.Cell(fila, 1).Value = m.materia;
                PonerNumero(hoja.Cell(fila, 2), m.trabajoCotidiano, "—");
                PonerNumero(hoja.Cell(fila, 3), m.examenes, "—");

                if (m.tareas.HasValue && m.cantidadTareas >= BoletinServicio.TareasMinimas)
                {
                    PonerNumero(hoja.Cell(fila, 4), m.tareas, "—");
                }
                else
                {
                    hoja.Cell(fila, 4).Value = TextoTareas(m);
                }

                PonerNumero(hoja.Cell(fila, 5), m.asistencia, "—");
                PonerNumero(hoja.Cell(fila, 6), m.notaFinal, "Pendiente");
                hoja.Cell(fila, 7).Value = m.estado;
                fila++;
            }

            hoja.Cell(fila, 1).Value = "Promedio general";
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            PonerNumero(hoja.Cell(fila, 6), b.promedioGeneral, "—");
            hoja.Cell(fila, 6).Style.Font.Bold = true;
            fila += 2;

            foreach (string nota in NotasAlPie(b))
            {
                hoja.Cell(fila, 1).Value = nota;
                hoja.Cell(fila, 1).Style.Font.Italic = true;
                fila++;
            }

            hoja.Columns().AdjustToContents();
        }

        private static void AgregarHojaSeccion(XLWorkbook libro, List<BoletinDto> boletines)
        {
            BoletinDto primero = boletines[0];
            List<BoletinMateriaDto> materias = primero.materias;

            IXLWorksheet hoja = libro.Worksheets.Add(NombreHoja(primero.periodo));
            int fila = 1;

            hoja.Cell(fila, 1).Value = primero.institucion;
            hoja.Cell(fila, 1).Style.Font.Bold = true;
            hoja.Cell(fila, 1).Style.Font.FontSize = 14;
            fila++;

            hoja.Cell(fila, 1).Value = "Boletines - " + primero.grado + ", sección " + primero.seccion;
            fila++;
            hoja.Cell(fila, 1).Value = "Período: " + primero.periodo + " (año lectivo " + primero.anioLectivo + ")";
            fila++;
            hoja.Cell(fila, 1).Value = "Fecha de emisión: " + primero.fechaEmision.ToString("dd/MM/yyyy");
            fila += 2;

            hoja.Cell(fila, 1).Value = "Estudiante";
            hoja.Cell(fila, 2).Value = "Identificación";
            for (int i = 0; i < materias.Count; i++)
            {
                hoja.Cell(fila, 3 + i).Value = materias[i].materia;
            }
            hoja.Cell(fila, 3 + materias.Count).Value = "Promedio general";
            hoja.Range(fila, 1, fila, 3 + materias.Count).Style.Font.Bold = true;
            fila++;

            foreach (BoletinDto b in boletines)
            {
                hoja.Cell(fila, 1).Value = b.estudiante;
                hoja.Cell(fila, 2).Value = b.identificacion;

                for (int i = 0; i < b.materias.Count; i++)
                {
                    IXLCell celda = hoja.Cell(fila, 3 + i);
                    PonerNumero(celda, b.materias[i].notaFinal, "Pendiente");

                    if (b.materias[i].estado == "Provisional")
                    {
                        celda.Style.Fill.BackgroundColor = XLColor.LightYellow;
                    }
                }

                PonerNumero(hoja.Cell(fila, 3 + b.materias.Count), b.promedioGeneral, "—");
                fila++;
            }

            fila++;
            hoja.Cell(fila, 1).Value = "Celdas en amarillo: nota provisional (menos de " + BoletinServicio.TareasMinimas + " tareas calificadas).";
            fila++;
            hoja.Cell(fila, 1).Value = "Pendiente: al menos un componente sin notas registradas en el período.";
            hoja.Range(fila - 1, 1, fila, 1).Style.Font.Italic = true;

            hoja.Columns().AdjustToContents();
        }

        private static void PonerNumero(IXLCell celda, decimal? valor, string textoSiNulo)
        {
            if (valor.HasValue)
            {
                celda.Value = (double)valor.Value;
                celda.Style.NumberFormat.Format = "0.00";
            }
            else
            {
                celda.Value = textoSiNulo;
            }
        }

        private static byte[] Guardar(XLWorkbook libro)
        {
            using (var ms = new MemoryStream())
            {
                libro.SaveAs(ms);
                return ms.ToArray();
            }
        }
    }
}