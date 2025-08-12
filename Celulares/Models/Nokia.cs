namespace Celulares.Models;

public sealed class Nokia : Smartphone
{
    public Nokia(string numero, string modelo, string imei, int memoria)
        : base(numero, modelo, imei, memoria) { }

    public override void InstalarAplicativo(string nomeApp)
    {
        if (string.IsNullOrWhiteSpace(nomeApp)) throw new ArgumentException("Nome do app é obrigatório.");
        Console.WriteLine($"[Nokia Store] Instalando \"{nomeApp}\" no Nokia {Modelo}...");
    }
}
