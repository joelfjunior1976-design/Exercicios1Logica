// See https://aka.ms/new-console-template for more information
//Faça um programa que leia a largura e altura de uma parede, calcule e mostre a área a ser 
//pintada e a quantidade de tinta necessária sabendo que 1 litro pinta 0,5 m².

{
   Console.WriteLine("Digite a largura da parede em metros:");
    double largura = double.Parse(Console.ReadLine());

   Console.WriteLine("Digite a altura da parede em metros:");
    double altura = double.Parse(Console.ReadLine());

    double area = largura * altura;
    double tintaNecessaria = area / 0.5;
    
    Console.WriteLine($"A área da parede é {area} m².");
    Console.WriteLine($"A quantidade de tinta necessária é {tintaNecessaria} litros.");
}