namespace Agenda15Eventos.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; }
        public Local LocalSelecionado { get; set; }
        public int QntParticipantes { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int Duracao
        {
            get => DataTermino.Subtract(DataInicio).Days;
        }
        public double ValorTotal
        {
            get => (LocalSelecionado.CustoFixo + (QntParticipantes * Duracao * LocalSelecionado.CustoParticipante));
        }

    }
}
