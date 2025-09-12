using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TrabajoPracticoBE
{
    public class PersonaBE
    {
        public int NroDePersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad {  get; set; }
        public string Sexo { get; set; }
        public ProfesionBE IdProfesion {  get; set; }
        public NacionalidadBE IdNacionalidad { get; set; }
    }
}