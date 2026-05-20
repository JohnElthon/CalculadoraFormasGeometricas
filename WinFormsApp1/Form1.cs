namespace WinFormsApp1
{
    public partial class frmFormasGeometricas : Form
    {
        public frmFormasGeometricas()
        {
            InitializeComponent();
        }

        private void cmbFormas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int opcao;
            opcao = cmbFormas.SelectedIndex;

            switch (opcao)
            {
                case 0:
                    {
                        lblValorUm.Visible = true;
                        lblValorUm.Text = "Primeiro lado: ";
                        txtValorUm.Visible = true;
                        lblValorDois.Visible = false;
                        txtValorDois.Visible = false;

                        txtValorUm.Text = "";
                        txtValorDois.Text = "";
                        lblArea.Text = "Resultado: ";

                        pctFormas.Image = Properties.Resources.Quadrado;

                        txtValorUm.Focus();
                        break;
                    }

                case 1:
                    {
                        lblValorUm.Visible = true;
                        lblValorUm.Text = "Digite o raio: ";
                        txtValorUm.Visible = true;
                        lblValorDois.Visible = false;
                        txtValorDois.Visible = false;

                        txtValorUm.Text = "";
                        txtValorDois.Text = "";
                        lblArea.Text = "Resultado: ";

                        pctFormas.Image = Properties.Resources.Círculo;

                        txtValorUm.Focus();
                        break;
                    }

                case 2:
                    {
                        lblValorUm.Visible = true;
                        lblValorUm.Text = "Digite a base: ";
                        txtValorUm.Visible = true;

                        lblValorDois.Visible = true;
                        lblValorDois.Text = "Digite a altura: ";
                        txtValorDois.Visible = true;

                        txtValorUm.Text = "";
                        txtValorDois.Text = "";
                        lblArea.Text = "Resultado: ";

                        pctFormas.Image = Properties.Resources.Triângulo;

                        txtValorUm.Focus();
                        break;
                    }

                case 3:
                    {
                        lblValorUm.Visible = true;
                        lblValorUm.Text = "Digite a base: ";
                        txtValorUm.Visible = true;

                        lblValorDois.Visible = true;
                        lblValorDois.Text = "Digite a altura: ";
                        txtValorDois.Visible = true;

                        txtValorUm.Text = "";
                        txtValorDois.Text = "";
                        lblArea.Text = "Resultado: ";

                        pctFormas.Image = Properties.Resources.Retângulo;

                        txtValorUm.Focus();
                        break;
                    }

            }

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int opcao;
            opcao = cmbFormas.SelectedIndex;

            switch (opcao)
            {

                case 0:
                    {
                        double lado1 = 0, resultado;
                        lado1 = double.Parse(txtValorUm.Text);
                        resultado = lado1 * lado1;
                        lblArea.Text = "Resultado: " + resultado.ToString("N2");
                        break;
                    }

                case 1:
                    {
                        double raio = 0, resultado, pi = 3.14;
                        raio = double.Parse(txtValorUm.Text);
                        resultado = pi * (raio * raio); // PI X raio ao quadrado
                        lblArea.Text = "Resultado: " + resultado.ToString();
                        break;
                    }

                case 2:
                    {
                        double base1 = 0, altura = 0, resultado;
                        base1 = double.Parse(txtValorUm.Text);
                        altura = double.Parse(txtValorDois.Text);
                        resultado = (base1 * altura) / 2;
                        lblArea.Text = "Resultado: " + resultado.ToString("N2");
                        break;
                    }

                case 3:
                    {
                        double ladoMaior = 0, ladoMenor = 0, resultado;
                        ladoMaior = double.Parse(txtValorUm.Text);
                        ladoMenor = double.Parse(txtValorDois.Text);
                        resultado = ladoMaior * ladoMenor;
                        lblArea.Text = "Resultado: " + resultado.ToString("N2");
                        break;
                    }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            lblValorUm.Visible = false;
            txtValorUm.Visible = false;
            lblValorDois.Visible = false;
            txtValorDois.Visible = false;

            txtValorUm.Text = "";
            txtValorDois.Text = "";
            lblArea.Text = "Resultado: ";

            pctFormas.Image = null;

            cmbFormas.SelectedIndex = -1;
            cmbFormas.Focus();

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("Deseja sair do sistema?", "Sair", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
                Application.Exit();
        }

        private void frmFormasGeometricas_Load(object sender, EventArgs e)
        {

        }
    }
}