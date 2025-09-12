using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrabajoPracticoBE;
using TrabajoPracticoBLL;
using TrabajoPracticoDAL;

namespace TrabajoPractico
{
    public partial class FormEstadisticas : Form
    {
        private PersonaBLL _personaBLL;
        private NacionalidadBLL _nacionalidadBLL;
        private ProfesionBLL _profesionBLL;
        public FormEstadisticas()
        {
            InitializeComponent();
            _personaBLL = new PersonaBLL();
            _nacionalidadBLL = new NacionalidadBLL();
            _profesionBLL = new ProfesionBLL();
        }

        private void FormEstadisticas_Load(object sender, EventArgs e)
        {
            CargarEstadisticas();
        }
        private void CargarEstadisticas()
        {
            try
            {
                lblCantPersonasRegistradas.Text = _personaBLL.ObtenerTodasLasPersonas().Count.ToString();
                lblPromEdad.Text = _personaBLL.ObtenerPromedioEdad().ToString("F2");
                Tuple<int, int> edaddesMinMax = _personaBLL.ObtenerEdadesMinMax();
                lblEdadMin.Text = edaddesMinMax.Item1.ToString();
                lblEdadMax.Text=edaddesMinMax.Item2.ToString();

                lblNacionalidadMasPersonas.Text = _nacionalidadBLL.ObtenerNacionalidadConMasPersonas();
                lblNacionalidadConMenosPersonas.Text = _nacionalidadBLL.ObtenerNacionalidadConMenosPersonas();

                Dictionary<string, int> cantNac = _nacionalidadBLL.ObtenerCantidadPersonasPorNacionalidad();
                var listaCantNac = cantNac.Select(kvp => new {Nacionalidad=kvp.Key,Cantidad=kvp.Value}).ToList();
                dgvCantPerPorNacionalidad.DataSource = listaCantNac;

                Dictionary<string, double> promEdadNac = _nacionalidadBLL.ObtenerPromedioEdadPorNacionalidad();
                var listaPromEdadNac = promEdadNac.Select(kvp => new { Nacionalidad = kvp.Key, PromedioEdad = kvp.Value }).ToList();
                dgvPromEdadPorNacionalidad.DataSource= listaPromEdadNac;

                lblProfesionConMasPersonas.Text = _profesionBLL.ObtenerProfesionConMasPersonas();
                lblProfesionConMenosPersonas.Text = _profesionBLL.ObtenerProfesionConMenosPersonas();

                Dictionary<string, int> cantProf = _profesionBLL.ObtenerCantidadPersonasPorProfesion();
                var listaCantProf = cantProf.Select(kvp => new {Profesion=kvp.Key,Cantidad=kvp.Value}).ToList();
                dgvCantidadPersonasPorProfesion.DataSource= listaCantProf;
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al cargar las estadisticas: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 principal = new Form1();
            principal.Show();
            this.Close();
        }
    }
}
