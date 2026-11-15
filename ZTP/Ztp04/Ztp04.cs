// Dany jest kod serwisu zarządzającego wiadomościami. Celem zadania jest umożliwienie:

// Kontroli dostępu do funkcji serwisu w oparciu o rolę użytkownika.
// Cache'owania wyników operacji odczytu (aby zwiększyć wydajność aplikacji).
// Opis kodu
// Klasa NewsService umożliwia zarządzanie wiadomościami (newsami). Udostępnia ona następujące metody:

// AddMessage: Dodaje nową wiadomość.
// ReadMessage: Odczytuje treść wiadomości na podstawie jej id.
// EditMessage: Edytuje zawartość wiadomości o określonym id.
// DeleteMessage: Usuwa wiadomość o określonym id.
// Każda metoda zwraca obiekt Response, który zawiera status operacji (Success lub Error) oraz odpowiedni komunikat. Dołączone są również typy User i UserRole, które definiują użytkowników oraz ich role:

// Guest – może jedynie czytać wiadomości.
// User – może czytać i dodawać wiadomości.
// Moderator – może czytać, dodawać i edytować wiadomości.
// Admin – ma pełne uprawnienia: może czytać, dodawać, edytować i usuwać wiadomości.
// Pojedyncza wiadomość w systemie jest reprezentowana przez klasę Message. Każda wiadomość ma unikalne Id, Title oraz Content.

// Wymagania
// Nie modyfikuj NewsService.
// Zachowaj możliwość korzystania z serwisu poprzez INewsService (rozwiązanie powinno być przezroczyste dla klienta).
// Oddziel dodatkowe mechanizmy od podstawowej logiki zarządzania wiadomościami.
// Zastosuj odpowiedni wzorzec strukturalny.
// Zdecyduj, w jaki sposób warstwa pośrednicząca otrzymuje dane o użytkowniku.
// Należy unieważniać cache po operacji edycji lub usunięcia wiadomości.
// Testowanie
// Wykaż, że:

// użytkownicy mogą wykonywać wyłącznie dozwolone operacje
// próby wykonania niedozwolonych operacji nie modyfikują danych
// ponowny odczyt korzysta z cache
// cache jest poprawnie odświeżany - edycja i usunięcie nie powodują zwracania nieaktualnych danych.
// Adapter
// Fascade
using System;
using System.Collections.Generic;
using System.Linq;

public interface INewsService
{
    Response AddMessage(string title, string content);
    Response ReadMessage(int id);
    Response EditMessage(int id, string newContent);
    Response DeleteMessage(int id);
}

public enum ResponseStatus
{
    Success, Error
}

public class Response
{
    public ResponseStatus Status { get; }
    public string Message { get; }
    public int? MessageId { get; }

    public Response(ResponseStatus status, string message, int? messageId = null)
    {
        Status = status;
        Message = message;
        MessageId = messageId;
    }

    public override string ToString()
    {
        string idInfo = MessageId.HasValue
            ? $" (ID: {MessageId.Value})"
            : "";
        return $"{Status}: {Message}{idInfo}";
    }
}

public enum UserRole
{
    Guest,
    User,
    Moderator,
    Admin
}

public class User
{
    public string Name { get; }
    public UserRole Role { get; }

    public User(string name, UserRole role)
    {
        Name = name;
        Role = role;
    }
}

public class Message
{
    public int Id { get; }
    public string Title { get; }
    public string Content { get; set; }

    public Message(int id, string title, string content)
    {
        Id = id;
        Title = title;
        Content = content;
    }
}

public class NewsService : INewsService
{
    private readonly List<Message> messages  = new List<Message>();
    private int nextId = 1;

    public Response AddMessage(string title, string content)
    {
        var message = new Message(nextId++, title, content);
        messages.Add(message);
        return new Response(
            ResponseStatus.Success,
            "Message added successfully.",
            message.Id
        );
    }

    public Response ReadMessage(int id)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message != null)
        {
            return new Response(ResponseStatus.Success, $"{message.Title}: {message.Content}");
        }
        return new Response(ResponseStatus.Error, "Message not found.");
    }

    public Response EditMessage(int id, string newContent)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message == null)
        {
            return new Response(ResponseStatus.Error, "Message not found.");
        }

        message.Content = newContent;
        return new Response(ResponseStatus.Success, "Message edited successfully.");
    }

    public Response DeleteMessage(int id)
    {
        var message = messages.FirstOrDefault(m => m.Id == id);
        if (message == null)
        {
            return new Response(ResponseStatus.Error, "Message not found.");
        }

        messages.Remove(message);
        return new Response(ResponseStatus.Success, "Message deleted successfully.");
    }
}

public class Program
{
    public static void Main()
    {
        // Tworzymy instancję rzeczywistego serwisu
        INewsService newsService = new NewsService();

        // Dodawanie wiadomości
        Console.WriteLine(newsService.AddMessage("Breaking News", "New breakthrough in AI technology."));
        Console.WriteLine(newsService.AddMessage("Market Update", "Stocks soar after positive earnings reports."));

        // Odczyt wiadomości
        Console.WriteLine(newsService.ReadMessage(1));
        Console.WriteLine(newsService.ReadMessage(2));

        // Próbujemy odczytać wiadomość, która nie istnieje
        Console.WriteLine(newsService.ReadMessage(99));

        // Edycja wiadomości
        Console.WriteLine(newsService.EditMessage(1, "Updated content: AI technology is advancing rapidly."));

        // Odczyt wiadomości po edycji
        Console.WriteLine(newsService.ReadMessage(1));

        // Usunięcie wiadomości
        Console.WriteLine(newsService.DeleteMessage(2));

        // Próba odczytania usuniętej wiadomości
        Console.WriteLine(newsService.ReadMessage(2));
    }
}
