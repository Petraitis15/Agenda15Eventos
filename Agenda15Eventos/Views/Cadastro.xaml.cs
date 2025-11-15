using Agenda15Eventos.Models;

namespace Agenda15Eventos.Views;

public partial class Cadastro : ContentPage
{
	App PropriedadesApp;
	public Cadastro()
	{
		InitializeComponent();

		pck_local.ItemsSource = App.lista_locais;

        dtpck_datainicio.MinimumDate = DateTime.Now;
        dtpck_datainicio.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

        dtpck_datatermino.MinimumDate = dtpck_datainicio.Date.AddDays(1);
        dtpck_datatermino.MaximumDate = dtpck_datainicio.Date.AddMonths(1);
    }

    private void dtpck_datainicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        dtpck_datatermino.MinimumDate = e.NewDate.AddDays(1);
        dtpck_datatermino.MaximumDate = e.NewDate.AddMonths(1);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrWhiteSpace(txt_nomeEvento.Text))
        {
            await DisplayAlert("Aviso", "Escolha um NOME para o evento!", "OK");
            return;
        }

        if (pck_local.SelectedItem == null)
        {
            await DisplayAlert("Aviso", "Escolha um LOCAL para o evento!", "OK");
            return;
        }

        if (stp_participantes.Value == 0)
        {
            await DisplayAlert("Erro", "Necessário mínimo de 1 participante.", "OK");
            return;
        }

        try
        {
            
            Evento Evento = new()
            {
                NomeEvento = txt_nomeEvento.Text,
                LocalSelecionado = (Local)pck_local.SelectedItem,
                QntParticipantes = Convert.ToInt32(stp_participantes.Value),
                DataInicio = dtpck_datainicio.Date,
                DataTermino = dtpck_datatermino.Date,
            };

            await Navigation.PushAsync(new Resultado()
            {
                BindingContext = Evento
            });

        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }
}