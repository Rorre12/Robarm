using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace GarraPRO
{
    public partial class Form1 : Form
    {
        string conexionSQL = "Server=localhost;Port=3306;Database=GarraGT;Uid=root;Pwd=1234;";
        int idOperadorActual = -1;

        SerialPort puerto = new SerialPort("COM6", 9600);

        public Form1()
        {
            InitializeComponent();

            try
            {
                puerto.Open();
                puerto.WriteLine("STOP");  // Detener al iniciar
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el puerto: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox1.Width - 13, pictureBox1.Height - 3);
            pictureBox1.Region = new Region(gp);
        }

        // Registrar Operador
        private void btnRegistrarOperador_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(conexionSQL))
                {
                    con.Open();

                    string query = "INSERT INTO operadores (nombre_operador) VALUES (@nombre)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", tbOperador.Text);
                    cmd.ExecuteNonQuery();

                    string queryId = "SELECT LAST_INSERT_ID()";
                    MySqlCommand cmdId = new MySqlCommand(queryId, con);
                    idOperadorActual = Convert.ToInt32(cmdId.ExecuteScalar());

                    MessageBox.Show("Operador registrado. ID: " + idOperadorActual);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en registro: " + ex.Message);
            }
        }

        // Registrar Objeto
        private void btnRegistrarObjeto_Click(object sender, EventArgs e)
        {
            if (idOperadorActual == -1)
            {
                MessageBox.Show("Primero registra un operador.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(conexionSQL))
                {
                    con.Open();

                    string query = "INSERT INTO objetos (id_operador, nombre_objeto) VALUES (@id, @objeto)";
                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@id", idOperadorActual);
                    cmd.Parameters.AddWithValue("@objeto", tbObjeto.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Objeto registrado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Obtener el último objeto registrado
        private int ObtenerUltimoObjeto()
        {
            int idObjeto = -1;

            using (MySqlConnection con = new MySqlConnection(conexionSQL))
            {
                con.Open();

                string query = "SELECT id_objeto FROM objetos ORDER BY id_objeto DESC LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, con);

                var result = cmd.ExecuteScalar();
                if (result != null)
                    idObjeto = Convert.ToInt32(result);
            }

            return idObjeto;
        }

        // Crear registro en la tabla siclos
        private void RegistrarSiclo(int idObjeto)
        {
            using (MySqlConnection con = new MySqlConnection(conexionSQL))
            {
                con.Open();

                string query = "INSERT INTO ciclos (id_operador, id_objeto) VALUES (@op, @obj)";
                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@op", idOperadorActual);
                cmd.Parameters.AddWithValue("@obj", idObjeto);

                cmd.ExecuteNonQuery();
            }
        }

        // BOTÓN ABRIR GARRA (registrar siclo)
        private void btnAbrirGarra_Click(object sender, EventArgs e)
        {
            try
            {
                puerto.WriteLine("ABRIR");

                int idObjeto = ObtenerUltimoObjeto();
                RegistrarSiclo(idObjeto);

                MessageBox.Show("Secuencia ejecutada y siclo registrado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error enviando comando: " + ex.Message);
            }

            btnabrirocerrarpinza.Text = "Cerrada";
        }

        // Otros botones de movimiento
        private void btnCerrarGarra_Click(object sender, EventArgs e)
        {
            puerto.WriteLine("SUBIR2");
        }

        private void btnbajarantebrazo_Click(object sender, EventArgs e)
        {
            puerto.WriteLine("BAJAR2");
        }

        private void btnbaseizquierda_Click(object sender, EventArgs e)
        {
            puerto.WriteLine("BASE_IZQ");
        }

        private void btnbasederecha_Click(object sender, EventArgs e)
        {
            puerto.WriteLine("BASE_DER");
        }

        private void btnabrirocerrarpinza_Click(object sender, EventArgs e)
        {
            if (btnabrirocerrarpinza.Text == "Cerrada")
            {
                puerto.WriteLine("PINZA_ABRIR");
                btnabrirocerrarpinza.Text = "Abierta";
            }
            else
            {
                puerto.WriteLine("PINZA_CERRAR");
                btnabrirocerrarpinza.Text = "Cerrada";
            }
        }
    }
}
