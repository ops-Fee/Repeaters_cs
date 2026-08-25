using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Estruturas
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnTestar_Click(object sender, EventArgs e)
        {
            string usuario = "admin";
            string senha = "Tente123@";

            if (usuario == txtUsuario.Text & senha == txtSenha.Text)
            {
                frmCadastro cadastro = new frmCadastro();
                cadastro.FormBorderStyle = FormBorderStyle.None;
                cadastro.Bounds = Screen.PrimaryScreen.Bounds;
                cadastro.TopMost = true;
                cadastro.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!!", "Verificação",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
                );
                txtUsuario.Focus();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            txtUsuario.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            int numero = 1;

            lsbMostra.Items.Clear();

            while (numero <= 5)
            {
                lsbMostra.Items.Add("Tentativa de contato = " + numero + "x");
                numero++;
            }

        }

        private void btnDoWhile_Click(object sender, EventArgs e)
        {

            int numero = 1;

            lsbMostra.Items.Clear();

            do
            {
                if (numero == 1)
                    lsbMostra.Items.Add("Bom dia!");
                else if (numero == 2)
                    lsbMostra.Items.Add("Boa tarde!");
                else if (numero == 3)
                    lsbMostra.Items.Add("Boa noite!");
                else if (numero == 4)
                    lsbMostra.Items.Add("Seja bem-vindo!");
                else if (numero == 5)
                    lsbMostra.Items.Add("Tenha um ótimo dia!");

                numero++;

            } while (numero <= 5);

        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lsbMostra.Items.Clear();
            for (int numero = 1; numero <= 100; numero++)
            {
                int resultado = numero * numero;

                lsbMostra.Items.Add("Quadrado de " + numero + " = " + resultado);
            }
        }

        private void btnForEach_Click(object sender, EventArgs e)
        {
            // Profº nesse exemplo estou calculando a quantidade de nº pares e impares
            int[] numeros = { 10, 7, 4, 13, 8, 21, 6 };

            int pares = 0;
            int impares = 0;

            lsbMostra.Items.Clear();

            foreach (int numero in numeros)
            {
                if (numero % 2 == 0)
                {
                    pares++;
                }
                else
                {
                    impares++;
                }
            }

            lsbMostra.Items.Add("Quantidade de pares: " + pares);
            lsbMostra.Items.Add("Quantidade de ímpares: " + impares);
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            int numero = 1;

            lsbMostra.Items.Clear();

            lsbMostra.Items.Clear();
            while (true)
            {
                lsbMostra.Items.Add("Opção " + numero);

                if (numero == 5)
                {
                    lsbMostra.Items.Add("Programa encerrado!");
                    break;
                }

                numero++;
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {

            lsbMostra.Items.Clear();

            for (int tabuada = 1; tabuada <= 10; tabuada++)
            {
                // Pula a tabuada do 5
                if (tabuada == 5)
                {
                    continue;
                }

                lsbMostra.Items.Add("Tabuada do " + tabuada);

                for (int numero = 1; numero <= 10; numero++)
                {
                    lsbMostra.Items.Add(tabuada + "x" + numero + "=" + (tabuada*numero));
                }
            }
        }
    }
}
