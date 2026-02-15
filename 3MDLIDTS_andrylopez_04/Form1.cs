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

namespace _3MDLIDTS_andrylopez_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text;
            string apellidos = txtapellidos.Text;
            string edad = txtedad.Text;
            string estatura = txtestatura.Text;
            string telefono = txttelefono.Text;
            string genero = "";
            if (rbhombre.Checked)
            {
                genero = "Maculino";
            }
            else if (rbmujer.Checked)
            {
                genero = "Femenino";
            }

            string datos = $"Nombre: {nombre}\r\n" + $"Apellido: {apellidos}\r\n" + $"Edad: {edad}\r\n" +
                $"Estatura: {estatura}\r\n" + $"Telefono: {telefono}\r\n" + $"Genero: {genero}";
            string rutaArchivo = @"C:\Users\Ishuzoku Reviewers\Desktop\3MLIDTS-HectorGomez.04.txt";
            bool archivoExiste = File.Exists(rutaArchivo);
            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                if (archivoExiste)
                {
                    escritor.WriteLine();
                }
                escritor.WriteLine(datos);
            }
            MessageBox.Show("Datos Guardados Correctamente: \r\n" + datos,
                "Informacion - Actividad 04", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
