using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace LabDatosApp
{
    public partial class Form1 : Form
    {
        GestorArchivos gestor = new GestorArchivos();
        GestorIndice indice = new GestorIndice();

        string connectionString = "Server=LIZETH;Database=LabDatos;Trusted_Connection=True;TrustServerCertificate=True;";
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Ciudadano c = new Ciudadano
            {
                Id = int.Parse(txtId.Text),
                Nombre = txtNombre.Text,
                Edad = int.Parse(txtEdad.Text)
            };

            int pos = int.Parse(txtPosicion.Text);

            gestor.GuardarCiudadano(c, pos);
            indice.GuardarIndice(c.Id, pos);

            MessageBox.Show("Guardado correctamente");
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            int pos = int.Parse(txtPosicion.Text);

            var c = gestor.LeerCiudadano(pos);

            if (c != null)
            {
                txtId.Text = c.Value.Id.ToString();
                txtNombre.Text = c.Value.Nombre;
                txtEdad.Text = c.Value.Edad.ToString();
            }
            else
            {
                MessageBox.Show("No existe");
            }
        }

        private async void btnMigrar_Click(object sender, EventArgs e)
        {
            MigradorSql m = new MigradorSql(connectionString);
            await m.Migrar();

            MessageBox.Show("Migración completada");
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
           using (SqlConnection conn = new SqlConnection(connectionString))
    {
        conn.Open();

        string query = "SELECT * FROM Ciudadanos";

        SqlDataAdapter da = new SqlDataAdapter(query, conn);
        DataTable dt = new DataTable();

        da.Fill(dt);

        dgvDatos.DataSource = dt;
    }
        }

        private void btnBuscarId_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtBuscarId.Text);

            int? pos = indice.BuscarPosicion(id);

            if (pos != null)
            {
                var c = gestor.LeerCiudadano(pos.Value);

                txtId.Text = c.Value.Id.ToString();
                txtNombre.Text = c.Value.Nombre;
                txtEdad.Text = c.Value.Edad.ToString();
            }
            else
            {
                MessageBox.Show("No encontrado");
            }
        }
    }
    }

