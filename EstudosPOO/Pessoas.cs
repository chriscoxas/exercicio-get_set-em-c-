class Pessoas
{
    public string nome;
    public double preco;
    public int quantidade;

    public string Nome
    {
        get{ return nome; }
        set{ nome = value; }
    }
    public double Preco
    
    {
        get{ return preco; }
        set{ preco = value; }
    }
    
    public int Quantidade
    {
        get{ return quantidade; }
        set{ quantidade = value; }
    }

    public double ValorTotal()
    {
        return (preco * quantidade);
    }

    void Mostrar()
    {
        Console.WriteLine($"Produto:{Nome}\nPreço{Preco}\nQuantidade:{Quantidade}\n");
    }
}
