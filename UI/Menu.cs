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
            ShowOptions();

            Console.Write("Escolha uma opção: ");
            string input = Console.ReadLine()!;

            bool success = int.TryParse(input, out option);

            if (!success)
            {
                Console.WriteLine("Opção inválida. Digite um número.");
                Console.WriteLine();
                option = -1;
                continue;
            }

            if (option == 1)
            {
                RegisterSession();
            }
            else if (option == 2)
            {
                ListSessions();
            }
            else if (option == 3)
            {
                ShowTotalStudyTime();
            }
            else if (option == 0)
            {
                Console.WriteLine("Encerrando...");
            }
            else
            {
                Console.WriteLine("Opção inexistente.");
            }

            Console.WriteLine();
        } while (option != 0);
    }

    private static void ShowOptions()
    {
        Console.WriteLine("===== SilversTasks =====");
        Console.WriteLine("1 - Cadastrar sessão");
        Console.WriteLine("2 - Listar sessões");
        Console.WriteLine("3 - Ver total estudado");
        Console.WriteLine("0 - Sair");
    }

    private static void RegisterSession()
    {
        Console.Write("Matéria: ");
        string subject = Console.ReadLine()!;

        Console.Write("Tópico: ");
        string topic = Console.ReadLine()!;

        int durationInMinutes = ReadValidDuration();

        StudySession session = new StudySession
        {
            Subject = subject,
            Topic = topic,
            Date = DateTime.Now,
            DurationInMinutes = durationInMinutes
        };

        _studySessionService.AddSession(session);

        Console.WriteLine("Sessão cadastrada com sucesso!");
    }

    private static void ListSessions()
    {
        List<StudySession> sessions = _studySessionService.GetAllSessions();

        if (sessions.Count == 0)
        {
            Console.WriteLine("Nenhuma sessão cadastrada.");
            return;
        }

        foreach (StudySession session in sessions)
        {
            Console.WriteLine($"Id: {session.Id}");
            Console.WriteLine($"Matéria: {session.Subject}");
            Console.WriteLine($"Tópico: {session.Topic}");
            Console.WriteLine($"Data: {session.Date}");
            Console.WriteLine($"Duração: {session.DurationInMinutes} minutos");
            Console.WriteLine();
        }
    }

    private static int ReadValidDuration()
    {
        int durationInMinutes;

        while (true)
        {
            Console.Write("Duração em minutos: ");
            string durationInput = Console.ReadLine()!;

            bool validDuration = int.TryParse(durationInput, out durationInMinutes);

            if (validDuration)
            {
                return durationInMinutes;
            }

            Console.WriteLine("Duração inválida. Digite um número.");
        }
    }

    private static void ShowTotalStudyTime()
    {
        int totalMinutes = _studySessionService.GetTotalStudyTimeInMinutes();

        Console.WriteLine($"Total estudado: {totalMinutes} minutos");
    }
}
