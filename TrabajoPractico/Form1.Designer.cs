namespace TrabajoPractico
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNroPersona = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.txtIdProfesion = new System.Windows.Forms.TextBox();
            this.txtProfesion = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtIdNacionalidad = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtNacionalidad = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnAgregarPersona = new System.Windows.Forms.Button();
            this.btnModificarPersona = new System.Windows.Forms.Button();
            this.btnEliminarPersona = new System.Windows.Forms.Button();
            this.btnEstadisticas = new System.Windows.Forms.Button();
            this.dgvPersona = new System.Windows.Forms.DataGridView();
            this.btnEliminarNacionalidad = new System.Windows.Forms.Button();
            this.btnModificarNacionalidad = new System.Windows.Forms.Button();
            this.btnAgregarNacionalidad = new System.Windows.Forms.Button();
            this.btnEliminarProfesion = new System.Windows.Forms.Button();
            this.btnModificarProfesion = new System.Windows.Forms.Button();
            this.btnAgregarProfesion = new System.Windows.Forms.Button();
            this.cmbIdNacionalidad = new System.Windows.Forms.ComboBox();
            this.cmbIdProfesion = new System.Windows.Forms.ComboBox();
            this.dgvProfesion = new System.Windows.Forms.DataGridView();
            this.dgvNacionalidad = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersona)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfesion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNacionalidad)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNroPersona
            // 
            this.txtNroPersona.Location = new System.Drawing.Point(20, 36);
            this.txtNroPersona.Name = "txtNroPersona";
            this.txtNroPersona.Size = new System.Drawing.Size(100, 20);
            this.txtNroPersona.TabIndex = 0;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(20, 79);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 1;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(20, 125);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(100, 20);
            this.txtApellido.TabIndex = 2;
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(20, 167);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(100, 20);
            this.txtEdad.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nro Persona";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Apellido";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Edad";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Sexo";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 231);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "IdNacionalidad";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 272);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "IdProfesion";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbIdProfesion);
            this.groupBox1.Controls.Add(this.cmbIdNacionalidad);
            this.groupBox1.Controls.Add(this.cmbSexo);
            this.groupBox1.Controls.Add(this.btnEstadisticas);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnEliminarPersona);
            this.groupBox1.Controls.Add(this.txtNroPersona);
            this.groupBox1.Controls.Add(this.btnModificarPersona);
            this.groupBox1.Controls.Add(this.btnAgregarPersona);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtApellido);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtEdad);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(184, 435);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Persona";
            // 
            // cmbSexo
            // 
            this.cmbSexo.FormattingEnabled = true;
            this.cmbSexo.Location = new System.Drawing.Point(20, 207);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(121, 21);
            this.cmbSexo.TabIndex = 14;
            // 
            // txtIdProfesion
            // 
            this.txtIdProfesion.Location = new System.Drawing.Point(36, 44);
            this.txtIdProfesion.Name = "txtIdProfesion";
            this.txtIdProfesion.Size = new System.Drawing.Size(100, 20);
            this.txtIdProfesion.TabIndex = 15;
            // 
            // txtProfesion
            // 
            this.txtProfesion.Location = new System.Drawing.Point(36, 87);
            this.txtProfesion.Name = "txtProfesion";
            this.txtProfesion.Size = new System.Drawing.Size(100, 20);
            this.txtProfesion.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(36, 71);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(51, 13);
            this.label8.TabIndex = 18;
            this.label8.Text = "Profesion";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(36, 31);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "IdProfesion";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEliminarProfesion);
            this.groupBox2.Controls.Add(this.btnModificarProfesion);
            this.groupBox2.Controls.Add(this.btnAgregarProfesion);
            this.groupBox2.Controls.Add(this.txtIdProfesion);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtProfesion);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Location = new System.Drawing.Point(202, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 203);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Profesion";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnEliminarNacionalidad);
            this.groupBox3.Controls.Add(this.txtIdNacionalidad);
            this.groupBox3.Controls.Add(this.btnModificarNacionalidad);
            this.groupBox3.Controls.Add(this.btnAgregarNacionalidad);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtNacionalidad);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Location = new System.Drawing.Point(202, 219);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 219);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Nacionalidad";
            // 
            // txtIdNacionalidad
            // 
            this.txtIdNacionalidad.Location = new System.Drawing.Point(36, 44);
            this.txtIdNacionalidad.Name = "txtIdNacionalidad";
            this.txtIdNacionalidad.Size = new System.Drawing.Size(100, 20);
            this.txtIdNacionalidad.TabIndex = 15;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(36, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "IdNacionalidad";
            // 
            // txtNacionalidad
            // 
            this.txtNacionalidad.Location = new System.Drawing.Point(36, 87);
            this.txtNacionalidad.Name = "txtNacionalidad";
            this.txtNacionalidad.Size = new System.Drawing.Size(100, 20);
            this.txtNacionalidad.TabIndex = 16;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(36, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 13);
            this.label11.TabIndex = 18;
            this.label11.Text = "Nacionalidad";
            // 
            // btnAgregarPersona
            // 
            this.btnAgregarPersona.Location = new System.Drawing.Point(20, 321);
            this.btnAgregarPersona.Name = "btnAgregarPersona";
            this.btnAgregarPersona.Size = new System.Drawing.Size(142, 23);
            this.btnAgregarPersona.TabIndex = 21;
            this.btnAgregarPersona.Text = "Agregar Persona";
            this.btnAgregarPersona.UseVisualStyleBackColor = true;
            this.btnAgregarPersona.Click += new System.EventHandler(this.btnAgregarPersona_Click);
            // 
            // btnModificarPersona
            // 
            this.btnModificarPersona.Location = new System.Drawing.Point(20, 350);
            this.btnModificarPersona.Name = "btnModificarPersona";
            this.btnModificarPersona.Size = new System.Drawing.Size(142, 23);
            this.btnModificarPersona.TabIndex = 22;
            this.btnModificarPersona.Text = "Modificar Persona";
            this.btnModificarPersona.UseVisualStyleBackColor = true;
            this.btnModificarPersona.Click += new System.EventHandler(this.btnModificarPersona_Click);
            // 
            // btnEliminarPersona
            // 
            this.btnEliminarPersona.Location = new System.Drawing.Point(20, 379);
            this.btnEliminarPersona.Name = "btnEliminarPersona";
            this.btnEliminarPersona.Size = new System.Drawing.Size(142, 23);
            this.btnEliminarPersona.TabIndex = 23;
            this.btnEliminarPersona.Text = "Elminar Persona";
            this.btnEliminarPersona.UseVisualStyleBackColor = true;
            this.btnEliminarPersona.Click += new System.EventHandler(this.btnEliminarPersona_Click);
            // 
            // btnEstadisticas
            // 
            this.btnEstadisticas.Location = new System.Drawing.Point(20, 403);
            this.btnEstadisticas.Name = "btnEstadisticas";
            this.btnEstadisticas.Size = new System.Drawing.Size(142, 23);
            this.btnEstadisticas.TabIndex = 24;
            this.btnEstadisticas.Text = "Estadisticas";
            this.btnEstadisticas.UseVisualStyleBackColor = true;
            this.btnEstadisticas.Click += new System.EventHandler(this.btnEstadisticas_Click);
            // 
            // dgvPersona
            // 
            this.dgvPersona.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersona.Location = new System.Drawing.Point(408, 13);
            this.dgvPersona.Name = "dgvPersona";
            this.dgvPersona.Size = new System.Drawing.Size(617, 243);
            this.dgvPersona.TabIndex = 25;
            // 
            // btnEliminarNacionalidad
            // 
            this.btnEliminarNacionalidad.Location = new System.Drawing.Point(20, 182);
            this.btnEliminarNacionalidad.Name = "btnEliminarNacionalidad";
            this.btnEliminarNacionalidad.Size = new System.Drawing.Size(145, 23);
            this.btnEliminarNacionalidad.TabIndex = 27;
            this.btnEliminarNacionalidad.Text = "Elminar Nacionalidad";
            this.btnEliminarNacionalidad.UseVisualStyleBackColor = true;
            this.btnEliminarNacionalidad.Click += new System.EventHandler(this.btnEliminarNacionalidad_Click);
            // 
            // btnModificarNacionalidad
            // 
            this.btnModificarNacionalidad.Location = new System.Drawing.Point(20, 153);
            this.btnModificarNacionalidad.Name = "btnModificarNacionalidad";
            this.btnModificarNacionalidad.Size = new System.Drawing.Size(145, 23);
            this.btnModificarNacionalidad.TabIndex = 26;
            this.btnModificarNacionalidad.Text = "Modificar Nacionalidad";
            this.btnModificarNacionalidad.UseVisualStyleBackColor = true;
            this.btnModificarNacionalidad.Click += new System.EventHandler(this.btnModificarNacionalidad_Click);
            // 
            // btnAgregarNacionalidad
            // 
            this.btnAgregarNacionalidad.Location = new System.Drawing.Point(20, 124);
            this.btnAgregarNacionalidad.Name = "btnAgregarNacionalidad";
            this.btnAgregarNacionalidad.Size = new System.Drawing.Size(145, 23);
            this.btnAgregarNacionalidad.TabIndex = 25;
            this.btnAgregarNacionalidad.Text = "Agregar Nacionalidad";
            this.btnAgregarNacionalidad.UseVisualStyleBackColor = true;
            this.btnAgregarNacionalidad.Click += new System.EventHandler(this.btnAgregarNacionalidad_Click);
            // 
            // btnEliminarProfesion
            // 
            this.btnEliminarProfesion.Location = new System.Drawing.Point(20, 169);
            this.btnEliminarProfesion.Name = "btnEliminarProfesion";
            this.btnEliminarProfesion.Size = new System.Drawing.Size(145, 23);
            this.btnEliminarProfesion.TabIndex = 26;
            this.btnEliminarProfesion.Text = "Elminar Profesion";
            this.btnEliminarProfesion.UseVisualStyleBackColor = true;
            this.btnEliminarProfesion.Click += new System.EventHandler(this.btnEliminarProfesion_Click);
            // 
            // btnModificarProfesion
            // 
            this.btnModificarProfesion.Location = new System.Drawing.Point(20, 140);
            this.btnModificarProfesion.Name = "btnModificarProfesion";
            this.btnModificarProfesion.Size = new System.Drawing.Size(145, 23);
            this.btnModificarProfesion.TabIndex = 25;
            this.btnModificarProfesion.Text = "Modificar Profesion";
            this.btnModificarProfesion.UseVisualStyleBackColor = true;
            this.btnModificarProfesion.Click += new System.EventHandler(this.btnModificarProfesion_Click);
            // 
            // btnAgregarProfesion
            // 
            this.btnAgregarProfesion.Location = new System.Drawing.Point(20, 111);
            this.btnAgregarProfesion.Name = "btnAgregarProfesion";
            this.btnAgregarProfesion.Size = new System.Drawing.Size(145, 23);
            this.btnAgregarProfesion.TabIndex = 24;
            this.btnAgregarProfesion.Text = "Agregar Profesion";
            this.btnAgregarProfesion.UseVisualStyleBackColor = true;
            this.btnAgregarProfesion.Click += new System.EventHandler(this.btnAgregarProfesion_Click);
            // 
            // cmbIdNacionalidad
            // 
            this.cmbIdNacionalidad.FormattingEnabled = true;
            this.cmbIdNacionalidad.Location = new System.Drawing.Point(20, 247);
            this.cmbIdNacionalidad.Name = "cmbIdNacionalidad";
            this.cmbIdNacionalidad.Size = new System.Drawing.Size(121, 21);
            this.cmbIdNacionalidad.TabIndex = 25;
            // 
            // cmbIdProfesion
            // 
            this.cmbIdProfesion.FormattingEnabled = true;
            this.cmbIdProfesion.Location = new System.Drawing.Point(20, 293);
            this.cmbIdProfesion.Name = "cmbIdProfesion";
            this.cmbIdProfesion.Size = new System.Drawing.Size(121, 21);
            this.cmbIdProfesion.TabIndex = 26;
            // 
            // dgvProfesion
            // 
            this.dgvProfesion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProfesion.Location = new System.Drawing.Point(408, 262);
            this.dgvProfesion.Name = "dgvProfesion";
            this.dgvProfesion.Size = new System.Drawing.Size(617, 243);
            this.dgvProfesion.TabIndex = 26;
            this.dgvProfesion.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProfesion_CellClick);
            // 
            // dgvNacionalidad
            // 
            this.dgvNacionalidad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNacionalidad.Location = new System.Drawing.Point(1031, 12);
            this.dgvNacionalidad.Name = "dgvNacionalidad";
            this.dgvNacionalidad.Size = new System.Drawing.Size(617, 243);
            this.dgvNacionalidad.TabIndex = 27;
            this.dgvNacionalidad.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNacionalidad_CellClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.ClientSize = new System.Drawing.Size(1678, 524);
            this.Controls.Add(this.dgvNacionalidad);
            this.Controls.Add(this.dgvProfesion);
            this.Controls.Add(this.dgvPersona);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersona)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfesion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNacionalidad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtNroPersona;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.TextBox txtIdProfesion;
        private System.Windows.Forms.TextBox txtProfesion;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtIdNacionalidad;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtNacionalidad;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnAgregarPersona;
        private System.Windows.Forms.Button btnModificarPersona;
        private System.Windows.Forms.Button btnEliminarPersona;
        private System.Windows.Forms.Button btnEstadisticas;
        private System.Windows.Forms.DataGridView dgvPersona;
        private System.Windows.Forms.ComboBox cmbIdProfesion;
        private System.Windows.Forms.ComboBox cmbIdNacionalidad;
        private System.Windows.Forms.Button btnEliminarProfesion;
        private System.Windows.Forms.Button btnModificarProfesion;
        private System.Windows.Forms.Button btnAgregarProfesion;
        private System.Windows.Forms.Button btnEliminarNacionalidad;
        private System.Windows.Forms.Button btnModificarNacionalidad;
        private System.Windows.Forms.Button btnAgregarNacionalidad;
        private System.Windows.Forms.DataGridView dgvProfesion;
        private System.Windows.Forms.DataGridView dgvNacionalidad;
    }
}

