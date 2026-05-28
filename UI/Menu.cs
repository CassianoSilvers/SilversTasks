using SilversTasks.Models;
using SilversTasks.Services;

namespace SilversTasks.UI;

public class Menu
{
    private static StudySessionService _studySessionService = new();

    public static void Show()
    {
        int option;

        do
        {
            Console.WriteLine("===== SilversTasks =====");
            Console.WriteLine("1 - Cadastrar sessao");
            Console.WriteLine("2 - Listar sessoes");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha uma opcao: ");
            string input = Console.ReadLine()!;

            bool success = int.TryParse(input, out option);

            if (!success)
            {
                Console.WriteLine("Opcao invalida. Digite um numero.");
                Console.WriteLine();
                option = -1;
                continue;
            }

            if (option == 1)
            {
                Console.Write("Materia: ");
                string subject = Console.ReadLine()!;

                Console.Write("Topico: ");
                string topic = Console.ReadLine()!;

                int durationInMinutes;

                while (true)
                {
                    Console.Write("Duracao em minutos: ");
                    string durationInput = Console.ReadLine()!;

                    bool validDuration = int.TryParse(durationInput, out durationInMinutes);

                    if (validDuration)
                    {
                        break;
                    }

                    Console.WriteLine("Duracao invalida. Digite um numero.");
                }

                StudySession session = new StudySession
                {
                    Subject = subject,
                    Topic = topic,
                    Date = DateTime.Now,
                    DurationInMinutes = durationInMinutes
                };

                _studySessionService.AddSession(session);

                Console.WriteLine("Sessao cadastrada com sucesso!");
            }
            else if (option == 2)
            {
                List<StudySession> sessions = _studySessionService.GetAllSessions();

                foreach (StudySession session in sessions)
                {
                    Console.WriteLine($"Id: {session.Id}");
                    Console.WriteLine($"Materia: {session.Subject}");
                    Console.WriteLine($"Topico: {session.Topic}");
                    Console.WriteLine($"Data: {session.Date}");
                    Console.WriteLine($"Duracao: {session.DurationInMinutes} minutos");
                    Console.WriteLine();
                }
            }
            else if (option == 0)
            {
                Console.WriteLine("Encerrando...");
            }
            else
            {
                Console.WriteLine("Opcao inexistente.");
            }

            Console.WriteLine();
        } while (option != 0);
    }
}
