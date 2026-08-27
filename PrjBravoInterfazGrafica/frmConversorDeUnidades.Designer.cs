namespace PrjBravoInterfazGrafica
{
    partial class frmConversorDeUnidades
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
            lblConversor = new Label();
            lblValor = new Label();
            lblDesde = new Label();
            lblHasta = new Label();
            label4 = new Label();
            btnConvertir = new Button();
            button1 = new Button();
            txtValor = new TextBox();
            cmbDesde = new ComboBox();
            cmbHasta = new ComboBox();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // lblConversor
            // 
            lblConversor.AutoSize = true;
            lblConversor.Location = new Point(103, 31);
            lblConversor.Name = "lblConversor";
            lblConversor.Size = new Size(75, 15);
            lblConversor.TabIndex = 0;
            lblConversor.Text = "CONVERSOR";
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(47, 83);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(36, 15);
            lblValor.TabIndex = 1;
            lblValor.Text = "Valor:";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(41, 127);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(42, 15);
            lblDesde.TabIndex = 2;
            lblDesde.Text = "Desde:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(41, 161);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(40, 15);
            lblHasta.TabIndex = 3;
            lblHasta.Text = "Hasta:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 228);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 4;
            label4.Text = "Resultado";
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(114, 187);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(75, 23);
            btnConvertir.TabIndex = 5;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(803, 139);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(89, 80);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(100, 23);
            txtValor.TabIndex = 7;
            // 
            // cmbDesde
            // 
            cmbDesde.FormattingEnabled = true;
            cmbDesde.Location = new Point(89, 124);
            cmbDesde.Name = "cmbDesde";
            cmbDesde.Size = new Size(121, 23);
            cmbDesde.TabIndex = 10;
            // 
            // cmbHasta
            // 
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Location = new Point(89, 158);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(121, 23);
            cmbHasta.TabIndex = 11;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(108, 228);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(38, 15);
            lblResultado.TabIndex = 12;
            lblResultado.Text = "label1";
            // 
            // frmConversorDeUnidades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(303, 284);
            Controls.Add(lblResultado);
            Controls.Add(cmbHasta);
            Controls.Add(cmbDesde);
            Controls.Add(txtValor);
            Controls.Add(button1);
            Controls.Add(btnConvertir);
            Controls.Add(label4);
            Controls.Add(lblHasta);
            Controls.Add(lblDesde);
            Controls.Add(lblValor);
            Controls.Add(lblConversor);
            Name = "frmConversorDeUnidades";
            Text = "frmConversorDeUnidades";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblConversor;
        private Label lblValor;
        private Label lblDesde;
        private Label lblHasta;
        private Label label4;
        private Button btnConvertir;
        private Button button1;
        private TextBox txtValor;
        private ComboBox cmbDesde;
        private ComboBox cmbHasta;
        private Label lblResultado;
    }
}