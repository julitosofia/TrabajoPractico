using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TrabajoPracticoBE;
using TrabajoPracticoDAL;

namespace TrabajoPracticoBLL
{
    public class ProfesionBLL
    {
        private ProfesionDAL _profesionDAL;
        public ProfesionBLL()
        {
            _profesionDAL = new ProfesionDAL();
        }
        public List<ProfesionBE> ObtenerTodasLasProfesiones()
        {
            return _profesionDAL.ObtenerTodasLasProfesiones();
        }
        public void AgregarProfesion(ProfesionBE profesion)
        {
            if (string.IsNullOrWhiteSpace(profesion.Profesion))
            {
                throw new Exception("El nombre de la profesion es obligatorio.");
            }
            profesion.IdProfesion = _profesionDAL.ObtenerProximoIdProfesion();
            _profesionDAL.InsertarProfesion(profesion);
        }
        public void ModificarProfesion(ProfesionBE profesion)
        {
            if(profesion.IdProfesion<=0)
            {
                throw new Exception("El ID de la profesion no es valido para modificar.");
            }
            if(string.IsNullOrWhiteSpace(profesion.Profesion))
            {
                throw new Exception("El nombre de la profesion es obligatorio.");
            }
            _profesionDAL.ModificarProfesion(profesion);
        }
        public void EliminarProfesion(int idProfesion)
        {
            if(idProfesion<=0)
            {
                throw new Exception("El ID de la profesion no es valido pra eliminar.");
            }
            _profesionDAL.EliminarProfesion(idProfesion);
        }
        public Dictionary<string,int>ObtenerCantidadPersonasPorProfesion()
        {
            return _profesionDAL.ObtenerCantidadPersonasPorProfesion();
        }
        public string ObtenerProfesionConMasPersonas()
        {
            return _profesionDAL.ObtenerProfesionConMasPersonas();
        }
        public string ObtenerProfesionConMenosPersonas()
        {
            return _profesionDAL.ObtenerProfesionConMenosPersonas();
        }
    }
}