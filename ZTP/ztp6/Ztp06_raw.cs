// Dany jest prosty system wysyłania wiadomości, udostępniający dwie implementacje serwisu:

// ConsoleMessageSender - symuluje wysyłanie wiadomości, wypisując je na konsolę.
// UnreliableMessageSender - symuluje zawodny serwis, w którym wysyłanie wiadomości może się nie powieść, a odpowiedź jest opóźniona.
// Twoim zadaniem jest rozbudowanie systemu, tak aby możliwe było niezależne dodawanie różnych funkcjonalności do istniejących serwisów, bez modyfikowania ich implementacji.

// Wymagania
// Zaimplementuj następujące rozszerzenia:

// Anonimizacja: Wszystkie cyfry w treści wiadomości są maskowane, zanim opuszczą system (np. zastąpione *).
// Ponawianie: Nieudane wysyłki są ponawiane aż do uzyskania sukcesu lub osiągnięcia ustalonego limitu prób. Maksymalna liczba prób powinna być konfigurowalna.
// Logowanie: Każda próba wysyłki jest logowana wraz z czasem jej trwania i wynikiem.
// Limit: Ograniczenie liczby wiadomości, które można wysłać za pośrednictwem serwisu (zdecyduj czy limit dotyczy wszystkich prób czy tylko udanych wysyłek).
// Zaproponuj i zaimplementuj jedno własne rozszerzenie, które uznasz za sensowne w takim systemie.
// Rozszerzenia powinny działać niezależnie od siebie i w dowolnej kombinacji. Klient systemu ma korzystać z niego tak samo, niezależnie od tego, które rozszerzenia są włączone.
using System;
using System.Threading;

public class Message
{
    public string Recipient { get; }
    public string Title { get; }
    public string Content { get; }

    public Message(string recipient, string title, string content)
    {
        Recipient = recipient;
        Title = title;
        Content = content;
    }
}

public class SendResult
{
    public bool Success { get; }
    public string ErrorMessage { get; }

    public SendResult(bool success, string errorMessage = "")
    {
        Success = success;
        ErrorMessage = errorMessage;
    }
}

public interface IMessageSender
{
    SendResult Send(Message message);
}

// Prosty serwis, który wypisuje wiadomości na konsolę.
public class ConsoleMessageSender : IMessageSender
{
    public SendResult Send(Message message)
    {
        Console.WriteLine($"To: {message.Recipient}");
        Console.WriteLine($"Title: {message.Title}");
        Console.WriteLine($"Content: {message.Content}");
        Console.WriteLine();

        return new SendResult(true);
    }
}

// Symulacja serwisu, w którym wysyłanie wiadomości może się nie udać.
public class UnreliableMessageSender : IMessageSender
{
    private int attemptCount = 0;

    public SendResult Send(Message message)
    {
        attemptCount++;
        Thread.Sleep(200); // Symulacja opóźnienia odpowiedzi serwisu

        // Co trzecie wywołanie kończy się sukcesem.
        if (attemptCount % 3 == 0)
        {
            Console.WriteLine($"Message sent to {message.Recipient}");
            return new SendResult(true);
        }

        return new SendResult(false, "Temporary service error");
    }
}

public class Program
{
    public static void Main()
    {
        var message = new Message(
            "alice@example.com",
            "Potwierdzenie zamówienia",
            "Dziękujemy za zamówienie. Telefon kontaktowy: 123-456-789."
        );

        IMessageSender sender = new ConsoleMessageSender();

        Console.WriteLine("=== Console sender ===");
        SendResult result = sender.Send(message);
        Console.WriteLine($"Success: {result.Success}");

        Console.WriteLine("\n=== Unreliable sender ===");
        sender = new UnreliableMessageSender();

        for (int i = 0; i < 4; i++)
        {
            result = sender.Send(message);
            Console.WriteLine(
                $"Attempt {i + 1}: " +
                (result.Success ? "Success" : result.ErrorMessage)
            );
        }
    }
}