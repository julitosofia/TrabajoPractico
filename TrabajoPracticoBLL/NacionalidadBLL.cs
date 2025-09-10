using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TrabajoPracticoBE;
using TrabajoPracticoDAL;

namespace TrabajoPracticoBLL
{
    public class NacionalidadBLL
    {
        private NacionalidadDAL _nacionalidadDAL;

        public NacionalidadBLL()
        {
            _nacionalidadDAL = new NacionalidadDAL();
        }
        public List<NacionalidadBE>ObtenerTodasLasNacionalidades()
        {
            return _nacionalidadDAL.ObtenerTodasLasNacionalidades();
        }
        public void AgregarNacionalidad(NacionalidadBE nacionalidad)
        {
            if(string.IsNullOrWhiteSpace(nacionalidad.Nacionalidad))
            {
                throw new Exception("El nombre de la nacionalidad es obligatorio.");
            }
            _nacionalidadDAL.InsertarNacionalidad(nacionalidad);
        }
        public void ModificarNacionalidad(NacionalidadBE nacionalidad)
        {
            if(nacionalidad.IdNacionalidad<=0)
            {
                throw new Exception("El ID de la nacionalidad no es valido para modificar.");
            }
            if(string.IsNullOrWhiteSpace(nacionalidad.Nacionalidad))
            {
                throw new Exception("El nombre de la nacionalidad es obligatorio.");
            }
            _nacionalidadDAL.ModificarNacionalidad(nacionalidad);
        }
        public void EliminarNacionalidad(int idNacionalidad)
        {
            if(idNacionalidad<=0)
            {
                throw new Exception("El ID de la nacionalidad no es valido para eliminar.");
            }
            _nacionalidadDAL.EliminarNacionalidad(idNacionalidad);
        }
        public Dictionary<string,int>ObtenerCantidadPersonasPorNacionalidad()
        {
            return _nacionalidadDAL.ObtenerCantidadPersonasPorNacionalidad();
        }
        public string ObtenerNacionalidadConMasPersonas()
        {
            return _nacionalidadDAL.ObtenerNacionalidadConMasPersonas();
        }
        public string ObtenerNacionalidadConMenosPersonas()
        {
            return _nacionalidadDAL.ObtenerNacionalidadConMenosPersonas();
        }
        public Dictionary<string,double>ObtenerPromedioEdadPorNacionalidad()
        {
            return _nacionalidadDAL.ObtenerPromedioEdadPorNacionalidad();
        }
    }
}