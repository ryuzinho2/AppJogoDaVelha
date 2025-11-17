namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";


        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            
            
            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            /* só verifica velha se alguém já jogou */
            if (btn10.IsEnabled == true && btn11.IsEnabled == true && btn12.IsEnabled == true &&
                btn20.IsEnabled == true && btn21.IsEnabled == true && btn22.IsEnabled == true &&
                btn30.IsEnabled == true && btn31.IsEnabled == true && btn32.IsEnabled == true)
            {
                // ainda não jogou ninguém
            }
            else
            {
                /* verificar x ganhou na linha 1 */
                if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }

                /* verificar o ganhou na linha 1 */
                if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }





                /* verificar x ganhou na linha 2 */
                if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }

                /* verificar o ganhou na linha 2 */
                if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }





                /*verificar x ganhou na linha 3 */
                if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }

                /* verificar o ganhou na linha 3 */
                if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }








                /* verificar x ganhou na coluna 1 */
                if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }
                /* verificar o ganhou na coluna 1 */
                if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }




                /* verificar x ganhou na coluna 2 */
                if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }
                /* verificar o ganhou na coluna 2 */
                if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }




                /* verificar x ganhou na coluna 3 */
                if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }
                /* verificar o ganhou na coluna 3 */
                if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }






                /* verificar x ganhou na diagonal esquerda */
                if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }
                /* verificar o ganhou na diagonal esquerda */
                if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;
                }




                /* verificar x ganhou na diagonal direita */
                if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X")
                {
                    await DisplayAlert("Parabéns!", "O X ganhou", "OK");
                    zerar();
                    return;
                }
                /* verificar o ganhou na diagonal direita */
                if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O")
                {
                    await DisplayAlert("Parabéns!", "O O ganhou", "OK");
                    zerar();
                    return;

                }




                /* verificar se deu velha */
                if (btn10.Text != "" && btn11.Text != "" && btn12.Text != "" &&
                    btn20.Text != "" && btn21.Text != "" && btn22.Text != "" &&
                    btn30.Text != "" && btn31.Text != "" && btn32.Text != "")
                {
                    await DisplayAlert("Deu velha!", "Ninguém ganhou.", "OK");
                    zerar();
                }
            }

        }
            void zerar()
            {
            /* zerar linha 1*/
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            /* zerar linha 2*/
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";

            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            /* zerar linha 3*/
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

                
            

            }
        }
    }

