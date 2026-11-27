namespace Gomez_Berney_NominaQuincenal
{
    partial class NominaQuincenal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GrpEmploy = new GroupBox();
            rdbTemporal = new RadioButton();
            rdbFijo = new RadioButton();
            txtEmpleado = new TextBox();
            label2 = new Label();
            label1 = new Label();
            grpRegistro = new GroupBox();
            btnRegistrar = new Button();
            chkTransporte = new CheckBox();
            txtHoras = new TextBox();
            cmbCargo = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            grpNomina = new GroupBox();
            lstNomina = new ListBox();
            grpResumen = new GroupBox();
            lblNeto = new Label();
            label6 = new Label();
            lblBruto = new Label();
            label9 = new Label();
            label8 = new Label();
            lbldeducciones = new Label();
            label5 = new Label();
            lblEmpleados = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            GrpEmploy.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpNomina.SuspendLayout();
            grpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // GrpEmploy
            // 
            GrpEmploy.Controls.Add(rdbTemporal);
            GrpEmploy.Controls.Add(rdbFijo);
            GrpEmploy.Controls.Add(txtEmpleado);
            GrpEmploy.Controls.Add(label2);
            GrpEmploy.Controls.Add(label1);
            GrpEmploy.Location = new Point(21, 27);
            GrpEmploy.Name = "GrpEmploy";
            GrpEmploy.Size = new Size(399, 156);
            GrpEmploy.TabIndex = 0;
            GrpEmploy.TabStop = false;
            GrpEmploy.Text = "Datos Del Empleado";
            // 
            // rdbTemporal
            // 
            rdbTemporal.AutoSize = true;
            rdbTemporal.Location = new Point(173, 107);
            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Size = new Size(93, 24);
            rdbTemporal.TabIndex = 4;
            rdbTemporal.TabStop = true;
            rdbTemporal.Text = "Temporal";
            rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // rdbFijo
            // 
            rdbFijo.AutoSize = true;
            rdbFijo.Location = new Point(122, 107);
            rdbFijo.Name = "rdbFijo";
            rdbFijo.Size = new Size(54, 24);
            rdbFijo.TabIndex = 3;
            rdbFijo.TabStop = true;
            rdbFijo.Text = "Fijo";
            rdbFijo.UseVisualStyleBackColor = true;
            rdbFijo.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // txtEmpleado
            // 
            txtEmpleado.Location = new Point(114, 48);
            txtEmpleado.Name = "txtEmpleado";
            txtEmpleado.Size = new Size(125, 27);
            txtEmpleado.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 107);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 1;
            label2.Text = "Contrato:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 48);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            label1.Click += label1_Click;
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(btnRegistrar);
            grpRegistro.Controls.Add(chkTransporte);
            grpRegistro.Controls.Add(txtHoras);
            grpRegistro.Controls.Add(cmbCargo);
            grpRegistro.Controls.Add(label4);
            grpRegistro.Controls.Add(label3);
            grpRegistro.Location = new Point(21, 206);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(399, 337);
            grpRegistro.TabIndex = 1;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de pago";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(88, 272);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(188, 29);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrar empleado";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // chkTransporte
            // 
            chkTransporte.AutoSize = true;
            chkTransporte.Location = new Point(23, 221);
            chkTransporte.Name = "chkTransporte";
            chkTransporte.Size = new Size(233, 24);
            chkTransporte.TabIndex = 4;
            chkTransporte.Text = "Recibe incentivo de transporte";
            chkTransporte.UseVisualStyleBackColor = true;
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(23, 170);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(125, 27);
            txtHoras.TabIndex = 3;
            // 
            // cmbCargo
            // 
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Items.AddRange(new object[] { "Auxiliar - 180", "Tecnico - 250", "Supervisor - 350", "Gerente - 500" });
            cmbCargo.Location = new Point(88, 55);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(305, 28);
            cmbCargo.TabIndex = 2;
            cmbCargo.Text = "Selecionne un cargo";
            cmbCargo.SelectedIndexChanged += cmbCargo_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 147);
            label4.Name = "label4";
            label4.Size = new Size(216, 20);
            label4.TabIndex = 1;
            label4.Text = "Horas temporal en la quincena:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 55);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 0;
            label3.Text = "Cargo:";
            // 
            // grpNomina
            // 
            grpNomina.Controls.Add(lstNomina);
            grpNomina.Location = new Point(599, 33);
            grpNomina.Name = "grpNomina";
            grpNomina.Size = new Size(343, 248);
            grpNomina.TabIndex = 2;
            grpNomina.TabStop = false;
            grpNomina.Text = "Nomina Registrada";
            // 
            // lstNomina
            // 
            lstNomina.FormattingEnabled = true;
            lstNomina.Location = new Point(6, 22);
            lstNomina.Name = "lstNomina";
            lstNomina.Size = new Size(331, 204);
            lstNomina.TabIndex = 6;
            // 
            // grpResumen
            // 
            grpResumen.Controls.Add(lblNeto);
            grpResumen.Controls.Add(label6);
            grpResumen.Controls.Add(lblBruto);
            grpResumen.Controls.Add(label9);
            grpResumen.Controls.Add(label8);
            grpResumen.Controls.Add(lbldeducciones);
            grpResumen.Controls.Add(label5);
            grpResumen.Controls.Add(lblEmpleados);
            grpResumen.Location = new Point(599, 296);
            grpResumen.Name = "grpResumen";
            grpResumen.Size = new Size(343, 247);
            grpResumen.TabIndex = 3;
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Location = new Point(257, 154);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(50, 20);
            lblNeto.TabIndex = 11;
            lblNeto.Text = "label7";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 154);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 10;
            label6.Text = "Total neto:";
            // 
            // lblBruto
            // 
            lblBruto.AutoSize = true;
            lblBruto.Location = new Point(257, 80);
            lblBruto.Name = "lblBruto";
            lblBruto.Size = new Size(58, 20);
            lblBruto.TabIndex = 9;
            lblBruto.Text = "label10";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(31, 80);
            label9.Name = "label9";
            label9.Size = new Size(85, 20);
            label9.TabIndex = 8;
            label9.Text = "Total bruto:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(31, 117);
            label8.Name = "label8";
            label8.Size = new Size(132, 20);
            label8.TabIndex = 7;
            label8.Text = "Total deducciones:";
            // 
            // lbldeducciones
            // 
            lbldeducciones.AutoSize = true;
            lbldeducciones.Location = new Point(257, 117);
            lbldeducciones.Name = "lbldeducciones";
            lbldeducciones.Size = new Size(50, 20);
            lbldeducciones.TabIndex = 6;
            lbldeducciones.Text = "label7";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 23);
            label5.Name = "label5";
            label5.Size = new Size(164, 20);
            label5.TabIndex = 4;
            label5.Text = "Empleados registrados:";
            label5.Click += label5_Click;
            // 
            // lblEmpleados
            // 
            lblEmpleados.AutoSize = true;
            lblEmpleados.Location = new Point(257, 23);
            lblEmpleados.Name = "lblEmpleados";
            lblEmpleados.Size = new Size(50, 20);
            lblEmpleados.TabIndex = 5;
            lblEmpleados.Text = "label6";
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(68, 586);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(219, 60);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Mostrar Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(410, 586);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(219, 60);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(717, 586);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(219, 60);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // NominaQuincenal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 694);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(grpResumen);
            Controls.Add(grpNomina);
            Controls.Add(grpRegistro);
            Controls.Add(GrpEmploy);
            Name = "NominaQuincenal";
            Text = "Nomina Quincenal";
            Load += Form1_Load;
            GrpEmploy.ResumeLayout(false);
            GrpEmploy.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpNomina.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GrpEmploy;
        private Label label2;
        private Label label1;
        private RadioButton rdbFijo;
        private TextBox txtEmpleado;
        private RadioButton rdbTemporal;
        private GroupBox grpRegistro;
        private Label label3;
        private CheckBox chkTransporte;
        private TextBox txtHoras;
        private ComboBox cmbCargo;
        private Label label4;
        private Button btnRegistrar;
        private GroupBox grpNomina;
        private GroupBox grpResumen;
        private Label label5;
        private Label lblNeto;
        private Label label6;
        private Label lblBruto;
        private Label label9;
        private Label label8;
        private Label lbldeducciones;
        private Label lblEmpleados;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
        private ListBox lstNomina;
    }
}
