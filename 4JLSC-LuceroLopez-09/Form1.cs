using Validacionsp;
using RegistroBDsp;
using MySql.Data.MySqlClient;//libreria de conexion para base de datos
using Mysqlx;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4JLSC_LuceroLopez_09
{
    public partial class Form1 : Form
    {
        private const string conexionSQL =
             "Server=127.0.0.1;Port=3306;Database=Tabla_Registro2;User ID=root;Password=1234;SslMode=none;AllowPublicKeyRetrieval=True;";
        private readonly RegistroBD BDbase;
        public Form1()
        {
            InitializeComponent();
            BDbase = new RegistroBD(conexionSQL);

            // Suscripcion a validaciones
            tbedad.TextChanged += Validaredad;
            tbestatura.TextChanged += Validarestatura;
            tbtelefono.Leave += Validartelefono;
            tbnombre.TextChanged += Validarnombre;
            tbapellido.TextChanged += ValidarApellido;
        }

        //---------Handlers que usan validaciones---------
        private void Validaredad(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text) && !validacion.EsEnteroValido(tb.Text))
            {
                MessageBox.Show("Edad invalida.", "Error",
                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb.Clear();
            }
        }

        private void Validarestatura(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text) && !validacion.EsDecimalValoido(tb.Text))

            {
                MessageBox.Show("Edad invalida.", "Error",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb.Clear();
            }
        }

        private void Validartelefono(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text)) return;
            if (tb.Text.Length < 10) return; //Espera 10 digitos
            if (!validacion.EsEnteroValidoDe10Digitos(tb.Text))
            {
                MessageBox.Show("Telefono invalido (10 digitos).", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb.Clear();
            }
        }

        private void Validarnombre(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text) && !validacion.EsTextoValido(tb.Text))
            {
                MessageBox.Show("Nombre invalido (Solo letras y espacios).",
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb.Clear();
            }
        }

        private void ValidarApellido(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text) && !validacion.EsTextoValido(tb.Text))
            {
                MessageBox.Show("Apellido invalido (Solo letras y espacios).",
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                tb.Clear();
            }
        }

        private void btlimpiar_Click(object sender, EventArgs e)
        {
            tbnombre.Clear();
            tbapellido.Clear();
            tbestatura.Clear();
            tbtelefono.Clear();
            tbedad.Clear();
            rbfemenino.Checked = false;
            rbmasculino.Checked = false;
        }



        private void btnguardar_Click(object sender, EventArgs e)
        {
            //Lectura de campo
            {
                string nombres = tbnombre.Text?.Trim();
                string apellido = tbapellido.Text?.Trim();
                string edad = tbedad.Text?.Trim();
                string estatura = tbestatura.Text?.Trim();
                string telefono = tbtelefono.Text?.Trim();

                string genero = "";
                if (rbmasculino.Checked)
                {
                    genero = "Hombre";
                }
                else if (rbfemenino.Checked)
                {
                    genero = "Mujer";
                }

                bool Sonvalidadas = validacion.EsTextoValido(nombres)
                          && validacion.EsTextoValido(apellido)
                          && validacion.EsEnteroValido(edad)
                          && validacion.EsDecimalValoido(estatura)
                          && validacion.EsEnteroValidoDe10Digitos(telefono)
                          && !string.IsNullOrEmpty(genero);
                if (!Sonvalidadas)
                {
                    MessageBox.Show("Por favor, verifica los datos (incluye género).", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //Cadena para archivo
                string datos = $"Nombres: {nombres}\r\n" +
                               $"Apellidos: {apellido}\r\n" +
                               $"Teléfono: {telefono}\r\n" +
                               $"Estatura: {estatura} cm\r\n" +
                               $"Edad: {edad} años\r\n" +
                               $"Género: {genero} \r\n";
                //Guardar en archivo
                string rutaArchivo = @"C:\Users\52961\Escritorio\unidad 4 SQL\bdPOO.txt";
                Directory.CreateDirectory(Path.GetDirectoryName(rutaArchivo));
                if (!File.Exists(rutaArchivo))
                {
                    File.WriteAllText(rutaArchivo, datos);
                }

                else
                {

                }
                using (var Writer = new StreamWriter(rutaArchivo, append: true))
                {
                    Writer.WriteLine();
                    Writer.WriteLine(datos);
                }


                try
                {
                    BDbase.InsertarRegistro(nombres, apellido, int.Parse(edad), decimal.Parse(estatura), telefono, genero);
                    MessageBox.Show("Datos ingresados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MessageBox.Show("Datos guardados con éxito:\n\n" + datos, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);



                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al insertar en la base de datos: \r\n{ex.Message}", "Error BD",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
    }
}














