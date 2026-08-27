namespace PrjBravoInterfazGrafica
{
    partial class frmBotonDeComando
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCarrera = new TextBox();
            txtEdad = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            lblEdad = new Label();
            lblCarrera = new Label();
            lblNombre = new Label();
            lblApellido = new Label();
            btnPresentar = new Button();
            lblMensaje = new Label();
            lstListas = new ListBox();
            SuspendLayout();
            // 
            // txtCarrera
            // 
            txtCarrera.Location = new Point(179, 128);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(100, 23);
            txtCarrera.TabIndex = 9;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(179, 101);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(100, 23);
            txtEdad.TabIndex = 10;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(179, 75);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 11;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(179, 50);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 12;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(115, 109);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(33, 15);
            lblEdad.TabIndex = 8;
            lblEdad.Text = "Edad";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(115, 136);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(45, 15);
            lblCarrera.TabIndex = 7;
            lblCarrera.Text = "Carrera";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(115, 58);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(115, 83);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(51, 15);
            lblApellido.TabIndex = 5;
            lblApellido.Text = "Apellido";
            // 
            // btnPresentar
            // 
            btnPresentar.AutoSize = true;
            btnPresentar.Location = new Point(190, 173);
            btnPresentar.Name = "btnPresentar";
            btnPresentar.Size = new Size(75, 25);
            btnPresentar.TabIndex = 13;
            btnPresentar.Text = "Presentar";
            btnPresentar.UseVisualStyleBackColor = true;
            btnPresentar.Click += btnPresentar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(55, 266);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 15);
            lblMensaje.TabIndex = 14;
            // 
            // lstListas
            // 
            lstListas.FormattingEnabled = true;
            lstListas.Location = new Point(440, 50);
            lstListas.Name = "lstListas";
            lstListas.Size = new Size(120, 94);
            lstListas.TabIndex = 15;
            // 
            // frmBotonDeComando
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(663, 368);
            Controls.Add(lstListas);
            Controls.Add(lblMensaje);
            Controls.Add(btnPresentar);
            Controls.Add(txtCarrera);
            Controls.Add(txtEdad);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblEdad);
            Controls.Add(lblCarrera);
            Controls.Add(lblNombre);
            Controls.Add(lblApellido);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmBotonDeComando";
            Text = "Boton de Comando";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCarrera;
        private TextBox txtEdad;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Label lblEdad;
        private Label lblCarrera;
        private Label lblNombre;
        private Label lblApellido;
        private Button btnPresentar;
        private Label lblMensaje;
        private ListBox lstListas;
    }
}