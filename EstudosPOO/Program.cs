class Program
{
    static void Main(string[] args)
    {
        Pessoas obj = new Pessoas();
        obj.Nome = "Limão";
        obj.Preco = 2;
        obj.Quantidade = 4;
        Console.WriteLine($"Nome: {obj.Nome}");
        Console.WriteLine($"Preço: {obj.Preco}");
        Console.WriteLine($"Quantidade: {obj.Quantidade}");
    }
}