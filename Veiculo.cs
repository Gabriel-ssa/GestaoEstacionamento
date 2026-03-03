using System;

namespace GestaoEstacionamento.Models
{

    public abstract class Veiculo
    {
        private string _placa;
        private string _marca;
        private string _modelo;

        public string Placa
        {
            get => _placa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Placa não pode ser vazia.");
                _placa = value.Trim().ToUpper();
            }
        }

        public string Marca
        {
            get => _marca;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marca não pode ser vazia.");
                _marca = value.Trim();
            }
        }

        public string Modelo
        {
            get => _modelo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Modelo não pode ser vazio.");
                _modelo = value.Trim();
            }
        }

        public DateTime HoraEntrada { get; set; }
        public DateTime HoraSaida { get; set; }

        public abstract decimal CalcularTarifa();

        public override string ToString()
        {
            return $"{GetType().Name} - {Placa} ({Marca} {Modelo})";
        }
    }
}
