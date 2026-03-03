using System;

namespace GestaoEstacionamento.Models
{
    public class PagamentoPix : IPagamento
    {
        public void Finalizar(decimal valor)
        {
            var chave = Guid.NewGuid().ToString("N");
            Console.WriteLine("Pagamento via PIX:");
            Console.WriteLine($"  Chave gerada: {chave}");
            Console.WriteLine($"  Total a pagar: R$ {valor:0.00}");
            Console.WriteLine("Aguardando confirmação do PIX...");
            Console.WriteLine("Operação concluída. Obrigado!");
        }
    }
}