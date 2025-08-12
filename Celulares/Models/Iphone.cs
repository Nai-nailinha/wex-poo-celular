namespace Celulares.Models;

public sealed class Iphone : Smartphone
{
    public Iphone(string numero, string modelo, string imei, int memoria)
        : base(numero, modelo, imei, memoria) { }

    public override void InstalarAplicativo(string nomeApp)
    {
        if (string.IsNullOrWhiteSpace(nomeApp)) throw new ArgumentException("Nome do app é obrigatório.");
        Console.WriteLine($"[App Store] Instalando \"{nomeApp}\" no iPhone {Modelo}...");
    }
}
