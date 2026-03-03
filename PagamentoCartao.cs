using System;

namespace GestaoEstacionamento.Models
{
    public class PagamentoCartao : IPagamento
    {
        private const decimal TaxaAdministrativa = 0.02m;
        public TipoCartao Tipo { get; }

        public PagamentoCartao(TipoCartao tipo)
        {
            Tipo = tipo;
        }

        public void Finalizar(decimal valor)
        {
            var taxa = valor * TaxaAdministrativa;
            var total = valor + taxa;

            Console.WriteLine($"Pagamento com cartão ({Tipo}):");
            Console.WriteLine($"  Valor original: R$ {valor:0.00}");
            Console.WriteLine($"  Taxa administrativa (2%): R$ {taxa:0.00}");
            Console.WriteLine($"  Total a ser cobrado: R$ {total:0.00}");
            Console.WriteLine("Operação concluída. Obrigado!");
        }
    }
}