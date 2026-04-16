namespace PetHealthPro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabPrincipal = new TabControl();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            txtEdadMascota = new TextBox();
            lbl_ID = new Label();
            btbEliminarMascota = new Button();
            lbl_Nombre = new Label();
            btbLimpiarMascota = new Button();
            lbl_Especie = new Label();
            btnActualizarMascota = new Button();
            txtIdMascota = new TextBox();
            btnGuardarMascota = new Button();
            txtNombreMascota = new TextBox();
            lbl_Raza = new Label();
            txtEspecieMascota = new TextBox();
            lbl_Edad = new Label();
            txtContactoDueno = new TextBox();
            lbl_ContactoDueño = new Label();
            txtRazaMascota = new TextBox();
            lbl_codigoChip = new Label();
            txtCodigoChip = new TextBox();
            dgvMascotas = new DataGridView();
            tabPage2 = new TabPage();
            groupBox2 = new GroupBox();
            txtTurno = new TextBox();
            label1 = new Label();
            button1 = new Button();
            lbl_NombreServicio = new Label();
            button2 = new Button();
            lbl_CodigoServicio = new Label();
            button3 = new Button();
            txtIdServicio = new TextBox();
            button4 = new Button();
            txtNombreServicio = new TextBox();
            lbl_Veterinario = new Label();
            txtCodigoServicio = new TextBox();
            lbl_Turno = new Label();
            txtConsultorio = new TextBox();
            lbl_Consultorio = new Label();
            txtVeterinario = new TextBox();
            lbl_Costo = new Label();
            txtCostoServicio = new TextBox();
            dgvServicios = new DataGridView();
            tabPage3 = new TabPage();
            groupBox3 = new GroupBox();
            txtDiagnosticoFinal = new TextBox();
            lbl_IdConsulta = new Label();
            button5 = new Button();
            lbl_IdMascota = new Label();
            button6 = new Button();
            lbl_IdServicioConsulta = new Label();
            button7 = new Button();
            txtIdConsulta = new TextBox();
            button8 = new Button();
            txtIdMascotaConsulta = new TextBox();
            lbl_Temperatura = new Label();
            txtIdServicioConsulta = new TextBox();
            lbl_DiagnosticoFinal = new Label();
            txtObservaciones = new TextBox();
            lbl_Observaciones = new Label();
            txtTemperatura = new TextBox();
            lbl_Peso = new Label();
            txtPeso = new TextBox();
            dgvConsultas = new DataGridView();
            tabPrincipal.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            tabPage2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            tabPage3.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).BeginInit();
            SuspendLayout();
            // 
            // tabPrincipal
            // 
            tabPrincipal.Controls.Add(tabPage1);
            tabPrincipal.Controls.Add(tabPage2);
            tabPrincipal.Controls.Add(tabPage3);
            tabPrincipal.Dock = DockStyle.Fill;
            tabPrincipal.Location = new Point(0, 0);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(800, 450);
            tabPrincipal.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(dgvMascotas);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 422);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtEdadMascota);
            groupBox1.Controls.Add(lbl_ID);
            groupBox1.Controls.Add(btbEliminarMascota);
            groupBox1.Controls.Add(lbl_Nombre);
            groupBox1.Controls.Add(btbLimpiarMascota);
            groupBox1.Controls.Add(lbl_Especie);
            groupBox1.Controls.Add(btnActualizarMascota);
            groupBox1.Controls.Add(txtIdMascota);
            groupBox1.Controls.Add(btnGuardarMascota);
            groupBox1.Controls.Add(txtNombreMascota);
            groupBox1.Controls.Add(lbl_Raza);
            groupBox1.Controls.Add(txtEspecieMascota);
            groupBox1.Controls.Add(lbl_Edad);
            groupBox1.Controls.Add(txtContactoDueno);
            groupBox1.Controls.Add(lbl_ContactoDueño);
            groupBox1.Controls.Add(txtRazaMascota);
            groupBox1.Controls.Add(lbl_codigoChip);
            groupBox1.Controls.Add(txtCodigoChip);
            groupBox1.Location = new Point(17, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(217, 326);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Mascotas";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtEdadMascota
            // 
            txtEdadMascota.Location = new Point(43, 175);
            txtEdadMascota.Name = "txtEdadMascota";
            txtEdadMascota.Size = new Size(100, 23);
            txtEdadMascota.TabIndex = 9;
            txtEdadMascota.TextChanged += textBox7_TextChanged;
            // 
            // lbl_ID
            // 
            lbl_ID.AutoSize = true;
            lbl_ID.Location = new Point(6, 24);
            lbl_ID.Name = "lbl_ID";
            lbl_ID.Size = new Size(18, 15);
            lbl_ID.TabIndex = 0;
            lbl_ID.Text = "ID";
            // 
            // btbEliminarMascota
            // 
            btbEliminarMascota.Location = new Point(6, 275);
            btbEliminarMascota.Name = "btbEliminarMascota";
            btbEliminarMascota.Size = new Size(75, 23);
            btbEliminarMascota.TabIndex = 19;
            btbEliminarMascota.Text = "Eliminar";
            btbEliminarMascota.UseVisualStyleBackColor = true;
            btbEliminarMascota.Click += btbEliminarMascota_Click;
            // 
            // lbl_Nombre
            // 
            lbl_Nombre.AutoSize = true;
            lbl_Nombre.Location = new Point(6, 57);
            lbl_Nombre.Name = "lbl_Nombre";
            lbl_Nombre.Size = new Size(51, 15);
            lbl_Nombre.TabIndex = 1;
            lbl_Nombre.Text = "Nombre";
            lbl_Nombre.Click += label1_Click;
            // 
            // btbLimpiarMascota
            // 
            btbLimpiarMascota.Location = new Point(88, 275);
            btbLimpiarMascota.Name = "btbLimpiarMascota";
            btbLimpiarMascota.Size = new Size(75, 23);
            btbLimpiarMascota.TabIndex = 18;
            btbLimpiarMascota.Text = "Limpiar";
            btbLimpiarMascota.UseVisualStyleBackColor = true;
            btbLimpiarMascota.Click += btbLimpiarMascota_Click;
            // 
            // lbl_Especie
            // 
            lbl_Especie.AutoSize = true;
            lbl_Especie.Location = new Point(6, 82);
            lbl_Especie.Name = "lbl_Especie";
            lbl_Especie.Size = new Size(46, 15);
            lbl_Especie.TabIndex = 2;
            lbl_Especie.Text = "Especie";
            // 
            // btnActualizarMascota
            // 
            btnActualizarMascota.Location = new Point(88, 246);
            btnActualizarMascota.Name = "btnActualizarMascota";
            btnActualizarMascota.Size = new Size(75, 23);
            btnActualizarMascota.TabIndex = 17;
            btnActualizarMascota.Text = "Actualizar";
            btnActualizarMascota.UseVisualStyleBackColor = true;
            btnActualizarMascota.Click += btnActualizarMascota_Click;
            // 
            // txtIdMascota
            // 
            txtIdMascota.Location = new Point(30, 21);
            txtIdMascota.Name = "txtIdMascota";
            txtIdMascota.ReadOnly = true;
            txtIdMascota.Size = new Size(100, 23);
            txtIdMascota.TabIndex = 3;
            // 
            // btnGuardarMascota
            // 
            btnGuardarMascota.Location = new Point(6, 246);
            btnGuardarMascota.Name = "btnGuardarMascota";
            btnGuardarMascota.Size = new Size(75, 23);
            btnGuardarMascota.TabIndex = 16;
            btnGuardarMascota.Text = "Guardar";
            btnGuardarMascota.UseVisualStyleBackColor = true;
            btnGuardarMascota.Click += btnGuardarMascota_Click;
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.Location = new Point(63, 54);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(100, 23);
            txtNombreMascota.TabIndex = 4;
            // 
            // lbl_Raza
            // 
            lbl_Raza.AutoSize = true;
            lbl_Raza.Location = new Point(6, 145);
            lbl_Raza.Name = "lbl_Raza";
            lbl_Raza.Size = new Size(31, 15);
            lbl_Raza.TabIndex = 15;
            lbl_Raza.Text = "Raza";
            lbl_Raza.Click += label6_Click;
            // 
            // txtEspecieMascota
            // 
            txtEspecieMascota.Location = new Point(63, 82);
            txtEspecieMascota.Name = "txtEspecieMascota";
            txtEspecieMascota.Size = new Size(100, 23);
            txtEspecieMascota.TabIndex = 5;
            // 
            // lbl_Edad
            // 
            lbl_Edad.AutoSize = true;
            lbl_Edad.Location = new Point(4, 179);
            lbl_Edad.Name = "lbl_Edad";
            lbl_Edad.Size = new Size(33, 15);
            lbl_Edad.TabIndex = 13;
            lbl_Edad.Text = "Edad\n";
            // 
            // txtContactoDueno
            // 
            txtContactoDueno.Location = new Point(106, 210);
            txtContactoDueno.Name = "txtContactoDueno";
            txtContactoDueno.Size = new Size(100, 23);
            txtContactoDueno.TabIndex = 6;
            // 
            // lbl_ContactoDueño
            // 
            lbl_ContactoDueño.AutoSize = true;
            lbl_ContactoDueño.Location = new Point(6, 213);
            lbl_ContactoDueño.Name = "lbl_ContactoDueño";
            lbl_ContactoDueño.Size = new Size(94, 15);
            lbl_ContactoDueño.TabIndex = 11;
            lbl_ContactoDueño.Text = "Contacto Dueño";
            // 
            // txtRazaMascota
            // 
            txtRazaMascota.Location = new Point(43, 140);
            txtRazaMascota.Name = "txtRazaMascota";
            txtRazaMascota.Size = new Size(100, 23);
            txtRazaMascota.TabIndex = 7;
            // 
            // lbl_codigoChip
            // 
            lbl_codigoChip.AutoSize = true;
            lbl_codigoChip.Location = new Point(6, 114);
            lbl_codigoChip.Name = "lbl_codigoChip";
            lbl_codigoChip.Size = new Size(74, 15);
            lbl_codigoChip.TabIndex = 10;
            lbl_codigoChip.Text = "Código Chip\n";
            // 
            // txtCodigoChip
            // 
            txtCodigoChip.Location = new Point(86, 111);
            txtCodigoChip.Name = "txtCodigoChip";
            txtCodigoChip.Size = new Size(100, 23);
            txtCodigoChip.TabIndex = 8;
            // 
            // dgvMascotas
            // 
            dgvMascotas.AllowUserToResizeRows = false;
            dgvMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMascotas.Location = new Point(252, 49);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.ReadOnly = true;
            dgvMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotas.Size = new Size(532, 316);
            dgvMascotas.TabIndex = 20;
            dgvMascotas.CellClick += dgvMascotas_CellClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Controls.Add(dgvServicios);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTurno);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(lbl_NombreServicio);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(lbl_CodigoServicio);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(txtIdServicio);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(txtNombreServicio);
            groupBox2.Controls.Add(lbl_Veterinario);
            groupBox2.Controls.Add(txtCodigoServicio);
            groupBox2.Controls.Add(lbl_Turno);
            groupBox2.Controls.Add(txtConsultorio);
            groupBox2.Controls.Add(lbl_Consultorio);
            groupBox2.Controls.Add(txtVeterinario);
            groupBox2.Controls.Add(lbl_Costo);
            groupBox2.Controls.Add(txtCostoServicio);
            groupBox2.Location = new Point(13, 48);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(217, 326);
            groupBox2.TabIndex = 23;
            groupBox2.TabStop = false;
            groupBox2.Text = "Servicios";
            // 
            // txtTurno
            // 
            txtTurno.Location = new Point(50, 176);
            txtTurno.Name = "txtTurno";
            txtTurno.Size = new Size(100, 23);
            txtTurno.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // button1
            // 
            button1.Location = new Point(6, 275);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 19;
            button1.Text = "Eliminar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbl_NombreServicio
            // 
            lbl_NombreServicio.AutoSize = true;
            lbl_NombreServicio.Location = new Point(6, 57);
            lbl_NombreServicio.Name = "lbl_NombreServicio";
            lbl_NombreServicio.Size = new Size(95, 15);
            lbl_NombreServicio.TabIndex = 1;
            lbl_NombreServicio.Text = "Nombre Servicio";
            // 
            // button2
            // 
            button2.Location = new Point(88, 275);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 18;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // lbl_CodigoServicio
            // 
            lbl_CodigoServicio.AutoSize = true;
            lbl_CodigoServicio.Location = new Point(6, 82);
            lbl_CodigoServicio.Name = "lbl_CodigoServicio";
            lbl_CodigoServicio.Size = new Size(90, 15);
            lbl_CodigoServicio.TabIndex = 2;
            lbl_CodigoServicio.Text = "Código Servicio";
            // 
            // button3
            // 
            button3.Location = new Point(88, 246);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 17;
            button3.Text = "Actualizar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // txtIdServicio
            // 
            txtIdServicio.Location = new Point(30, 21);
            txtIdServicio.Name = "txtIdServicio";
            txtIdServicio.ReadOnly = true;
            txtIdServicio.Size = new Size(100, 23);
            txtIdServicio.TabIndex = 3;
            // 
            // button4
            // 
            button4.Location = new Point(6, 246);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 16;
            button4.Text = "Guardar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // txtNombreServicio
            // 
            txtNombreServicio.Location = new Point(102, 54);
            txtNombreServicio.Name = "txtNombreServicio";
            txtNombreServicio.Size = new Size(100, 23);
            txtNombreServicio.TabIndex = 4;
            // 
            // lbl_Veterinario
            // 
            lbl_Veterinario.AutoSize = true;
            lbl_Veterinario.Location = new Point(6, 145);
            lbl_Veterinario.Name = "lbl_Veterinario";
            lbl_Veterinario.Size = new Size(63, 15);
            lbl_Veterinario.TabIndex = 15;
            lbl_Veterinario.Text = "Veterinario";
            // 
            // txtCodigoServicio
            // 
            txtCodigoServicio.Location = new Point(102, 82);
            txtCodigoServicio.Name = "txtCodigoServicio";
            txtCodigoServicio.Size = new Size(100, 23);
            txtCodigoServicio.TabIndex = 5;
            // 
            // lbl_Turno
            // 
            lbl_Turno.AutoSize = true;
            lbl_Turno.Location = new Point(4, 179);
            lbl_Turno.Name = "lbl_Turno";
            lbl_Turno.Size = new Size(38, 15);
            lbl_Turno.TabIndex = 13;
            lbl_Turno.Text = "Turno";
            // 
            // txtConsultorio
            // 
            txtConsultorio.Location = new Point(81, 210);
            txtConsultorio.Name = "txtConsultorio";
            txtConsultorio.Size = new Size(100, 23);
            txtConsultorio.TabIndex = 6;
            // 
            // lbl_Consultorio
            // 
            lbl_Consultorio.AutoSize = true;
            lbl_Consultorio.Location = new Point(6, 213);
            lbl_Consultorio.Name = "lbl_Consultorio";
            lbl_Consultorio.Size = new Size(69, 15);
            lbl_Consultorio.TabIndex = 11;
            lbl_Consultorio.Text = "Consultorio";
            // 
            // txtVeterinario
            // 
            txtVeterinario.Location = new Point(75, 140);
            txtVeterinario.Name = "txtVeterinario";
            txtVeterinario.Size = new Size(100, 23);
            txtVeterinario.TabIndex = 7;
            // 
            // lbl_Costo
            // 
            lbl_Costo.AutoSize = true;
            lbl_Costo.Location = new Point(6, 114);
            lbl_Costo.Name = "lbl_Costo";
            lbl_Costo.Size = new Size(38, 15);
            lbl_Costo.TabIndex = 10;
            lbl_Costo.Text = "Costo";
            // 
            // txtCostoServicio
            // 
            txtCostoServicio.Location = new Point(50, 111);
            txtCostoServicio.Name = "txtCostoServicio";
            txtCostoServicio.Size = new Size(100, 23);
            txtCostoServicio.TabIndex = 8;
            // 
            // dgvServicios
            // 
            dgvServicios.AllowUserToResizeRows = false;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicios.Location = new Point(248, 58);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.Size = new Size(532, 316);
            dgvServicios.TabIndex = 22;
            dgvServicios.CellClick += dgvServicios_CellClick;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox3);
            tabPage3.Controls.Add(dgvConsultas);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(792, 422);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtDiagnosticoFinal);
            groupBox3.Controls.Add(lbl_IdConsulta);
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(lbl_IdMascota);
            groupBox3.Controls.Add(button6);
            groupBox3.Controls.Add(lbl_IdServicioConsulta);
            groupBox3.Controls.Add(button7);
            groupBox3.Controls.Add(txtIdConsulta);
            groupBox3.Controls.Add(button8);
            groupBox3.Controls.Add(txtIdMascotaConsulta);
            groupBox3.Controls.Add(lbl_Temperatura);
            groupBox3.Controls.Add(txtIdServicioConsulta);
            groupBox3.Controls.Add(lbl_DiagnosticoFinal);
            groupBox3.Controls.Add(txtObservaciones);
            groupBox3.Controls.Add(lbl_Observaciones);
            groupBox3.Controls.Add(txtTemperatura);
            groupBox3.Controls.Add(lbl_Peso);
            groupBox3.Controls.Add(txtPeso);
            groupBox3.Location = new Point(13, 48);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(217, 326);
            groupBox3.TabIndex = 25;
            groupBox3.TabStop = false;
            groupBox3.Text = "Consultas";
            // 
            // txtDiagnosticoFinal
            // 
            txtDiagnosticoFinal.Location = new Point(108, 176);
            txtDiagnosticoFinal.Name = "txtDiagnosticoFinal";
            txtDiagnosticoFinal.Size = new Size(100, 23);
            txtDiagnosticoFinal.TabIndex = 9;
            // 
            // lbl_IdConsulta
            // 
            lbl_IdConsulta.AutoSize = true;
            lbl_IdConsulta.Location = new Point(6, 24);
            lbl_IdConsulta.Name = "lbl_IdConsulta";
            lbl_IdConsulta.Size = new Size(68, 15);
            lbl_IdConsulta.TabIndex = 0;
            lbl_IdConsulta.Text = "ID Consulta";
            // 
            // button5
            // 
            button5.Location = new Point(6, 275);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 19;
            button5.Text = "Eliminar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // lbl_IdMascota
            // 
            lbl_IdMascota.AutoSize = true;
            lbl_IdMascota.Location = new Point(6, 57);
            lbl_IdMascota.Name = "lbl_IdMascota";
            lbl_IdMascota.Size = new Size(69, 15);
            lbl_IdMascota.TabIndex = 1;
            lbl_IdMascota.Text = "ID Mascota ";
            // 
            // button6
            // 
            button6.Location = new Point(88, 275);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 18;
            button6.Text = "Limpiar";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // lbl_IdServicioConsulta
            // 
            lbl_IdServicioConsulta.AutoSize = true;
            lbl_IdServicioConsulta.Location = new Point(6, 82);
            lbl_IdServicioConsulta.Name = "lbl_IdServicioConsulta";
            lbl_IdServicioConsulta.Size = new Size(65, 15);
            lbl_IdServicioConsulta.TabIndex = 2;
            lbl_IdServicioConsulta.Text = "ID Servicio ";
            // 
            // button7
            // 
            button7.Location = new Point(88, 246);
            button7.Name = "button7";
            button7.Size = new Size(75, 23);
            button7.TabIndex = 17;
            button7.Text = "Actualizar";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // txtIdConsulta
            // 
            txtIdConsulta.Location = new Point(75, 21);
            txtIdConsulta.Name = "txtIdConsulta";
            txtIdConsulta.ReadOnly = true;
            txtIdConsulta.Size = new Size(100, 23);
            txtIdConsulta.TabIndex = 3;
            // 
            // button8
            // 
            button8.Location = new Point(6, 246);
            button8.Name = "button8";
            button8.Size = new Size(75, 23);
            button8.TabIndex = 16;
            button8.Text = "Guardar";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // txtIdMascotaConsulta
            // 
            txtIdMascotaConsulta.Location = new Point(75, 53);
            txtIdMascotaConsulta.Name = "txtIdMascotaConsulta";
            txtIdMascotaConsulta.Size = new Size(100, 23);
            txtIdMascotaConsulta.TabIndex = 4;
            txtIdMascotaConsulta.TextChanged += txtMascotaConsulta_TextChanged;
            // 
            // lbl_Temperatura
            // 
            lbl_Temperatura.AutoSize = true;
            lbl_Temperatura.Location = new Point(6, 145);
            lbl_Temperatura.Name = "lbl_Temperatura";
            lbl_Temperatura.Size = new Size(76, 15);
            lbl_Temperatura.TabIndex = 15;
            lbl_Temperatura.Text = "Temperatura ";
            // 
            // txtIdServicioConsulta
            // 
            txtIdServicioConsulta.Location = new Point(75, 79);
            txtIdServicioConsulta.Name = "txtIdServicioConsulta";
            txtIdServicioConsulta.Size = new Size(100, 23);
            txtIdServicioConsulta.TabIndex = 5;
            // 
            // lbl_DiagnosticoFinal
            // 
            lbl_DiagnosticoFinal.AutoSize = true;
            lbl_DiagnosticoFinal.Location = new Point(4, 179);
            lbl_DiagnosticoFinal.Name = "lbl_DiagnosticoFinal";
            lbl_DiagnosticoFinal.Size = new Size(98, 15);
            lbl_DiagnosticoFinal.TabIndex = 13;
            lbl_DiagnosticoFinal.Text = "Diagnóstico Final";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(99, 210);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(100, 23);
            txtObservaciones.TabIndex = 6;
            // 
            // lbl_Observaciones
            // 
            lbl_Observaciones.AutoSize = true;
            lbl_Observaciones.Location = new Point(6, 213);
            lbl_Observaciones.Name = "lbl_Observaciones";
            lbl_Observaciones.Size = new Size(87, 15);
            lbl_Observaciones.TabIndex = 11;
            lbl_Observaciones.Text = "Observaciones ";
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(81, 142);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(100, 23);
            txtTemperatura.TabIndex = 7;
            // 
            // lbl_Peso
            // 
            lbl_Peso.AutoSize = true;
            lbl_Peso.Location = new Point(6, 114);
            lbl_Peso.Name = "lbl_Peso";
            lbl_Peso.Size = new Size(32, 15);
            lbl_Peso.TabIndex = 10;
            lbl_Peso.Text = "Peso";
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(50, 111);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(100, 23);
            txtPeso.TabIndex = 8;
            // 
            // dgvConsultas
            // 
            dgvConsultas.AllowUserToResizeRows = false;
            dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConsultas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvConsultas.Location = new Point(248, 58);
            dgvConsultas.Name = "dgvConsultas";
            dgvConsultas.ReadOnly = true;
            dgvConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConsultas.Size = new Size(532, 316);
            dgvConsultas.TabIndex = 24;
            dgvConsultas.CellClick += dgvConsultas_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabPrincipal);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            tabPrincipal.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            tabPage2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            tabPage3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConsultas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabPrincipal;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label lbl_ID;
        private Label lbl_Nombre;
        private Label lbl_Raza;
        private Label label5;
        private Label lbl_Edad;
        private Label label3;
        private Label lbl_ContactoDueño;
        private Label lbl_codigoChip;
        private TextBox txtEdadMascota;
        private TextBox txtCodigoChip;
        private TextBox txtRazaMascota;
        private TextBox txtContactoDueno;
        private TextBox txtEspecieMascota;
        private TextBox txtNombreMascota;
        private TextBox txtIdMascota;
        private Label lbl_Especie;
        private DataGridView dgvMascotas;
        private Button btbEliminarMascota;
        private Button btbLimpiarMascota;
        private Button btnActualizarMascota;
        private Button btnGuardarMascota;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtTurno;
        private Label label1;
        private Button button1;
        private Label lbl_NombreServicio;
        private Button button2;
        private Label lbl_CodigoServicio;
        private Button button3;
        private TextBox txtIdServicio;
        private Button button4;
        private TextBox txtNombreServicio;
        private Label lbl_Veterinario;
        private TextBox txtCodigoServicio;
        private Label lbl_Turno;
        private TextBox txtConsultorio;
        private Label lbl_Consultorio;
        private TextBox txtVeterinario;
        private Label lbl_Costo;
        private TextBox txtCostoServicio;
        private DataGridView dgvServicios;
        private TabPage tabPage3;
        private GroupBox groupBox3;
        private TextBox txtDiagnosticoFinal;
        private Label lbl_IdConsulta;
        private Button button5;
        private Label lbl_IdMascota;
        private Button button6;
        private Label lbl_IdServicioConsulta;
        private Button button7;
        private TextBox txtIdConsulta;
        private Button button8;
        private TextBox txtIdMascotaConsulta;
        private Label lbl_Temperatura;
        private TextBox txtIdServicioConsulta;
        private Label lbl_DiagnosticoFinal;
        private TextBox txtObservaciones;
        private Label lbl_Observaciones;
        private TextBox txtTemperatura;
        private Label lbl_Peso;
        private TextBox txtPeso;
        private DataGridView dgvConsultas;
    }
}
