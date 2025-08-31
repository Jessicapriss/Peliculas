using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo;

namespace vistas
{
    public partial class frmPeliculas: Form
    {
        public frmPeliculas()
        {
            InitializeComponent();
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            MostrarPeliculas();
        }
        private void MostrarPeliculas()
        {
            dgvPeliculas.DataSource = null;
            dgvPeliculas.DataSource = peliculas.cargarPelicula();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            peliculas p = new peliculas();
            p.Nombre = txtNombre.Text;
            p.Director =txtDirector.Text;
            p.FechaLanzamiento =dtpFecha.Value;
            p.InsertarPelicula();
            MostrarPeliculas();
        }
    }
}
