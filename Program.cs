using System;
using GestaoEstacionamento;
using GestaoEstacionamento.Models;



Console.WriteLine("Gestão de Estacionamento\n");
Console.WriteLine("Escolha o tipo de veículo:");
Console.WriteLine("1 - Carro");
Console.WriteLine("2 - Motocicleta");
Console.Write("Opção: ");
var tipo = Console.ReadLine()?.Trim();

Console.Write("Placa: ");
var placa = Console.ReadLine()?.Trim() ?? "";
if (string.IsNullOrWhiteSpace(placa))
{
    Console.WriteLine("Placa não pode ser vazia. Encerrando.");
    return;
}

Console.Write("Marca: ");
var marca = Console.ReadLine()?.Trim() ?? "";
if (string.IsNullOrWhiteSpace(marca))
{
    Console.WriteLine("Marca não pode ser vazia. Encerrando.");
    return;
}

Console.Write("Modelo: ");
var modelo = Console.ReadLine()?.Trim() ?? "";
if (string.IsNullOrWhiteSpace(modelo))
{
    Console.WriteLine("Modelo não pode ser vazio. Encerrando.");
    return;
}

Console.Write("Hora de entrada (HH:mm): ");
var horaEntradaStr = Console.ReadLine()?.Trim();

DateTime horaEntrada;
if (!TimeSpan.TryParse(horaEntradaStr, out var ts))
{
    Console.WriteLine("Formato inválido. Utilizando hora atual como entrada.");
    horaEntrada = DateTime.Now;
}
else
{
    horaEntrada = DateTime.Today + ts;
}

Veiculo veiculo;
switch (tipo)
{
    case "1":
    case "carro":
    case "Carro":
        veiculo = new Carro
        {
            Placa = placa,
            Marca = marca,
            Modelo = modelo,
            HoraEntrada = horaEntrada
        };
        break;
    default:
        veiculo = new Motocicleta
        {
            Placa = placa,
            Marca = marca,
            Modelo = modelo,
            HoraEntrada = horaEntrada
        };
        break;
}

var estacionamento = new Estacionamento();
estacionamento.RegistrarEntrada(veiculo);
veiculo.HoraSaida = DateTime.Now;

decimal tarifa = veiculo.CalcularTarifa();
PrintTicket(veiculo, tarifa);

// Solicitar método de pagamento
IPagamento pagamento = SolicitarMetodoPagamento();
pagamento.Finalizar(tarifa);

static IPagamento SolicitarMetodoPagamento()
{
    Console.WriteLine("\nEscolha o método de pagamento:");
    Console.WriteLine("1 - Cartão de Débito");
    Console.WriteLine("2 - Cartão de Crédito");
    Console.WriteLine("3 - Dinheiro");
    Console.WriteLine("4 - PIX");
    Console.Write("Opção: ");
    
    var opcao = Console.ReadLine()?.Trim();
    
    return opcao switch
    {
        "1" => new PagamentoCartao(TipoCartao.Debito),
        "2" => new PagamentoCartao(TipoCartao.Credito),
        "3" => new PagamentoDinheiro(),
        "4" => new PagamentoPix(),
        _ => throw new InvalidOperationException("Opção de pagamento inválida.")
    };
}

static void PrintTicket(Veiculo veiculo, decimal tarifa)
{
    Console.WriteLine(new string('-', 40));
    Console.WriteLine(veiculo);
    Console.WriteLine($"Entrada: {veiculo.HoraEntrada:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Saída:   {veiculo.HoraSaida:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Total a pagar: R$ {tarifa:0.00}");
}

