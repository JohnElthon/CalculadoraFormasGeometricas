namespace WinFormsApp1
{
    partial class frmFormasGeometricas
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
            cmbFormas = new ComboBox();
            lblFormas = new Label();
            lblValorUm = new Label();
            lblValorDois = new Label();
            txtValorUm = new TextBox();
            txtValorDois = new TextBox();
            btnCalcular = new Button();
            lblArea = new Label();
            btnLimpar = new Button();
            btnSair = new Button();
            pctFormas = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctFormas).BeginInit();
            SuspendLayout();
            // 
            // cmbFormas
            // 
            cmbFormas.FormattingEnabled = true;
            cmbFormas.Items.AddRange(new object[] { "Quadrado", "Círculo", "Triângulo", "Retângulo" });
            cmbFormas.Location = new Point(163, 35);
            cmbFormas.Name = "cmbFormas";
            cmbFormas.Size = new Size(121, 23);
            cmbFormas.TabIndex = 1;
            cmbFormas.SelectedIndexChanged += cmbFormas_SelectedIndexChanged;
            // 
            // lblFormas
            // 
            lblFormas.AutoSize = true;
            lblFormas.Location = new Point(53, 43);
            lblFormas.Name = "lblFormas";
            lblFormas.Size = new Size(107, 15);
            lblFormas.TabIndex = 2;
            lblFormas.Text = "Forma geométrica:";
            // 
            // lblValorUm
            // 
            lblValorUm.AutoSize = true;
            lblValorUm.Location = new Point(53, 100);
            lblValorUm.Name = "lblValorUm";
            lblValorUm.Size = new Size(38, 15);
            lblValorUm.TabIndex = 3;
            lblValorUm.Text = "label2";
            lblValorUm.Visible = false;
            // 
            // lblValorDois
            // 
            lblValorDois.AutoSize = true;
            lblValorDois.Location = new Point(53, 139);
            lblValorDois.Name = "lblValorDois";
            lblValorDois.Size = new Size(38, 15);
            lblValorDois.TabIndex = 4;
            lblValorDois.Text = "label3";
            lblValorDois.Visible = false;
            // 
            // txtValorUm
            // 
            txtValorUm.Location = new Point(163, 92);
            txtValorUm.Name = "txtValorUm";
            txtValorUm.Size = new Size(100, 23);
            txtValorUm.TabIndex = 5;
            txtValorUm.Visible = false;
            // 
            // txtValorDois
            // 
            txtValorDois.Location = new Point(163, 131);
            txtValorDois.Name = "txtValorDois";
            txtValorDois.Size = new Size(100, 23);
            txtValorDois.TabIndex = 6;
            txtValorDois.Visible = false;
            // 
            // btnCalcular
            // 
            btnCalcular.Image = Properties.Resources.Calcular;
            btnCalcular.Location = new Point(48, 297);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(150, 162);
            btnCalcular.TabIndex = 7;
            btnCalcular.Text = "&Calcular";
            btnCalcular.TextAlign = ContentAlignment.BottomCenter;
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblArea.ForeColor = Color.Red;
            lblArea.Location = new Point(53, 218);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(116, 30);
            lblArea.TabIndex = 8;
            lblArea.Text = "Resultado:";
            // 
            // btnLimpar
            // 
            btnLimpar.Image = Properties.Resources.Limpar;
            btnLimpar.Location = new Point(253, 297);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(150, 162);
            btnLimpar.TabIndex = 9;
            btnLimpar.Text = "Limpar";
            btnLimpar.TextAlign = ContentAlignment.BottomCenter;
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSair
            // 
            btnSair.Image = Properties.Resources.Sair;
            btnSair.Location = new Point(453, 297);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(150, 162);
            btnSair.TabIndex = 10;
            btnSair.Text = "Sair";
            btnSair.TextAlign = ContentAlignment.BottomCenter;
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // pctFormas
            // 
            pctFormas.Location = new Point(352, 35);
            pctFormas.Name = "pctFormas";
            pctFormas.Size = new Size(251, 168);
            pctFormas.SizeMode = PictureBoxSizeMode.Zoom;
            pctFormas.TabIndex = 11;
            pctFormas.TabStop = false;
            // 
            // frmFormasGeometricas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 502);
            Controls.Add(pctFormas);
            Controls.Add(btnSair);
            Controls.Add(btnLimpar);
            Controls.Add(lblArea);
            Controls.Add(btnCalcular);
            Controls.Add(txtValorDois);
            Controls.Add(txtValorUm);
            Controls.Add(lblValorDois);
            Controls.Add(lblValorUm);
            Controls.Add(lblFormas);
            Controls.Add(cmbFormas);
            Name = "frmFormasGeometricas";
            Text = "Formas Geométricas";
            Load += frmFormasGeometricas_Load;
            ((System.ComponentModel.ISupportInitialize)pctFormas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbFormas;
        private Label lblFormas;
        private Label lblValorUm;
        private Label lblValorDois;
        private TextBox txtValorUm;
        private TextBox txtValorDois;
        private Button btnCalcular;
        private Label lblArea;
        private Button btnLimpar;
        private Button btnSair;
        private PictureBox pctFormas;
    }
}