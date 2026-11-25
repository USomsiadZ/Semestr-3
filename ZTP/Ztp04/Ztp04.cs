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
// Linia 169: Dodano NewsServiceProxy (wzorzec Proxy).
// Linia 175: Konstruktor przyjmuje serwis i użytkownika.
// Linia 181: SetUser pozwala zmienić użytkownika.
// Linia 190: AddMessage sprawdza uprawnienia do dodawania.
// Linia 199: ReadMessage sprawdza uprawnienia i korzysta z cache.
// Linia 220: EditMessage sprawdza uprawnienia i usuwa wpis z cache po edycji.
// Linia 235: DeleteMessage sprawdza uprawnienia i usuwa wpis z cache po usunięciu.
// Linia 253: Zmieniono Main: demonstracja ról, blokowania operacji i odświeżania cache.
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

// Proxy kontroluje uprawnienia i przechowuje wyniki odczytu.
public class NewsServiceProxy : INewsService
{
    private readonly INewsService service;
    private readonly Dictionary<int, Response> cache = new Dictionary<int, Response>();
    private User user;

    public NewsServiceProxy(INewsService service, User user)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));
        SetUser(user);
    }

    // SetUser pozwala zmienić użytkownika.
    public void SetUser(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user));
        }
        this.user = user;
    }
    // Kontrola uprawnień do dodawania.
    public Response AddMessage(string title, string content)
    {
        if (user.Role != UserRole.User && user.Role != UserRole.Moderator && user.Role != UserRole.Admin)
        {
            return new Response(ResponseStatus.Error, "Brak uprawnień do dodawania.");
        }
        return service.AddMessage(title, content);
    }

    public Response ReadMessage(int id)
    {
        if (user.Role != UserRole.Guest && user.Role != UserRole.User &&
            user.Role != UserRole.Moderator && user.Role != UserRole.Admin)
        {
            return new Response(ResponseStatus.Error, "Brak uprawnień do odczytu.");
        }
        // Dodanie cache do odczytu.
        if (cache.ContainsKey(id))
        {
            Console.WriteLine("Odczyt z cache.");
            return cache[id];
        }

        Response response = service.ReadMessage(id);
        if (response.Status == ResponseStatus.Success)
        {
            cache[id] = response;
        }
        return response;
    }

    // Kontrola uprawnień do edycji.
    public Response EditMessage(int id, string newContent)
    {
        if (user.Role != UserRole.Moderator && user.Role != UserRole.Admin)
        {
            return new Response(ResponseStatus.Error, "Brak uprawnień do edycji.");
        }

        Response response = service.EditMessage(id, newContent);
        if (response.Status == ResponseStatus.Success)
        {
            cache.Remove(id);
        }
        return response;
    }

    public Response DeleteMessage(int id)
    {
        if (user.Role != UserRole.Admin)
        {
            return new Response(ResponseStatus.Error, "Brak uprawnień do usuwania.");
        }

        Response response = service.DeleteMessage(id);
        if (response.Status == ResponseStatus.Success)
        {
            cache.Remove(id);
        }
        return response;
    }
}

public class Program
{
    public static void Main()
    {
        // Korzystamy z proxy zamiast bezpośrednio z NewsService.
        NewsServiceProxy proxy = new NewsServiceProxy(new NewsService(), new User("Ala", UserRole.User));
        INewsService newsService = proxy;

        Console.WriteLine("User - dodawanie i odczyt:");
        // User może dodawać wiadomości.
        Console.WriteLine(newsService.AddMessage("Wiadomość", "Pierwsza treść."));
        // Pierwszy odczyt trafia do serwisu i zapisuje wynik w cache.
        Response firstRead = newsService.ReadMessage(1);
        Console.WriteLine(firstRead);
        // Ponowny odczyt tego samego id korzysta z cache.
        Response secondRead = newsService.ReadMessage(1);
        Console.WriteLine(secondRead);
        // Oba odczyty zwracają ten sam obiekt, więc cache zadziałał.
        Console.WriteLine("Ten sam wynik z cache: " + ReferenceEquals(firstRead, secondRead));
        System.Diagnostics.Debug.Assert(ReferenceEquals(firstRead, secondRead));

        Console.WriteLine("\nUser - zabroniona edycja i usuwanie:");
        // User nie może edytować. Odrzucona operacja nie zmienia treści.
        Console.WriteLine(newsService.EditMessage(1, "Niedozwolona zmiana."));
        // User nie może usuwać. Wiadomość zostaje w serwisie.
        Console.WriteLine(newsService.DeleteMessage(1));
        // Odczyt nadal zwraca pierwotną treść.
        Console.WriteLine(newsService.ReadMessage(1));

        proxy.SetUser(new User("Gość", UserRole.Guest));
        Console.WriteLine("\nGuest - tylko odczyt:");
        // Guest nie może dodawać, edytować ani usuwać.
        Console.WriteLine(newsService.AddMessage("Zabronione", "Treść."));
        Console.WriteLine(newsService.EditMessage(1, "Niedozwolona zmiana."));
        Console.WriteLine(newsService.DeleteMessage(1));
        // Guest może czytać. Ten odczyt jest już w cache.
        Console.WriteLine(newsService.ReadMessage(1));
        // Odczyt nieistniejącej wiadomości kończy się błędem i nie trafia do cache.
        Console.WriteLine(newsService.ReadMessage(2));

        proxy.SetUser(new User("Jan", UserRole.Moderator));
        Console.WriteLine("\nModerator - dodawanie, edycja i odświeżenie cache:");
        // Moderator może dodawać.
        Console.WriteLine(newsService.AddMessage("Druga wiadomość", "Druga treść."));
        // Edycja jest dozwolona i usuwa nieaktualny wpis z cache.
        Console.WriteLine(newsService.EditMessage(1, "Nowa treść."));
        // Kolejny odczyt bierze nową treść z serwisu, a nie starą z cache.
        Console.WriteLine(newsService.ReadMessage(1));
        // Moderator nie może usuwać, więc wiadomość nadal istnieje.
        Console.WriteLine(newsService.DeleteMessage(1));

        proxy.SetUser(new User("Admin", UserRole.Admin));
        Console.WriteLine("\nAdmin - pełne uprawnienia:");
        // Admin może dodawać i edytować.
        Console.WriteLine(newsService.AddMessage("Trzecia wiadomość", "Treść administratora."));
        Console.WriteLine(newsService.EditMessage(1, "Treść po edycji administratora."));
        // Odczyt po edycji zwraca świeżą treść.
        Console.WriteLine(newsService.ReadMessage(1));
        // Admin może usunąć wiadomość. Usunięcie czyści cache.
        Console.WriteLine(newsService.DeleteMessage(1));
        // Odczyt po usunięciu nie zwraca starej treści z cache.
        Console.WriteLine(newsService.ReadMessage(1));
        // Odczyt id, którego nigdy nie było, zwraca błąd.
        Console.WriteLine(newsService.ReadMessage(99));
    }
}
