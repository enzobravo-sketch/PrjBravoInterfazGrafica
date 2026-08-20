namespace PrjBravoInterfazGrafica
{
    partial class frmFarmacia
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
            lblProdDeFarm = new Label();
            lblCant = new Label();
            lblQuienReg = new Label();
            lblNombre = new Label();
            lblLab = new Label();
            lblPrecio = new Label();
            lblIva = new Label();
            btnAceptar = new Button();
            txtCant = new TextBox();
            txtQuienReg = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            SuspendLayout();
            // 
            // lblProdDeFarm
            // 
            lblProdDeFarm.AutoSize = true;
            lblProdDeFarm.Location = new Point(239, 41);
            lblProdDeFarm.Name = "lblProdDeFarm";
            lblProdDeFarm.Size = new Size(126, 15);
            lblProdDeFarm.TabIndex = 0;
            lblProdDeFarm.Text = "Productos de farmacia";
            // 
            // lblCant
            // 
            lblCant.AutoSize = true;
            lblCant.Location = new Point(56, 108);
            lblCant.Name = "lblCant";
            lblCant.Size = new Size(55, 15);
            lblCant.TabIndex = 1;
            lblCant.Text = "Cantidad";
            // 
            // lblQuienReg
            // 
            lblQuienReg.AutoSize = true;
            lblQuienReg.Location = new Point(375, 113);
            lblQuienReg.Name = "lblQuienReg";
            lblQuienReg.Size = new Size(84, 15);
            lblQuienReg.TabIndex = 2;
            lblQuienReg.Text = "Quien Registra";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(56, 195);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            // 
            // lblLab
            // 
            lblLab.AutoSize = true;
            lblLab.Location = new Point(380, 183);
            lblLab.Name = "lblLab";
            lblLab.Size = new Size(68, 15);
            lblLab.TabIndex = 4;
            lblLab.Text = "Laboratorio";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(56, 273);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio";
            // 
            // lblIva
            // 
            lblIva.AutoSize = true;
            lblIva.Location = new Point(375, 260);
            lblIva.Name = "lblIva";
            lblIva.Size = new Size(83, 15);
            lblIva.TabIndex = 6;
            lblIva.Text = "Precio con IVA";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(248, 345);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 7;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += button1_Click;
            // 
            // txtCant
            // 
            txtCant.Location = new Point(117, 105);
            txtCant.Name = "txtCant";
            txtCant.Size = new Size(100, 23);
            txtCant.TabIndex = 8;
            // 
            // txtQuienReg
            // 
            txtQuienReg.Location = new Point(476, 110);
            txtQuienReg.Name = "txtQuienReg";
            txtQuienReg.Size = new Size(100, 23);
            txtQuienReg.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(117, 192);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 10;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(476, 180);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 11;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(117, 265);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 12;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(476, 257);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 13;
            // 
            // frmFarmacia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 408);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(txtQuienReg);
            Controls.Add(txtCant);
            Controls.Add(btnAceptar);
            Controls.Add(lblIva);
            Controls.Add(lblPrecio);
            Controls.Add(lblLab);
            Controls.Add(lblNombre);
            Controls.Add(lblQuienReg);
            Controls.Add(lblCant);
            Controls.Add(lblProdDeFarm);
            Name = "frmFarmacia";
            Text = "Nuevo producto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProdDeFarm;
        private Label lblCant;
        private Label lblQuienReg;
        private Label lblNombre;
        private Label lblLab;
        private Label lblPrecio;
        private Label lblIva;
        private Button btnAceptar;
        private TextBox txtCant;
        private TextBox txtQuienReg;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
    }
}