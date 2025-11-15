namespace Agenda15Eventos.Views;

public partial class Resultado : ContentPage
{
	public Resultado()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PopAsync();
    }
}