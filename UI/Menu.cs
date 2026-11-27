using System.Globalization;
using SilversTasks.Models;
using SilversTasks.Services;

namespace SilversTasks.UI;

public static class Menu
{
    private static readonly StudySessionService Service = new();

    public static void Show()
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\n===== SilversTasks =====");
                Console.WriteLine("1 - Cadastrar área\n2 - Listar áreas\n3 - Cadastrar tarefa\n4 - Listar tarefas por área\n5 - Alterar status de tarefa\n6 - Cadastrar sessão\n7 - Listar sessões por área\n8 - Ver total estudado por área\n0 - Sair");
                int option = ReadNumber("Escolha uma opção: ");
                try
                {
                    switch (option)
                    {
                        case 0: Console.WriteLine("Encerrando..."); return;
                        case 1: Service.AddArea(ReadRequired("Nome da área: ")); Console.WriteLine("Área cadastrada!"); break;
                        case 2: ListAreas(); break;
                        case 3: AddTask(); break;
                        case 4: ListTasks(); break;
                        case 5: UpdateTask(); break;
                        case 6: AddSession(); break;
                        case 7: ListSessions(); break;
                        case 8: Console.WriteLine($"Total estudado: {Service.GetTotalStudyTimeInMinutes(ReadAreaId())} minutos"); break;
                        default: Console.WriteLine("Opção inexistente."); break;
                    }
                }
                catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
            }
        }
        catch (EndOfStreamException) { Console.WriteLine("\nEntrada encerrada."); }
    }

    private static void ListAreas()
    {
        var areas = Service.GetAreas();
        if (areas.Count == 0) Console.WriteLine("Nenhuma área cadastrada.");
        foreach (var area in areas) Console.WriteLine($"{area.Id} - {area.Name}");
    }

    private static int ReadAreaId()
    {
        ListAreas();
        return ReadNumber("Id da área: ");
    }

    private static void AddTask()
    {
        int areaId = ReadAreaId();
        string title = ReadRequired("Título: ");
        DateTime? dueDate;
        while (true)
        {
            string input = ReadLine("Prazo (dd/MM/aaaa, ou vazio): ").Trim();
            if (input.Length == 0) { dueDate = null; break; }
            if (DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            { dueDate = date; break; }
            Console.WriteLine("Data inválida.");
        }
        Service.AddTask(areaId, title, dueDate);
        Console.WriteLine("Tarefa cadastrada!");
    }

    private static void ListTasks()
    {
        var tasks = Service.GetTasks(ReadAreaId());
        if (tasks.Count == 0) Console.WriteLine("Nenhuma tarefa nesta área.");
        foreach (var task in tasks)
            Console.WriteLine($"{task.Id} - {task.Title} | {StatusLabel(task.Status)} | Prazo: {task.DueDate?.ToString("dd/MM/yyyy") ?? "Sem prazo"}");
    }

    private static void UpdateTask()
    {
        int id = ReadNumber("Id da tarefa: ");
        int status = ReadNumber("Status (1 - A fazer, 2 - Em andamento, 3 - Concluída): ");
        Service.UpdateTaskStatus(id, (StudyTaskStatus)status);
        Console.WriteLine("Status atualizado!");
    }

    private static string StatusLabel(StudyTaskStatus status) => status switch
    {
        StudyTaskStatus.ToDo => "A fazer",
        StudyTaskStatus.InProgress => "Em andamento",
        StudyTaskStatus.Done => "Concluída",
        _ => "Desconhecido"
    };

    private static void AddSession()
    {
        int areaId = ReadAreaId();
        string subject = ReadRequired("Matéria: ");
        string topic = ReadRequired("Tópico: ");
        int duration;
        do
        {
            duration = ReadNumber("Duração em minutos: ");
            if (duration <= 0) Console.WriteLine("A duração deve ser maior que zero.");
        } while (duration <= 0);
        Service.AddSession(new StudySession { AreaId = areaId, Subject = subject, Topic = topic, Date = DateTime.Now, DurationInMinutes = duration });
        Console.WriteLine("Sessão cadastrada!");
    }

    private static void ListSessions()
    {
        var sessions = Service.GetSessions(ReadAreaId());
        if (sessions.Count == 0) Console.WriteLine("Nenhuma sessão nesta área.");
        foreach (var session in sessions)
            Console.WriteLine($"{session.Id} - {session.Subject}: {session.Topic} | {session.Date:dd/MM/yyyy HH:mm} | {session.DurationInMinutes} minutos");
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            string input = ReadLine(prompt).Trim();
            if (input.Length > 0) return input;
            Console.WriteLine("Este campo é obrigatório.");
        }
    }

    private static int ReadNumber(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt), out int number)) return number;
            Console.WriteLine("Digite um número válido.");
        }
    }
}
