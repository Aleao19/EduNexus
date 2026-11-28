using EduNexus.Abstracciones.ModelosParaUI.Usuarios;
using EduNexus.UI.Models.Identity;
using System.Linq;

namespace EduNexus.UI.Models
{
    // RNOT-13-004 quién puede generar qué boletín
    public static class BoletinPermisos
    {
        public static bool DocenteImparteEnSeccion(EduNexusDbContext db, string idDocente, int idSeccion)
        {
            return db.SeccionesMaterias.Any(sm => sm.fk_id_seccion == idSeccion && sm.fk_id_profesor == idDocente);
        }

        public static bool PuedeVerEstudiante(EduNexusDbContext db, UsuarioDto usuario, string idEstudiante, int idCalendario)
        {
            if (RolesSistema.Es(usuario, RolesSistema.Administrador) || RolesSistema.Es(usuario, RolesSistema.Director))
            {
                return true;
            }

            if (RolesSistema.Es(usuario, RolesSistema.Estudiante))
            {
                return usuario.id_usuario == idEstudiante;
            }

            if (RolesSistema.Es(usuario, RolesSistema.Docente))
            {
                int? idSeccion = BoletinServicio.SeccionDelEstudiante(db, idEstudiante, idCalendario);
                return idSeccion.HasValue && DocenteImparteEnSeccion(db, usuario.id_usuario, idSeccion.Value);
            }

            return false;
        }

        public static bool PuedeVerSeccion(EduNexusDbContext db, UsuarioDto usuario, int idSeccion)
        {
            if (RolesSistema.Es(usuario, RolesSistema.Administrador) || RolesSistema.Es(usuario, RolesSistema.Director))
            {
                return true;
            }

            if (RolesSistema.Es(usuario, RolesSistema.Docente))
            {
                return DocenteImparteEnSeccion(db, usuario.id_usuario, idSeccion);
            }

            return false;
        }
    }
}