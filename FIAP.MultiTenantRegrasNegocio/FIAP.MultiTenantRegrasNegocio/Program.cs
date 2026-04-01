using FIAP.MultiTenantRegrasNegocio.Clientes;

// Prática ruim
public static class Descontos
{
    public static decimal CalculaDesconto(string cliente, decimal valor)
    {
        if (cliente == "contoso")
            return valor * 0.90m; // 10% de desconto

        if (cliente == "microsoft")
            return valor * 0.85m; // 15% de desconto

        if (cliente == "xpto")
            return valor * 0.80m; // 20% de desconto

        return valor; // Sem desconto
    }
}



//Prática melhor
public class Factory
{
    public IDesconto Criar(string cliente) =>
        cliente switch
        {
            "contoso" => new FIAP.MultiTenantRegrasNegocio.Clientes.Contoso.Desconto(),
            "microsoft" => new FIAP.MultiTenantRegrasNegocio.Clientes.Microsoft.Desconto(),
            "xpto" => new FIAP.MultiTenantRegrasNegocio.Clientes.XPTO.Desconto(),
            _ => throw new ArgumentException("Cliente inválido", "cliente")
        };
}

public class Program
{
    public static void Main(string[] args)
    {
        var factory = new Factory();
        var desconto = factory.Criar("contoso");

        var resultado = desconto.CalculaDesconto(1000);

        Console.WriteLine(resultado);
    }
}