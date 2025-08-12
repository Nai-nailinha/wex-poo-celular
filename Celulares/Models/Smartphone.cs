namespace Celulares.Models;

public abstract class Smartphone
{
    public string Numero { get; private set; }
    public string Modelo { get; }
    public string Imei { get; }
    public int Memoria { get; } // GB

    protected Smartphone(string numero, string modelo, string imei, int memoria)
    {
        if (string.IsNullOrWhiteSpace(numero)) throw new ArgumentException("Número é obrigatório.");
        if (string.IsNullOrWhiteSpace(modelo)) throw new ArgumentException("Modelo é obrigatório.");
        if (string.IsNullOrWhiteSpace(imei))   throw new ArgumentException("IMEI é obrigatório.");
        if (memoria <= 0)                       throw new ArgumentException("Memória deve ser > 0.");

        Numero = numero.Trim();
        Modelo = modelo.Trim();
        Imei   = imei.Trim();
        Memoria = memoria;
    }

    public virtual void Ligar()            => Console.WriteLine($"Ligando de {Numero}...");
    public virtual void ReceberLigacao()   => Console.WriteLine("Recebendo ligação...");
    public void TrocarNumero(string novo)
    {
        if (string.IsNullOrWhiteSpace(novo)) throw new ArgumentException("Novo número inválido.");
        Numero = novo.Trim();
    }

    public abstract void InstalarAplicativo(string nomeApp);

    public override string ToString() => $"{GetType().Name} {Modelo} | IMEI: {Imei} | {Memoria}GB";
}
