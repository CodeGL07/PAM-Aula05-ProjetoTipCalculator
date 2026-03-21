
using System.Diagnostics;
using System.Linq.Expressions;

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
            try
            {
                // outra forma de realizar conversão
                // double refeicao = Convert.ToDouble(RefeicaoEntry.Text);
                double refeicao = Double.Parse(RefeicaoEntry.Text);
                double porcentagem = Double.Parse(PorcentagemEntry.Text);
                int qtdPessoas = Int32.Parse(QuantidadeEntry.Text);

                double gorjeta = refeicao * (porcentagem / 100);
                double valorTotal = refeicao + gorjeta;
                double valorPorPessoa = valorTotal / qtdPessoas;

                GorjetaEntry.Text = gorjeta.ToString("C");
                ValorPorPessoaEntry.Text = $"R$ {valorPorPessoa}";
                ValorTotalEntry.Text = valorTotal.ToString("C");
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.ToString());
            }
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

        }
    }
}

