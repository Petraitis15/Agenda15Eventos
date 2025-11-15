using Agenda15Eventos.Models;

namespace Agenda15Eventos
{
    public partial class App : Application
    {
        public static List<Local> lista_locais = new List<Local>
        {
            new Local()
            {
                Nome = "Local Barato",
                CustoFixo = 1000.0,
                CustoParticipante = 50.0
            },
            new Local()
            {
                Nome = "Local Mais ou Menos",
                CustoFixo = 2000.0,
                CustoParticipante = 100.0
            },
            new Local()
            {
                Nome = "Local Caro",
                CustoFixo = 5000.0,
                CustoParticipante = 200.0
            }
        };

        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.Cadastro());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window;
        }
    }
}
