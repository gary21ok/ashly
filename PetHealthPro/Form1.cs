using Microsoft.Data.Sqlite;
using System.Data;
using System.Windows.Forms;

namespace PetHealthPro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            tabPage1.Text = "Mascotas";
            tabPage2.Text = "Servicios";
            tabPage3.Text = "Consultas";

            CargarMascotas();
            CargarServicios();
            CargarConsultas();

        }


        private bool ExisteRegistro(string tabla, string campoId, string id)
        {
            string sql = $"SELECT COUNT(*) FROM {tabla} WHERE {campoId} = @Id";

            using var conexion = Database.ObtenerConexion();
            conexion.Open();

            using var comando = new Microsoft.Data.Sqlite.SqliteCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            int cantidad = Convert.ToInt32(comando.ExecuteScalar());

            return cantidad > 0;
        }


        private void CargarMascotas()
        {
            string sql = "SELECT * FROM Mascotas ORDER BY IdMascota DESC";
            dgvMascotas.DataSource = Database.EjecutarConsulta(sql);
        }

        private void CargarServicios()
        {
            string sql = "SELECT * FROM Servicios ORDER BY IdServicio DESC";
            dgvServicios.DataSource = Database.EjecutarConsulta(sql);
        }

        private void CargarConsultas()
        {
            string sql = "SELECT * FROM Consultas ORDER BY IdConsulta DESC";
            dgvConsultas.DataSource = Database.EjecutarConsulta(sql);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
        INSERT INTO Mascotas
        (Nombre, Especie, CodigoChip, Raza, Edad, ContactoDueno)
        VALUES
        (@Nombre, @Especie, @CodigoChip, @Raza, @Edad, @ContactoDueno)";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@Nombre", txtNombreMascota.Text.Trim()),
                    new SqliteParameter("@Especie", txtEspecieMascota.Text.Trim()),
                    new SqliteParameter("@CodigoChip", txtCodigoChip.Text.Trim()),
                    new SqliteParameter("@Raza", txtRazaMascota.Text.Trim()),
                    new SqliteParameter("@Edad", txtEdadMascota.Text.Trim()),
                    new SqliteParameter("@ContactoDueno", txtContactoDueno.Text.Trim())
                );

                MessageBox.Show("Mascota guardada correctamente.");

                CargarMascotas();
                LimpiarMascota();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar mascota: " + ex.Message);
            }
        }

        private void LimpiarMascota()
        {
            txtIdMascota.Clear();
            txtNombreMascota.Clear();
            txtEspecieMascota.Clear();
            txtCodigoChip.Clear();
            txtRazaMascota.Clear();
            txtEdadMascota.Clear();
            txtContactoDueno.Clear();
        }




        private void btbLimpiarMascota_Click(object sender, EventArgs e)
        {
            LimpiarMascota();

        }

        private void dgvMascotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvMascotas.Rows[e.RowIndex];

                txtIdMascota.Text = fila.Cells["IdMascota"].Value?.ToString();
                txtNombreMascota.Text = fila.Cells["Nombre"].Value?.ToString();
                txtEspecieMascota.Text = fila.Cells["Especie"].Value?.ToString();
                txtCodigoChip.Text = fila.Cells["CodigoChip"].Value?.ToString();
                txtRazaMascota.Text = fila.Cells["Raza"].Value?.ToString();
                txtEdadMascota.Text = fila.Cells["Edad"].Value?.ToString();
                txtContactoDueno.Text = fila.Cells["ContactoDueno"].Value?.ToString();
            }
        }

        private void btnActualizarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdMascota.Text))
                {
                    MessageBox.Show("Selecciona una mascota para actualizar.");
                    return;
                }

                string sql = @"
        UPDATE Mascotas SET
            Nombre = @Nombre,
            Especie = @Especie,
            CodigoChip = @CodigoChip,
            Raza = @Raza,
            Edad = @Edad,
            ContactoDueno = @ContactoDueno
        WHERE IdMascota = @IdMascota";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@Nombre", txtNombreMascota.Text.Trim()),
                    new SqliteParameter("@Especie", txtEspecieMascota.Text.Trim()),
                    new SqliteParameter("@CodigoChip", txtCodigoChip.Text.Trim()),
                    new SqliteParameter("@Raza", txtRazaMascota.Text.Trim()),
                    new SqliteParameter("@Edad", txtEdadMascota.Text.Trim()),
                    new SqliteParameter("@ContactoDueno", txtContactoDueno.Text.Trim()),
                    new SqliteParameter("@IdMascota", txtIdMascota.Text.Trim())
                );

                MessageBox.Show("Mascota actualizada correctamente.");

                CargarMascotas();
                LimpiarMascota();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar mascota: " + ex.Message);
            }
        }

        private void btbEliminarMascota_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdMascota.Text))
                {
                    MessageBox.Show("Selecciona una mascota para eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que deseas eliminar esta mascota?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                string sql = "DELETE FROM Mascotas WHERE IdMascota = @IdMascota";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@IdMascota", txtIdMascota.Text.Trim())
                );

                MessageBox.Show("Mascota eliminada correctamente.");

                CargarMascotas();
                LimpiarMascota();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar mascota: " + ex.Message);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
        INSERT INTO Servicios
        (NombreServicio, CodigoServicio, Costo, Veterinario, Turno, Consultorio)
        VALUES
        (@NombreServicio, @CodigoServicio, @Costo, @Veterinario, @Turno, @Consultorio)";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@NombreServicio", txtNombreServicio.Text.Trim()),
                    new SqliteParameter("@CodigoServicio", txtCodigoServicio.Text.Trim()),
                    new SqliteParameter("@Costo", txtCostoServicio.Text.Trim()),
                    new SqliteParameter("@Veterinario", txtVeterinario.Text.Trim()),
                    new SqliteParameter("@Turno", txtTurno.Text.Trim()),
                    new SqliteParameter("@Consultorio", txtConsultorio.Text.Trim())
                );

                MessageBox.Show("Servicio guardado correctamente.");

                CargarServicios();
                LimpiarServicio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar servicio: " + ex.Message);
            }
        }

        private void LimpiarServicio()
        {
            txtIdServicio.Clear();
            txtNombreServicio.Clear();
            txtCodigoServicio.Clear();
            txtCostoServicio.Clear();
            txtVeterinario.Clear();
            txtTurno.Clear();
            txtConsultorio.Clear();
        }

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvServicios.Rows[e.RowIndex];

                txtIdServicio.Text = fila.Cells["IdServicio"].Value?.ToString();
                txtNombreServicio.Text = fila.Cells["NombreServicio"].Value?.ToString();
                txtCodigoServicio.Text = fila.Cells["CodigoServicio"].Value?.ToString();
                txtCostoServicio.Text = fila.Cells["Costo"].Value?.ToString();
                txtVeterinario.Text = fila.Cells["Veterinario"].Value?.ToString();
                txtTurno.Text = fila.Cells["Turno"].Value?.ToString();
                txtConsultorio.Text = fila.Cells["Consultorio"].Value?.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdServicio.Text))
                {
                    MessageBox.Show("Selecciona un servicio para actualizar.");
                    return;
                }

                string sql = @"
        UPDATE Servicios SET
            NombreServicio = @NombreServicio,
            CodigoServicio = @CodigoServicio,
            Costo = @Costo,
            Veterinario = @Veterinario,
            Turno = @Turno,
            Consultorio = @Consultorio
        WHERE IdServicio = @IdServicio";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@NombreServicio", txtNombreServicio.Text.Trim()),
                    new SqliteParameter("@CodigoServicio", txtCodigoServicio.Text.Trim()),
                    new SqliteParameter("@Costo", txtCostoServicio.Text.Trim()),
                    new SqliteParameter("@Veterinario", txtVeterinario.Text.Trim()),
                    new SqliteParameter("@Turno", txtTurno.Text.Trim()),
                    new SqliteParameter("@Consultorio", txtConsultorio.Text.Trim()),
                    new SqliteParameter("@IdServicio", txtIdServicio.Text.Trim())
                );

                MessageBox.Show("Servicio actualizado correctamente.");

                CargarServicios();
                LimpiarServicio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar servicio: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdServicio.Text))
                {
                    MessageBox.Show("Selecciona un servicio para eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que deseas eliminar este servicio?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                string sql = "DELETE FROM Servicios WHERE IdServicio = @IdServicio";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@IdServicio", txtIdServicio.Text.Trim())
                );

                MessageBox.Show("Servicio eliminado correctamente.");

                CargarServicios();
                LimpiarServicio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar servicio: " + ex.Message);
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            LimpiarServicio();
        }

        private void txtMascotaConsulta_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            LimpiarConsulta();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ExisteRegistro("Mascotas", "IdMascota", txtIdMascotaConsulta.Text.Trim()))
                {
                    MessageBox.Show("La mascota indicada no existe.");
                    return;
                }

                if (!ExisteRegistro("Servicios", "IdServicio", txtIdServicioConsulta.Text.Trim()))
                {
                    MessageBox.Show("El servicio indicado no existe.");
                    return;
                }
                string sql = @"
        INSERT INTO Consultas
        (IdMascota, IdServicio, Peso, Temperatura, DiagnosticoFinal, Observaciones)
        VALUES
        (@IdMascota, @IdServicio, @Peso, @Temperatura, @DiagnosticoFinal, @Observaciones)";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@IdMascota", txtIdMascotaConsulta.Text.Trim()),
                    new SqliteParameter("@IdServicio", txtIdServicioConsulta.Text.Trim()),
                    new SqliteParameter("@Peso", txtPeso.Text.Trim()),
                    new SqliteParameter("@Temperatura", txtTemperatura.Text.Trim()),
                    new SqliteParameter("@DiagnosticoFinal", txtDiagnosticoFinal.Text.Trim()),
                    new SqliteParameter("@Observaciones", txtObservaciones.Text.Trim())
                );

                MessageBox.Show("Consulta guardada correctamente.");

                CargarConsultas();
                LimpiarConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar consulta: " + ex.Message);
            }
        }

        private void LimpiarConsulta()
        {
            txtIdConsulta.Clear();
            txtIdMascotaConsulta.Clear();
            txtIdServicioConsulta.Clear();
            txtPeso.Clear();
            txtTemperatura.Clear();
            txtDiagnosticoFinal.Clear();
            txtObservaciones.Clear();
        }

        private void dgvConsultas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvConsultas.Rows[e.RowIndex];

                txtIdConsulta.Text = fila.Cells["IdConsulta"].Value?.ToString();
                txtIdMascotaConsulta.Text = fila.Cells["IdMascota"].Value?.ToString();
                txtIdServicioConsulta.Text = fila.Cells["IdServicio"].Value?.ToString();
                txtPeso.Text = fila.Cells["Peso"].Value?.ToString();
                txtTemperatura.Text = fila.Cells["Temperatura"].Value?.ToString();
                txtDiagnosticoFinal.Text = fila.Cells["DiagnosticoFinal"].Value?.ToString();
                txtObservaciones.Text = fila.Cells["Observaciones"].Value?.ToString();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ExisteRegistro("Mascotas", "IdMascota", txtIdMascotaConsulta.Text.Trim()))
                {
                    MessageBox.Show("La mascota indicada no existe.");
                    return;
                }

                if (!ExisteRegistro("Servicios", "IdServicio", txtIdServicioConsulta.Text.Trim()))
                {
                    MessageBox.Show("El servicio indicado no existe.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtIdConsulta.Text))
                {
                    MessageBox.Show("Selecciona una consulta para actualizar.");
                    return;
                }

                string sql = @"
        UPDATE Consultas SET
            IdMascota = @IdMascota,
            IdServicio = @IdServicio,
            Peso = @Peso,
            Temperatura = @Temperatura,
            DiagnosticoFinal = @DiagnosticoFinal,
            Observaciones = @Observaciones
        WHERE IdConsulta = @IdConsulta";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@IdMascota", txtIdMascotaConsulta.Text.Trim()),
                    new SqliteParameter("@IdServicio", txtIdServicioConsulta.Text.Trim()),
                    new SqliteParameter("@Peso", txtPeso.Text.Trim()),
                    new SqliteParameter("@Temperatura", txtTemperatura.Text.Trim()),
                    new SqliteParameter("@DiagnosticoFinal", txtDiagnosticoFinal.Text.Trim()),
                    new SqliteParameter("@Observaciones", txtObservaciones.Text.Trim()),
                    new SqliteParameter("@IdConsulta", txtIdConsulta.Text.Trim())
                );

                MessageBox.Show("Consulta actualizada correctamente.");

                CargarConsultas();
                LimpiarConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar consulta: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdConsulta.Text))
                {
                    MessageBox.Show("Selecciona una consulta para eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que deseas eliminar esta consulta?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                string sql = "DELETE FROM Consultas WHERE IdConsulta = @IdConsulta";

                Database.EjecutarComando(sql,
                    new SqliteParameter("@IdConsulta", txtIdConsulta.Text.Trim())
                );

                MessageBox.Show("Consulta eliminada correctamente.");

                CargarConsultas();
                LimpiarConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar consulta: " + ex.Message);
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
    }
}