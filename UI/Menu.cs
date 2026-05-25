namespace SilversTasks.UI;

public class Menu
{
    public void Show()
    {
        Console.WriteLine("=== SilversTasks ===");
        Console.WriteLine("1 - Cadastrar sessão de estudo");
        Console.WriteLine("2 - Listar sessões de estudo");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");
    }
}