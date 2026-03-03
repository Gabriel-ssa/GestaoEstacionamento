using System;

namespace GestaoEstacionamento.Models
{
    public class Motocicleta : Veiculo
    {
        private const decimal TarifaPrimeiraHora = 7.00m;
        private const decimal TarifaHoraAdicional = 3.00m;

        public override decimal CalcularTarifa()
        {
            if (HoraSaida < HoraEntrada)
                throw new InvalidOperationException("Horário de saída anterior ao de entrada.");

            var duracao = HoraSaida - HoraEntrada;
            var horas = (int)Math.Ceiling(duracao.TotalHours);

            if (horas <= 1)
                return TarifaPrimeiraHora;

            return TarifaPrimeiraHora + (horas - 1) * TarifaHoraAdicional;
        }
    }
}
