// See https://aka.ms/new-console-template for more information
//Faça um programa que pergunte a distância que um passageiro deseja percorrer em Km. Calcule 
//o preço da viagem, cobrando R$0.50 por Km para viagens até 200Km e R$0.45 para viagens 
//mais longas, além de uma taxa fixa de R$ 5,65. Apresente os números com formatação em 
//moeda nacional.
using System;
{ 
Console.WriteLine("Digite a distância que deseja percorrer em Km: ");
    double distancia = Convert.ToDouble(Console.ReadLine());
    double precoPorKm;
    if (distancia <= 200)
    {
        precoPorKm = 0.50;
    }
    else
    {
        precoPorKm = 0.45;
    }
    double taxaFixa = 5.65;
    double precoTotal = (distancia * precoPorKm) + taxaFixa;
    Console.WriteLine($"O preço total da viagem é: {precoTotal:C}");
}