
using System;
using NexusSimulation;
using System.Collections.Generic;
using System.Text.Json;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ConsoleApp9
{
    public partial class cargarpartidas : Form
    {
        private DataGridView tablaPartidas = new DataGridView();
        private Label lblEstado = new Label();

        private Button btnContinuar = new Button();
        private Button btnEliminar = new Button();
        private Button btnVolver = new Button();

        public cargarpartidas()
        {
            InitializeComponent();

            ConfigurarInterfaz();
            ConfigurarTabla();
            MostrarPartidas();
        }

        private void ConfigurarInterfaz()
        {
            Text = "NEXUS - Archivos de exploración";
            Size = new Size(1200, 650);
            MinimumSize = new Size(950, 500);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(12, 8, 24);
            Font = new Font("Consolas", 10);

            // Encabezado
            Panel encabezado = new Panel();
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = 110;
            encabezado.BackColor = Color.FromArgb(23, 15, 42);

            Label titulo = new Label();
            titulo.Text = "N E X U S";
            titulo.Font = new Font("Consolas", 30, FontStyle.Bold);
            titulo.ForeColor = Color.Cyan;
            titulo.Dock = DockStyle.Top;
            titulo.Height = 65;
            titulo.TextAlign = ContentAlignment.MiddleCenter;

            Label subtitulo = new Label();
            subtitulo.Text = "ARCHIVOS DE EXPLORACIÓN";
            subtitulo.Font = new Font("Consolas", 13, FontStyle.Bold);
            subtitulo.ForeColor = Color.MediumPurple;
            subtitulo.Dock = DockStyle.Fill;
            subtitulo.TextAlign = ContentAlignment.MiddleCenter;

            Panel linea = new Panel();
            linea.Dock = DockStyle.Bottom;
            linea.Height = 3;
            linea.BackColor = Color.MediumPurple;

            encabezado.Controls.Add(subtitulo);
            encabezado.Controls.Add(titulo);
            encabezado.Controls.Add(linea);

            // Panel inferior
            Panel panelInferior = new Panel();
            panelInferior.Dock = DockStyle.Bottom;
            panelInferior.Height = 110;
            panelInferior.BackColor = Color.FromArgb(23, 15, 42);

            lblEstado.Dock = DockStyle.Top;
            lblEstado.Height = 35;
            lblEstado.ForeColor = Color.LightGreen;
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.Text = "CONECTANDO CON NEXUS...";

            TableLayoutPanel panelBotones = new TableLayoutPanel();
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.ColumnCount = 3;
            panelBotones.RowCount = 1;
            panelBotones.Padding = new Padding(15, 5, 15, 12);

            panelBotones.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33f));

            panelBotones.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.33f));

            panelBotones.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.34f));

            EstilizarBoton(
                btnContinuar,
                "CONTINUAR PARTIDA",
                Color.Cyan);

            EstilizarBoton(
                btnEliminar,
                "ELIMINAR PARTIDA",
                Color.IndianRed);

            EstilizarBoton(
                btnVolver,
                "VOLVER AL MENÚ",
                Color.MediumPurple);

            btnContinuar.Click += (s, e) =>
                ContinuarPartida();

            btnEliminar.Click += (s, e) =>
                EliminarPartidaSeleccionada();

            btnVolver.Click += (s, e) =>
                Close();

            panelBotones.Controls.Add(btnContinuar, 0, 0);
            panelBotones.Controls.Add(btnEliminar, 1, 0);
            panelBotones.Controls.Add(btnVolver, 2, 0);

            panelInferior.Controls.Add(panelBotones);
            panelInferior.Controls.Add(lblEstado);

            // Contenedor de la tabla
            Panel panelCentral = new Panel();
            panelCentral.Dock = DockStyle.Fill;
            panelCentral.Padding = new Padding(15);
            panelCentral.BackColor = Color.FromArgb(12, 8, 24);

            panelCentral.Controls.Add(tablaPartidas);

            Controls.Add(panelCentral);
            Controls.Add(panelInferior);
            Controls.Add(encabezado);

            panelCentral.BringToFront();
        }

        private void EstilizarBoton(
            Button boton,
            string texto,
            Color color)
        {
            Color fondoNormal = Color.FromArgb(32, 22, 52);
            Color fondoHover = Color.FromArgb(65, 42, 95);

            boton.Text = texto;
            boton.Dock = DockStyle.Fill;
            boton.Margin = new Padding(8);
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 2;
            boton.FlatAppearance.BorderColor = color;
            boton.BackColor = fondoNormal;
            boton.ForeColor = color;
            boton.Font = new Font(
                "Consolas", 11, FontStyle.Bold);

            boton.Cursor = Cursors.Hand;

            boton.MouseEnter += (s, e) =>
            {
                boton.BackColor = fondoHover;
            };

            boton.MouseLeave += (s, e) =>
            {
                boton.BackColor = fondoNormal;
            };
        }

        private void ConfigurarTabla()
        {
            tablaPartidas.Dock = DockStyle.Fill;
            tablaPartidas.ReadOnly = true;

            tablaPartidas.AllowUserToAddRows = false;
            tablaPartidas.AllowUserToDeleteRows = false;
            tablaPartidas.AllowUserToResizeRows = false;

            tablaPartidas.MultiSelect = false;
            tablaPartidas.RowHeadersVisible = false;

            tablaPartidas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            tablaPartidas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            tablaPartidas.BackgroundColor =
                Color.FromArgb(15, 10, 30);

            tablaPartidas.BorderStyle = BorderStyle.None;

            tablaPartidas.GridColor =
                Color.FromArgb(65, 42, 95);

            tablaPartidas.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            tablaPartidas.EnableHeadersVisualStyles = false;

            tablaPartidas.ColumnHeadersHeight = 45;

            tablaPartidas.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            tablaPartidas.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(55, 35, 85);

            tablaPartidas.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Cyan;

            tablaPartidas.ColumnHeadersDefaultCellStyle.Font =
                new Font("Consolas", 10, FontStyle.Bold);

            tablaPartidas.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(55, 35, 85);

            tablaPartidas.DefaultCellStyle.BackColor =
                Color.FromArgb(23, 15, 42);

            tablaPartidas.DefaultCellStyle.ForeColor =
                Color.WhiteSmoke;

            tablaPartidas.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(75, 45, 120);

            tablaPartidas.DefaultCellStyle.SelectionForeColor =
                Color.Cyan;

            tablaPartidas.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(32, 21, 55);

            tablaPartidas.RowTemplate.Height = 38;

            tablaPartidas.CellDoubleClick +=
                TablaPartidas_CellDoubleClick;
        }

        private void MostrarPartidas()
        {
            try
            {
                tablaPartidas.DataSource =
                    PartidaSQL.ObtenerPartidas();

                tablaPartidas.Columns["Id"].HeaderText = "ID";
                tablaPartidas.Columns["NombreJugador"].HeaderText = "CADETE";
                tablaPartidas.Columns["Edad"].HeaderText = "EDAD";
                tablaPartidas.Columns["NombreMapa"].HeaderText = "MUNDO";
                tablaPartidas.Columns["Salud"].HeaderText = "VIDA";
                tablaPartidas.Columns["Energia"].HeaderText = "ENERGÍA";
                tablaPartidas.Columns["Estabilidad"].HeaderText = "ESTABILIDAD";
                tablaPartidas.Columns["Experiencia"].HeaderText = "XP";
                tablaPartidas.Columns["FechaGuardado"].HeaderText = "ÚLTIMO GUARDADO";

                tablaPartidas.Columns["Id"].FillWeight = 40;
                tablaPartidas.Columns["Edad"].FillWeight = 55;
                tablaPartidas.Columns["NombreJugador"].FillWeight = 120;
                tablaPartidas.Columns["NombreMapa"].FillWeight = 140;
                tablaPartidas.Columns["FechaGuardado"].FillWeight = 180;

                tablaPartidas.Columns["FechaGuardado"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                int cantidad = tablaPartidas.Rows.Count;

                lblEstado.ForeColor = Color.LightGreen;
                lblEstado.Text =
                    "SISTEMA CONECTADO  |  ARCHIVOS DISPONIBLES: "
                    + cantidad;

                btnContinuar.Enabled = cantidad > 0;
                btnEliminar.Enabled = cantidad > 0;
            }
            catch (Exception ex)
            {
                tablaPartidas.DataSource = null;
                btnContinuar.Enabled = false;
                btnEliminar.Enabled = false;

                lblEstado.ForeColor = Color.IndianRed;
                lblEstado.Text = "ERROR DE CONEXIÓN";

                MessageBox.Show(
                    "Error al cargar partidas: " + ex.Message,
                    "NEXUS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TablaPartidas_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            tablaPartidas.Rows[e.RowIndex].Selected = true;

            ContinuarPartida();
        }

        private void ContinuarPartida()
        {
            if (tablaPartidas.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona una partida.",
                    "NEXUS");

                return;
            }

            try
            {
                int id = Convert.ToInt32(
                    tablaPartidas.SelectedRows[0]
                    .Cells["Id"].Value);

                DataTable datos =
                    PartidaSQL.CargarPartida(id);

                if (datos.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "La partida ya no está disponible.",
                        "NEXUS");

                    MostrarPartidas();
                    return;
                }

                DataRow fila = datos.Rows[0];

                Cadete cadete = new Cadete(
                    fila["NombreJugador"].ToString()!,
                    Convert.ToInt32(fila["Edad"]),
                    Convert.ToInt32(fila["Energia"]),
                    Convert.ToInt32(fila["Estabilidad"]));

                cadete.Salud =
                    Convert.ToInt32(fila["Salud"]);

                cadete.Experiencia =
                    Convert.ToInt32(fila["Experiencia"]);

                var inventarioGuardado =
                    JsonSerializer.Deserialize<List<string>>(
                        fila["Inventario"].ToString() ?? "[]");

                if (inventarioGuardado != null)
                {
                    cadete.Inventario.Clear();

                    cadete.Inventario.AddRange(
                        inventarioGuardado);
                }

                string mundo =
                    fila["NombreMapa"].ToString()!;

                int semilla =
                    Convert.ToInt32(fila["Semilla"]);

                float x =
                    Convert.ToSingle(fila["PosicionX"]);

                float y =
                    Convert.ToSingle(fila["PosicionY"]);

                Hide();

                try
                {
                    using (juego2d juego = new juego2d(
                        cadete, mundo, semilla, x, y, id))
                    {
                        juego.ShowDialog();
                    }
                }
                finally
                {
                    MostrarPartidas();
                    Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al recuperar partida: " + ex.Message,
                    "NEXUS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EliminarPartidaSeleccionada()
        {
            if (tablaPartidas.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona la partida que deseas eliminar.",
                    "NEXUS");

                return;
            }

            int id = Convert.ToInt32(
                tablaPartidas.SelectedRows[0]
                .Cells["Id"].Value);

            string nombre =
                tablaPartidas.SelectedRows[0]
                .Cells["NombreJugador"].Value?.ToString()
                ?? "Desconocido";

            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar la partida de " + nombre +
                " (ID " + id + ")?\n\n" +
                "Se perderá todo su progreso.\n" +
                "Esta acción no se puede deshacer.",
                "NEXUS - Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                PartidaSQL.EliminarPartida(id);

                MostrarPartidas();

                MessageBox.Show(
                    "Partida eliminada correctamente.",
                    "NEXUS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar partida: " + ex.Message,
                    "NEXUS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
