using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TrabajoPracticoDAL;
using TrabajoPracticoBE;

namespace TrabajoPracticoBLL
{
    public class PersonaBLL
    {
        private PersonaDAL _personaDal;

        public PersonaBLL()
        {
            _personaDal = new PersonaDAL();
        }

        public void AgregarPersona(PersonaBE persona)
        {
            if(string.IsNullOrEmpty(persona.Nombre) || string.IsNullOrEmpty(persona.Apellido))
            {
                throw new Exception("El nombre y el apellido son obligatorios.");
            }
            if(persona.Edad<=0)
            {
                throw new Exception("La edad debe ser un numero positivo.");
            }
            _personaDal.InsertarPersona(persona);
        }
        public void ModificarPersona(PersonaBE persona)
        {
            if(persona.NroDePersona<=0)
            {
                throw new Exception("El numero de persona no es valido para modificar.");
            }
            if(string.IsNullOrEmpty(persona.Nombre) || string.IsNullOrEmpty(persona.Apellido))
            {
                throw new Exception("El nombre y el apellido son obligatorios.");
            }
            _personaDal.ModificarPersona(persona);
        }
        public void EliminarPersona(int nroDePersona)
        {
            if(nroDePersona <=0)
            {
                throw new Exception("El Numero de persona no es valido para eliminar.");
            }
            _personaDal.EliminarPersona(nroDePersona);
        }
        public double ObtenerPromedioEdad()
        {
            return _personaDal.ObtenerPromedioEdad();
        }
        public Tuple<int,int>ObtenerEdadesMinMax()
        {
            return _personaDal.ObtenerEdadesMinMax();
        }
        public List<PersonaBE>ObtenerTodasLasPersonas()
        {
            return _personaDal.ObtenerTodasLasPersonas();
        }
    }
}