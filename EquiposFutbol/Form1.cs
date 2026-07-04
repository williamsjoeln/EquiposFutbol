namespace EquiposFutbol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            this.txtNombreEquipo.Text = "";
            this.txtCiudad.Text = "";
            this.txtAnio.Text = "";

            this.rbSerieA.Checked = false;
            this.rbSerieB.Checked = false;

            this.chkEstadio.Checked = false;
            this.chkFemenino.Checked = false;
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (validaRegistro())
            {
                
                string tieneEstadio = chkEstadio.Checked ? "Sí" : "No";
                string tieneFemenino = chkFemenino.Checked ? "Sí" : "No";

                string serie = rbSerieA.Checked ? "Serie A" : "Serie B";
                string mensaje = $"¡Equipo {txtNombreEquipo.Text} ingresado correctamente!\n\n" +
                                 $"Detalles del registro:\n" +
                                 $"- Serie: {serie}\n" +
                                 $"- ¿Tiene estadio propio?: {tieneEstadio}\n" +
                                 $"- ¿Tiene equipo femenino?: {tieneFemenino}";

                
                MessageBox.Show(mensaje, "Registro Exitoso");
                btnLimpiar_Click(sender, e);
            }
        }

        private Boolean validaRegistro()


        { 
            if (txtNombreEquipo.Text.Trim().Length ==0)

            {
                MessageBox.Show("Debe ingresar el nombre del equipo");
                txtNombreEquipo.Focus();
                return false;
            }


            if (txtCiudad.Text.Trim().Length == 0)

            {
                MessageBox.Show("Debe ingresar el nombre de la Ciudad");
                txtCiudad.Focus();
                return false;
            }

            if (txtAnio.Text.Trim().Length == 0)

            {
                MessageBox.Show("Ingrese un Año de fundacion válido");
                txtAnio.Focus();
                return false;
            }

            if (!rbSerieA.Checked && !rbSerieB.Checked)
            {
                MessageBox.Show("Debe seleccionar una Serie (A o B)");
                return false;
            }

            return true;




        }





    }
}
