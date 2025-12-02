// See https://aka.ms/new-console-template for more information
{
    Console.WriteLine("Qual o valor que você tem na carteira em reais: ");

    var entrada = Console.ReadLine();

    double valorEmReais = Convert.ToDouble(entrada);

    double cotacaoDolar = 5.15;

    double valorEmDolar = valorEmReais / cotacaoDolar;

    Console.WriteLine("Valor em reais: R$ " + valorEmReais);
    Console.WriteLine("Valor em dólares: US$ " + (int)valorEmDolar);
}