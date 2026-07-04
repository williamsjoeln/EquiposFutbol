namespace EquiposFutbol
{
    partial class Form1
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
            lblEquipoFutbol = new Label();
            lblCiudad = new Label();
            lblAnio = new Label();
            txtNombreEquipo = new TextBox();
            txtCiudad = new TextBox();
            txtAnio = new TextBox();
            lblSerie = new Label();
            rbSerieA = new RadioButton();
            rbSerieB = new RadioButton();
            lblCaracteristicas = new Label();
            chkEstadio = new CheckBox();
            chkFemenino = new CheckBox();
            btnGrabar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblEquipoFutbol
            // 
            lblEquipoFutbol.AutoSize = true;
            lblEquipoFutbol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEquipoFutbol.Location = new Point(37, 18);
            lblEquipoFutbol.Name = "lblEquipoFutbol";
            lblEquipoFutbol.Size = new Size(135, 20);
            lblEquipoFutbol.TabIndex = 0;
            lblEquipoFutbol.Text = "Equipo de Futbol :";
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCiudad.Location = new Point(107, 51);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.Size = new Size(65, 20);
            lblCiudad.TabIndex = 1;
            lblCiudad.Text = "Ciudad :";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnio.Location = new Point(29, 81);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(143, 20);
            lblAnio.TabIndex = 2;
            lblAnio.Text = "Año de Fundación :";
            // 
            // txtNombreEquipo
            // 
            txtNombreEquipo.BackColor = SystemColors.Menu;
            txtNombreEquipo.Font = new Font("Segoe UI", 9F);
            txtNombreEquipo.Location = new Point(177, 11);
            txtNombreEquipo.Name = "txtNombreEquipo";
            txtNombreEquipo.Size = new Size(208, 27);
            txtNombreEquipo.TabIndex = 3;
            // 
            // txtCiudad
            // 
            txtCiudad.BackColor = SystemColors.Menu;
            txtCiudad.Font = new Font("Segoe UI", 9F);
            txtCiudad.Location = new Point(177, 44);
            txtCiudad.Name = "txtCiudad";
            txtCiudad.Size = new Size(208, 27);
            txtCiudad.TabIndex = 4;
            // 
            // txtAnio
            // 
            txtAnio.BackColor = SystemColors.Menu;
            txtAnio.Font = new Font("Segoe UI", 9F);
            txtAnio.Location = new Point(177, 78);
            txtAnio.Name = "txtAnio";
            txtAnio.Size = new Size(208, 27);
            txtAnio.TabIndex = 5;
            // 
            // lblSerie
            // 
            lblSerie.AutoSize = true;
            lblSerie.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSerie.Location = new Point(121, 111);
            lblSerie.Name = "lblSerie";
            lblSerie.Size = new Size(51, 20);
            lblSerie.TabIndex = 6;
            lblSerie.Text = "Serie :";
            // 
            // rbSerieA
            // 
            rbSerieA.AutoSize = true;
            rbSerieA.Font = new Font("Segoe UI", 9F);
            rbSerieA.Location = new Point(182, 111);
            rbSerieA.Name = "rbSerieA";
            rbSerieA.Size = new Size(77, 24);
            rbSerieA.TabIndex = 7;
            rbSerieA.TabStop = true;
            rbSerieA.Text = "Serie A";
            rbSerieA.UseVisualStyleBackColor = true;
            // 
            // rbSerieB
            // 
            rbSerieB.AutoSize = true;
            rbSerieB.Font = new Font("Segoe UI", 9F);
            rbSerieB.Location = new Point(286, 111);
            rbSerieB.Name = "rbSerieB";
            rbSerieB.Size = new Size(76, 24);
            rbSerieB.TabIndex = 8;
            rbSerieB.TabStop = true;
            rbSerieB.Text = "Serie B";
            rbSerieB.UseVisualStyleBackColor = true;
            // 
            // lblCaracteristicas
            // 
            lblCaracteristicas.AutoSize = true;
            lblCaracteristicas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCaracteristicas.Location = new Point(54, 147);
            lblCaracteristicas.Name = "lblCaracteristicas";
            lblCaracteristicas.Size = new Size(118, 20);
            lblCaracteristicas.TabIndex = 9;
            lblCaracteristicas.Text = "Caracteristicas :";
            // 
            // chkEstadio
            // 
            chkEstadio.AutoSize = true;
            chkEstadio.Font = new Font("Segoe UI", 9F);
            chkEstadio.Location = new Point(54, 173);
            chkEstadio.Name = "chkEstadio";
            chkEstadio.Size = new Size(176, 24);
            chkEstadio.TabIndex = 10;
            chkEstadio.Text = "Tiene estadio propio?";
            chkEstadio.UseVisualStyleBackColor = true;
            // 
            // chkFemenino
            // 
            chkFemenino.AutoSize = true;
            chkFemenino.Font = new Font("Segoe UI", 9F);
            chkFemenino.Location = new Point(54, 207);
            chkFemenino.Name = "chkFemenino";
            chkFemenino.Size = new Size(194, 24);
            chkFemenino.TabIndex = 11;
            chkFemenino.Text = "Tiene equipo Femenino?";
            chkFemenino.UseVisualStyleBackColor = true;
            // 
            // btnGrabar
            // 
            btnGrabar.BackColor = Color.Lime;
            btnGrabar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGrabar.Location = new Point(286, 146);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(90, 35);
            btnGrabar.TabIndex = 12;
            btnGrabar.Text = "GRABAR";
            btnGrabar.UseVisualStyleBackColor = false;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(192, 255, 255);
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(286, 187);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(90, 31);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.Location = new Point(286, 224);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 31);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(427, 310);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGrabar);
            Controls.Add(chkFemenino);
            Controls.Add(chkEstadio);
            Controls.Add(lblCaracteristicas);
            Controls.Add(rbSerieB);
            Controls.Add(rbSerieA);
            Controls.Add(lblSerie);
            Controls.Add(txtAnio);
            Controls.Add(txtCiudad);
            Controls.Add(txtNombreEquipo);
            Controls.Add(lblAnio);
            Controls.Add(lblCiudad);
            Controls.Add(lblEquipoFutbol);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EQUIPOS DE FUTBOL ECUADOR";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEquipoFutbol;
        private Label lblCiudad;
        private Label lblAnio;
        private TextBox txtNombreEquipo;
        private TextBox txtCiudad;
        private TextBox txtAnio;
        private Label lblSerie;
        private RadioButton rbSerieA;
        private RadioButton rbSerieB;
        private Label lblCaracteristicas;
        private CheckBox chkEstadio;
        private CheckBox chkFemenino;
        private Button btnGrabar;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
