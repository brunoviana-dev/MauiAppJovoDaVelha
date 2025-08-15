namespace MauiAppJovoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text == "" || btn.Text is null)
            {
                btn.Text = vez;
                count++;


                if (
                    (btn10.Text == vez && btn11.Text == vez & btn12.Text == vez) ||
                    (btn20.Text == vez && btn21.Text == vez & btn22.Text == vez) ||
                    (btn30.Text == vez && btn31.Text == vez & btn32.Text == vez) ||
                    (btn10.Text == vez && btn20.Text == vez & btn30.Text == vez) ||
                    (btn11.Text == vez && btn21.Text == vez & btn31.Text == vez) ||
                    (btn12.Text == vez && btn22.Text == vez & btn32.Text == vez) ||
                    (btn10.Text == vez && btn21.Text == vez & btn32.Text == vez) ||
                    (btn30.Text == vez && btn21.Text == vez & btn12.Text == vez)
                   )
                {
                    DisplayAlert("Ganhou!!!", $"O jodador {vez} ganhou!!", "Ok");
                    Zerar();
                }
                else
                {
                    if (count == 9)
                    {
                        DisplayAlert("Empate!!!", "Não houve ganhador", "Ok");
                        Zerar();
                    }
                    else
                    {
                        if (vez == "X")
                        {
                            vez = "O";
                        }
                        else
                        {
                            vez = "X";
                        }
                    }

                }
            }
        }

        void Zerar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";

            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            count = 0;
        }
    }
}
