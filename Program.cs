﻿using HotelReservaLab.Models;

// Exemplo simples de uso do sistema de hospedagem

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Sistema de Reservas de Hotel ===");

// 1. Criar alguns hóspedes
var hospedes = new List<Pessoa>
{
    new Pessoa("Leonardo Santos"),
    new Pessoa("Convidado 1")
};

// 2. Criar uma suíte
var suite = new Suite(
    tipoSuite: "Premium",
    capacidade: 3,
    valorDiaria: 150.00m
);

// 3. Criar uma reserva
int diasReservados = 12;
var reserva = new Reserva(diasReservados);

// 4. Cadastrar suíte e hóspedes
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

// 5. Exibir informações
Console.WriteLine();
Console.WriteLine($"Hóspedes na reserva: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Tipo da suíte: {suite.TipoSuite}");
Console.WriteLine($"Capacidade da suíte: {suite.Capacidade} pessoas");
Console.WriteLine($"Valor da diária: R$ {suite.ValorDiaria:F2}");
Console.WriteLine($"Dias reservados: {diasReservados}");

// 6. Calcular valor total com possível desconto
decimal valorTotal = reserva.CalcularValorDiaria();

Console.WriteLine();
Console.WriteLine($"Valor total da reserva: R$ {valorTotal:F2}");

if (diasReservados > 10)
{
    Console.WriteLine("Desconto de 10% aplicado por reserva superior a 10 dias.");
}

Console.WriteLine();
Console.WriteLine("Reserva concluída com sucesso!");
