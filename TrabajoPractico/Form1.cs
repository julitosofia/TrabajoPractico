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
    public partial class Form1 : Form
    {
        private PersonaBLL _personaBLL;
        private NacionalidadBLL _nacionalidadBLL;
        private ProfesionBLL _profesionBLL;
        public Form1()
        {
            InitializeComponent();
            _personaBLL = new PersonaBLL();
            _nacionalidadBLL = new NacionalidadBLL();
            _profesionBLL = new ProfesionBLL();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatosIniciales();
        }
        private void CargarDatosIniciales()
        {
            CargarComboBoxes();
            CargarDataGridViews();
        }

        private void CargarComboBoxes()
        {
            cmbSexo.Items.Clear();
            cmbSexo.Items.Add("Masculino");
            cmbSexo.Items.Add("Femenino");
            cmbSexo.SelectedIndex = 0;

            try
            {
                List<NacionalidadBE> nacionalidades = _nacionalidadBLL.ObtenerTodasLasNacionalidades();
                cmbIdNacionalidad.DataSource = nacionalidades;
                cmbIdNacionalidad.DisplayMember = "Nacionalidad";
                cmbIdNacionalidad.ValueMember = "IdNacionalidad";

                List<ProfesionBE> profesiones = _profesionBLL.ObtenerTodasLasProfesiones();
                cmbIdProfesion.DataSource =profesiones;
                cmbIdProfesion.DisplayMember = "Profesion";
                cmbIdProfesion.ValueMember = "IdProfesion";

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al cargar los comboBox: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private void CargarDataGridViews()
        {
            try
            {
                dgvPersona.DataSource = _personaBLL.ObtenerTodasLasPersonas();

                dgvNacionalidad.DataSource = _nacionalidadBLL.ObtenerTodasLasNacionalidades();

                dgvProfesion.DataSource = _profesionBLL.ObtenerTodasLasProfesiones();

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al cargar los datagridviews: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarNacionalidad_Click(object sender, EventArgs e)
        {
            try
            {
                NacionalidadBE nacionalidad = new NacionalidadBE();
                nacionalidad.Nacionalidad = txtNacionalidad.Text;

                _nacionalidadBLL.AgregarNacionalidad(nacionalidad);

                MessageBox.Show("Nacionalidad agregada con éxito.");

                // Recargar los datos en ambos controles
                CargarDataGridViews();
                CargarComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar la nacionalidad: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificarNacionalidad_Click(object sender, EventArgs e)
        {
            try
            {
                NacionalidadBE nacionalidad = new NacionalidadBE();
                if(!int.TryParse(txtIdNacionalidad.Text,out int id))
                {
                    MessageBox.Show("El ID de la nacionalidad no es valido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                nacionalidad.IdNacionalidad = id;
                nacionalidad.Nacionalidad = txtNacionalidad.Text;
                _nacionalidadBLL.ModificarNacionalidad(nacionalidad);
                MessageBox.Show("Nacionalidad modificada con exito.");
                CargarDataGridViews();
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al modificar la nacionalidad: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnEliminarNacionalidad_Click(object sender, EventArgs e)
        {
            try
            {
                if(!int.TryParse(txtIdNacionalidad.Text,out int id))
                {
                    MessageBox.Show("El ID de la nacionalidad no es valido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult dialogResult = MessageBox.Show("Esta seguro que desea eliminar esta nacionalidad?", "Confirmar eliminacion", MessageBoxButtons.YesNo);
                if(dialogResult == DialogResult.Yes)
                {
                    _nacionalidadBLL.EliminarNacionalidad(id);
                    MessageBox.Show("Nacionalidad eliminada con exito.");
                    CargarDataGridViews();
                }

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al eliminar la nacionalidad: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarProfesion_Click(object sender, EventArgs e)
        {
            try
            {
                ProfesionBE profesion = new ProfesionBE();
                profesion.Profesion = txtProfesion.Text;
                _profesionBLL.AgregarProfesion(profesion);
                MessageBox.Show("Profesion agregada con exito.");
                CargarDataGridViews();
            }
            catch (Exception ep)
            {
                MessageBox.Show("Error al agregar la profesion: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificarProfesion_Click(object sender, EventArgs e)
        {
            try
            {
                ProfesionBE profesion = new ProfesionBE();
                if(!int.TryParse(txtIdProfesion.Text,out int id))
                {
                    MessageBox.Show("El ID de la profesion no es valido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                profesion.IdProfesion = id;
                profesion.Profesion = txtProfesion.Text;
                _profesionBLL.ModificarProfesion(profesion);
                MessageBox.Show("Profesion modificada con exito.");
                CargarDataGridViews();

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al modificar la profesion: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnEliminarProfesion_Click(object sender, EventArgs e)
        {
            try
            {
                if(!int.TryParse(txtIdProfesion.Text,out int id))
                {
                    MessageBox.Show("El ID de la profesion no es valido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult dialogResult = MessageBox.Show("Estas seguro que desea eliminar esta profesion?", "Confirmar eliminacion", MessageBoxButtons.YesNo);
                if(dialogResult == DialogResult.Yes)
                {
                    _profesionBLL.EliminarProfesion(id);
                    MessageBox.Show("Profesion eliminada con exito.");
                    CargarDataGridViews();
                }
            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al eliminar la profesion: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnAgregarPersona_Click(object sender, EventArgs e)
        {
            try
            {
                PersonaBE persona = new PersonaBE();

                persona.NroDePersona = int.Parse(txtNroPersona.Text);
                persona.Nombre = txtNombre.Text;
                persona.Apellido = txtApellido.Text;
                persona.Edad = int.Parse(txtEdad.Text);
                persona.Sexo = cmbSexo.SelectedItem.ToString();

                persona.IdNacionalidad = new NacionalidadBE
                {
                    IdNacionalidad = (int)cmbIdNacionalidad.SelectedValue
                };
                persona.IdProfesion = new ProfesionBE
                {
                    IdProfesion = (int)cmbIdProfesion.SelectedValue
                };

                _personaBLL.AgregarPersona(persona);
                MessageBox.Show("Persona agregada con exito.");
                CargarDataGridViews();

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al agregar la persona: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnModificarPersona_Click(object sender, EventArgs e)
        {
            try
            {
                PersonaBE persona = new PersonaBE();

                persona.NroDePersona = int.Parse(txtNroPersona.Text);
                persona.Nombre = txtNombre.Text;
                persona.Apellido = txtApellido.Text;
                persona.Edad = int.Parse(txtEdad.Text);
                persona.Sexo = cmbSexo.SelectedItem.ToString();

                persona.IdNacionalidad = new NacionalidadBE { IdNacionalidad = (int)cmbIdNacionalidad.SelectedValue };
                persona.IdProfesion = new ProfesionBE { IdProfesion = (int)cmbIdProfesion.SelectedValue };

                _personaBLL.ModificarPersona(persona);
                MessageBox.Show("Persona modificada con exito.");
                CargarDataGridViews();


            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al modificar la persona: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarPersona_Click(object sender, EventArgs e)
        {
            try
            {
                if(!int.TryParse(txtNroPersona.Text,out int nroPersona))
                {
                    MessageBox.Show("El numero de persona no es valido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DialogResult dialogResult = MessageBox.Show("Esta seguro que desea eliminar esta persona?", "Confirmar eliminacion", MessageBoxButtons.YesNo);
                if(dialogResult == DialogResult.Yes)
                {
                    _personaBLL.EliminarPersona(nroPersona);
                    MessageBox.Show("Persona eliminada con exito.");
                    CargarDataGridViews();
                }

            }
            catch(Exception ep)
            {
                MessageBox.Show("Error al eliminar la persona: " + ep.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            FormEstadisticas formEstadisticas = new FormEstadisticas();

            formEstadisticas.Show();
            this.Hide();
        }

        private void dgvNacionalidad_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex>=0)
            {
                DataGridViewRow row = this.dgvNacionalidad.Rows[e.RowIndex];

                txtIdNacionalidad.Text = row.Cells["IdNacionalidad"].Value.ToString();
                txtNacionalidad.Text = row.Cells["Nacionalidad"].Value.ToString();
            }
        }

        private void dgvProfesion_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvProfesion.Rows[e.RowIndex];

                txtIdProfesion.Text = row.Cells["IdProfesion"].Value.ToString();
                txtProfesion.Text = row.Cells["Profesion"].Value.ToString();
            }

        }
    }
}
