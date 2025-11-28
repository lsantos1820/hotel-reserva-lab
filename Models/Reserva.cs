using System.Collections.Generic;

namespace HotelReservaLab.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; private set; } = new List<Pessoa>();
        public Suite Suite { get; private set; }
        public int DiasReservados { get; private set; }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if (Suite == null)
            {
                throw new InvalidOperationException("A suíte precisa ser cadastrada antes de adicionar hóspedes.");
            }

            if (hospedes.Count > Suite.Capacidade)
            {
                throw new InvalidOperationException(
                    $"Não é possível cadastrar {hospedes.Count} hóspedes. " +
                    $"A capacidade máxima da suíte é {Suite.Capacidade}."
                );
            }

            Hospedes = hospedes;
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            if (Suite == null)
            {
                throw new InvalidOperationException("Nenhuma suíte cadastrada para esta reserva.");
            }

            decimal valorBase = DiasReservados * Suite.ValorDiaria;

            if (DiasReservados > 10)
            {
                decimal desconto = valorBase * 0.10m;
                valorBase -= desconto;
            }

            return valorBase;
        }
    }
}
