using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace RegistroPersonas
{
    public partial class Form1 : Form
    {
        private const string ARCHIVO_REGISTRO = @"REGISTRO.txt";

        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            // Configurar eventos de validación
            txtName.TextChanged += ValidarNombre;
            txtSurname.TextChanged += ValidarApellido;
            txtAge.TextChanged += ValidarEdad;
            txtAltura.TextChanged += ValidarAltura;
            txtCel.Leave += ValidarCelular;
        }

        #region Métodos de Validación

        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text) && !EsTextoValido(textBox.Text))
            {
                MostrarError("Ingrese un nombre válido (solo letras y espacios)", "Error Nombre");
                textBox.Focus();
            }
        }

        private void ValidarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text) && !EsTextoValido(textBox.Text))
            {
                MostrarError("Ingrese un apellido válido (solo letras y espacios)", "Error Apellido");
                textBox.Focus();
            }
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (!int.TryParse(textBox.Text, out int edad) || edad < 1 || edad > 120)
                {
                    MostrarError("Ingrese una edad válida (1-120 años)", "Error Edad");
                    textBox.Focus();
                }
            }
        }

        private void ValidarAltura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                if (!decimal.TryParse(textBox.Text, out decimal altura) || altura < 0.5m || altura > 3.0m)
                {
                    MostrarError("Ingrese una altura válida (0.5 - 3.0 metros)", "Error Altura");
                    textBox.Focus();
                }
            }
        }

        private void ValidarCelular(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text) && !EsCelularValido(textBox.Text))
            {
                MostrarError("Ingrese un número de celular válido (solo números, 10 dígitos)", "Error Celular");
                textBox.Focus();
            }
        }

        #endregion

        #region Métodos de Validación Auxiliares

        private bool EsTextoValido(string texto)
        {
            return !string.IsNullOrWhiteSpace(texto) &&
                   Regex.IsMatch(texto.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$");
        }

        private bool EsCelularValido(string celular)
        {
            return !string.IsNullOrWhiteSpace(celular) &&
                   Regex.IsMatch(celular.Trim(), @"^\d{10}$");
        }

        private bool SonDatosValidos()
        {
            // Verificar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(txtAltura.Text) ||
                string.IsNullOrWhiteSpace(txtCel.Text))
            {
                MostrarError("Todos los campos son obligatorios", "Campos Vacíos");
                return false;
            }

            // Verificar género seleccionado
            if (!rdMan.Checked && !rdWom.Checked)
            {
                MostrarError("Debe seleccionar un género", "Género Requerido");
                return false;
            }

            // Validar cada campo individualmente
            if (!EsTextoValido(txtName.Text))
            {
                MostrarError("El nombre contiene caracteres inválidos", "Nombre Inválido");
                txtName.Focus();
                return false;
            }

            if (!EsTextoValido(txtSurname.Text))
            {
                MostrarError("El apellido contiene caracteres inválidos", "Apellido Inválido");
                txtSurname.Focus();
                return false;
            }

            if (!int.TryParse(txtAge.Text, out int edad) || edad < 1 || edad > 120)
            {
                MostrarError("La edad debe ser un número entre 1 y 120", "Edad Inválida");
                txtAge.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAltura.Text, out decimal altura) || altura < 0.5m || altura > 3.0m)
            {
                MostrarError("La altura debe ser un número entre 0.5 y 3.0 metros", "Altura Inválida");
                txtAltura.Focus();
                return false;
            }

            if (!EsCelularValido(txtCel.Text))
            {
                MostrarError("El celular debe tener exactamente 10 dígitos", "Celular Inválido");
                txtCel.Focus();
                return false;
            }

            return true;
        }

        #endregion

        #region Eventos de Botones

        private void btnErase_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SonDatosValidos())
                    return;

                string datos = GenerarDatosFormateados();

                MessageBox.Show(datos, "Registro Guardado Exitosamente",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al guardar el archivo: {ex.Message}", "Error de Archivo");
            }
        }

        #endregion

        #region Métodos Auxiliares

        private void LimpiarFormulario()
        {
            txtAge.Clear();
            txtAltura.Clear();
            txtCel.Clear();
            txtName.Clear();
            txtSurname.Clear();
            rdMan.Checked = false;
            rdWom.Checked = false;
            txtName.Focus();
        }

        private string GenerarDatosFormateados()
        {
            string genero = rdMan.Checked ? "Hombre" : "Mujer";

            return $"Nombre: {txtName.Text.Trim()}\n" +
                   $"Apellido: {txtSurname.Text.Trim()}\n" +
                   $"Edad: {txtAge.Text.Trim()}\n" +
                   $"Altura: {txtAltura.Text.Trim()} m\n" +
                   $"Teléfono: {txtCel.Text.Trim()}\n" +
                   $"Género: {genero}\n" +
                   $"Fecha de registro: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
        }


        private void MostrarError(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
