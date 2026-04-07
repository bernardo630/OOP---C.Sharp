using System;
class MainClass
{
   public static void Main(string[] args)
    {
        Console.WriteLine("Classes, Objectos, Escopos de Visibilidade");
        Produto p1 = new Produto();

        p1.Nome = "Banana";
        p1.Preco = 250.00;
        p1.Comprar(100);
        p1.Vender(30);
        
        Console.WriteLine(p1.ObterTexto());

        Produto p2 = new Produto("Maçã", 300.00);
        p2.Comprar(50);
        p2.Vender(20);
        Console.WriteLine(p2.ObterTexto());

        Produto p3 = new Produto("Abacaxi", 100.00);
        p3.Comprar(20);
        p3.Vender(5);
        Console.WriteLine(p3.ObterTexto());

    }
}