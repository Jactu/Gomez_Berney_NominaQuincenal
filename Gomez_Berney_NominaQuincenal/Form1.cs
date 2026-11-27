namespace Gomez_Berney_NominaQuincenal
{
    public partial class NominaQuincenal : Form
    {
        const int HORAS_REGULARES = 88;
        const decimal EXTRA = 1.35m;
        const decimal TRANSPORTE = 1500m;
        const decimal AFP = 0.0287m;
        const decimal SFS = 0.0304m;

        int empleados = 0;
        decimal totalBruto = 0;
        decimal totalDeducciones = 0;
        decimal totalNeto = 0;
        public NominaQuincenal()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            lblBruto.Text = "RD$0.00";
            lbldeducciones.Text = "RD$ 0.00";
            lblEmpleados.Text = "0";
            lblNeto.Text = "RD$ 0.00";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEmpleado.Clear();
            txtHoras.Clear();

            lstNomina.Items.Clear();

            lblBruto.Text = "RD$0.00";
            lbldeducciones.Text = "RD$ 0.00";
            lblEmpleados.Text = "0";
            lblNeto.Text = "RD$ 0.00";

            chkTransporte.Checked = false;
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;

            cmbCargo.SelectedIndex = -1;

            empleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            txtEmpleado.Focus();



        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Mostrar resumen de la nomina

            if (empleados == 0)
            {
                MessageBox.Show("No hay empleados registrados");
                return;
            }
            lblEmpleados.Text = empleados.ToString();
            lblBruto.Text = "RD$ " + totalBruto.ToString("N2");
            lbldeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");
            lblNeto.Text = "RD$ " + totalNeto.ToString("N2");

            MessageBox.Show( "RESUMEN DE NOMINA\n\n" + "Empleados registrados: " + empleados + "\n" + "Total bruto: RD$ " + totalBruto.ToString("N2") + "\n" + "Total deducciones: RD$ " + totalDeducciones.ToString("N2") + "\n" + "Total neto: RD$ " + totalNeto.ToString("N2")); 
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtEmpleado.Text;
            string cargo = cmbCargo.Text;
            int horas;


            if (string.IsNullOrWhiteSpace(nombre))
            { 
                MessageBox.Show("ingrese el nombre del empleado");
                return;
            }
            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Seleccione el tipo de contrato");
                return;
            }
            if(cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cargo");
                return;
            }
            if (!int.TryParse(txtHoras.Text, out horas) ||
                horas < 1 || horas > 120)
            {
                MessageBox.Show("Ingrese horas entre 1 y 120");
                return;
            }

            decimal tarifa = 0;
            if (cargo == "Auxiliar")
                tarifa = 180;
            else if (cargo == "Tecnico")
                tarifa = 250;
            else if (cargo == "Supervisor")
                tarifa = 350;
            else if (cargo == "Gerente")
                tarifa = 500;

            int horasRegulares = Math.Min(horas, HORAS_REGULARES );
            int horasExtras = Math.Max(horas - HORAS_REGULARES, 0);

            decimal salarioRegular = horasRegulares * tarifa;
            decimal salarioExtra = horasExtras * tarifa * EXTRA;
            // Calcular Transporte
            decimal incentivo = 0;

            if (chkTransporte.Checked)
                incentivo = TRANSPORTE;

            // Calcular Salario Bruto
            decimal bruto = salarioRegular + salarioExtra + incentivo;

            // Calcular deducciones
            decimal deducciones = 0;

                if (rdbFijo.Checked)
            {
                deducciones = (salarioRegular + salarioExtra) * (AFP + SFS);
            }

            // Calcular salario neto
            decimal neto = bruto - deducciones;

            // Agregar empleado a la lista

            lstNomina.Items.Add(
                nombre + "-" + cargo + "- RD$" + neto.ToString("N2"));

            // Actualizar acumuladores
            empleados++;
            totalBruto += bruto;
            totalDeducciones += deducciones;
            totalNeto += neto;

            MessageBox.Show("Empleado registrado correctamente");

            // Limpiar campos del empleado
            txtEmpleado.Clear();
            txtHoras.Clear();
            cmbCargo.SelectedIndex = -1;
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            chkTransporte.Checked = false;
            txtEmpleado.Focus();

            }

        }
    }


