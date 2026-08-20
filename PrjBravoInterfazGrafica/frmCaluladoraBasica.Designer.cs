namespace PrjBravoInterfazGrafica
{
    partial class frmCaluladoraBasica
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
            lblCalculdora = new Label();
            lblNum1 = new Label();
            lblNum2 = new Label();
            btnSuma = new Button();
            btnResta = new Button();
            btnMult = new Button();
            btnDiv = new Button();
            lblResultado = new Label();
            txtNumUno = new TextBox();
            txtNumDos = new TextBox();
            btnResultado = new TextBox();
            SuspendLayout();
            // 
            // lblCalculdora
            // 
            lblCalculdora.AutoSize = true;
            lblCalculdora.Location = new Point(242, 46);
            lblCalculdora.Name = "lblCalculdora";
            lblCalculdora.Size = new Size(91, 15);
            lblCalculdora.TabIndex = 0;
            lblCalculdora.Text = "CALCULADORA";
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Location = new Point(138, 115);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(63, 15);
            lblNum1.TabIndex = 1;
            lblNum1.Text = "Número 1:";
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Location = new Point(138, 144);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(63, 15);
            lblNum2.TabIndex = 2;
            lblNum2.Text = "Número 2:";
            // 
            // btnSuma
            // 
            btnSuma.Location = new Point(138, 258);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(75, 23);
            btnSuma.TabIndex = 3;
            btnSuma.Text = "[ + ]";
            btnSuma.UseVisualStyleBackColor = true;
            // 
            // btnResta
            // 
            btnResta.Location = new Point(277, 258);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(75, 23);
            btnResta.TabIndex = 4;
            btnResta.Text = "[ - ]";
            btnResta.UseVisualStyleBackColor = true;
            // 
            // btnMult
            // 
            btnMult.Location = new Point(406, 258);
            btnMult.Name = "btnMult";
            btnMult.Size = new Size(75, 23);
            btnMult.TabIndex = 5;
            btnMult.Text = "[ X ]";
            btnMult.UseVisualStyleBackColor = true;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(524, 258);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(75, 23);
            btnDiv.TabIndex = 6;
            btnDiv.Text = "[ ÷ ]";
            btnDiv.UseVisualStyleBackColor = true;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(138, 324);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(62, 15);
            lblResultado.TabIndex = 7;
            lblResultado.Text = "Resultado:";
            // 
            // txtNumUno
            // 
            txtNumUno.Location = new Point(237, 109);
            txtNumUno.Name = "txtNumUno";
            txtNumUno.Size = new Size(100, 23);
            txtNumUno.TabIndex = 8;
            // 
            // txtNumDos
            // 
            txtNumDos.Location = new Point(237, 142);
            txtNumDos.Name = "txtNumDos";
            txtNumDos.Size = new Size(100, 23);
            txtNumDos.TabIndex = 9;
            // 
            // btnResultado
            // 
            btnResultado.Location = new Point(237, 324);
            btnResultado.Name = "btnResultado";
            btnResultado.Size = new Size(100, 23);
            btnResultado.TabIndex = 10;
            // 
            // frmCaluladoraBasica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResultado);
            Controls.Add(txtNumDos);
            Controls.Add(txtNumUno);
            Controls.Add(lblResultado);
            Controls.Add(btnDiv);
            Controls.Add(btnMult);
            Controls.Add(btnResta);
            Controls.Add(btnSuma);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Controls.Add(lblCalculdora);
            Name = "frmCaluladoraBasica";
            Text = "Caluladora Basica";
            Load += frmCaluladoraBasica_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCalculdora;
        private Label lblNum1;
        private Label lblNum2;
        private Button btnSuma;
        private Button btnResta;
        private Button btnMult;
        private Button btnDiv;
        private Label lblResultado;
        private TextBox txtNumUno;
        private TextBox txtNumDos;
        private TextBox btnResultado;
    }
}