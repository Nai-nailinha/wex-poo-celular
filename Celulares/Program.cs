using Celulares.Models;

try
{
    Smartphone nokia  = new Nokia("81-90000-0001", "3310",   "N-1234567890", 4);
    Smartphone iphone = new Iphone("81-90000-0002", "14 Pro", "I-0987654321", 256);

    Console.WriteLine(nokia);
    nokia.Ligar();
    nokia.ReceberLigacao();
    nokia.InstalarAplicativo("WhatsApp");

    Console.WriteLine();

    Console.WriteLine(iphone);
    iphone.Ligar();
    iphone.ReceberLigacao();
    iphone.InstalarAplicativo("Instagram");

    iphone.TrocarNumero("81-98888-7777");
    Console.WriteLine($"Novo número do iPhone: {iphone.Numero}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"[Validação] {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"[Erro] {ex.Message}");
}
