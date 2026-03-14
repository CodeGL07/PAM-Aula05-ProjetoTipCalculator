
namespace TipCalculator
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void CalculatorButton_Clicked(object sender, EventArgs e)
        {
            // outra forma de realizar conversão
            // double refeicao = Convert.ToDouble(RefeicaoEntry.Text);
            double refeicao = Double.Parse(RefeicaoEntry.Text);
            double porcentagem = Double.Parse(PorcentagemEntry.Text);
            int qtdPessoas = Int32.Parse(QtdPessoasEntry.Text);
            
            double gorjeta = refeicao * (porcentagem / 100);
            double valorTotal = refeicao + gorjeta;
            double valorPorPessoa = valorTotal / qtdPessoas;
            
            GorjetaEntry.Text = gorjeta.ToString();
            ValorPorPessoaEntry.Text = valorPorPessoa.ToString();
            ValorTotalEntry.Text = valorTotal.ToString();
        }

    }
}

