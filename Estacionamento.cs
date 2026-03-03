using System;
using System.Collections.Generic;

namespace GestaoEstacionamento.Models
{

    public class Estacionamento
    {
        private readonly List<Veiculo> _veiculos = new();

        public void RegistrarEntrada(Veiculo veiculo)
        {
            if (veiculo == null) throw new ArgumentNullException(nameof(veiculo));
            _veiculos.Add(veiculo);
        }

        public void RegistrarSaida(string placa, DateTime horaSaida)
        {
            var veiculo = _veiculos.Find(v => v.Placa == placa.ToUpper());
            if (veiculo == null)
                throw new InvalidOperationException("Veículo não encontrado no estacionamento.");
            veiculo.HoraSaida = horaSaida;
        }

        public decimal CalcularTarifa(string placa)
        {
            var veiculo = _veiculos.Find(v => v.Placa == placa.ToUpper());
            if (veiculo == null)
                throw new InvalidOperationException("Veículo não encontrado no estacionamento.");
            return veiculo.CalcularTarifa();
        }

        public IEnumerable<Veiculo> ObterVeiculosEstacionados() => _veiculos.AsReadOnly();
    }
}
