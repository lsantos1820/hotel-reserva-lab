namespace HotelReservaLab.Models
{
    public class Suite
    {
        public string TipoSuite { get; set; }  // Ex: Standard, Premium
        public int Capacidade { get; set; }    // Quantidade máxima de hóspedes
        public decimal ValorDiaria { get; set; }

        public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }
    }
}
