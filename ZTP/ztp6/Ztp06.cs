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
using System.Diagnostics;
using System.Text.RegularExpressions;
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

public abstract class MessageSenderDecorator : IMessageSender
{
    protected readonly IMessageSender inner;

    protected MessageSenderDecorator(IMessageSender inner)
    {
        this.inner = inner;
    }

    public virtual SendResult Send(Message message) => inner.Send(message);
}

public class AnonymizingSender : MessageSenderDecorator
{
    public AnonymizingSender(IMessageSender inner) : base(inner) { }

    public override SendResult Send(Message message)
    {
        string masked = Regex.Replace(message.Content, @"\d", "*");
        return inner.Send(new Message(message.Recipient, message.Title, masked));
    }
}

public class RetrySender : MessageSenderDecorator
{
    private readonly int maxAttempts;

    public RetrySender(IMessageSender inner, int maxAttempts) : base(inner)
    {
        if (maxAttempts < 1)
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        this.maxAttempts = maxAttempts;
    }

    public override SendResult Send(Message message)
    {
        SendResult result = null;
        for (int i = 0; i < maxAttempts; i++)
        {
            result = inner.Send(message);
            if (result.Success)
                return result;
        }
        return new SendResult(false, $"Failed after {maxAttempts} attempts: {result.ErrorMessage}");
    }
}

public class LoggingSender : MessageSenderDecorator
{
    public LoggingSender(IMessageSender inner) : base(inner) { }

    public override SendResult Send(Message message)
    {
        var sw = Stopwatch.StartNew();
        SendResult result = inner.Send(message);
        sw.Stop();

        Console.WriteLine(
            $"[LOG] to={message.Recipient} time={sw.ElapsedMilliseconds}ms " +
            (result.Success ? "OK" : $"FAIL ({result.ErrorMessage})"));
        return result;
    }
}

public class LimitSender : MessageSenderDecorator
{
    private readonly int limit;
    private int sentCount = 0;

    public LimitSender(IMessageSender inner, int limit) : base(inner)
    {
        this.limit = limit;
    }

    public override SendResult Send(Message message)
    {
        if (sentCount >= limit)
            return new SendResult(false, $"Limit of {limit} messages reached");

        SendResult result = inner.Send(message);
        if (result.Success)
            sentCount++;
        return result;
    }
}

public class ValidatingSender : MessageSenderDecorator
{
    public ValidatingSender(IMessageSender inner) : base(inner) { }

    public override SendResult Send(Message message)
    {
        if (string.IsNullOrWhiteSpace(message.Recipient) || !message.Recipient.Contains('@'))
            return new SendResult(false, $"Invalid recipient: '{message.Recipient}'");
        if (string.IsNullOrWhiteSpace(message.Content))
            return new SendResult(false, "Empty content");

        return inner.Send(message);
    }
}

public class Program
{
    static void Client(IMessageSender sender, Message message)
    {
        SendResult result = sender.Send(message);
        Console.WriteLine($"Result: {(result.Success ? "Success" : result.ErrorMessage)}");
    }

    public static void Main()
    {
        var message = new Message(
            "alice@example.com",
            "Potwierdzenie zamówienia",
            "Dziękujemy za zamówienie. Telefon kontaktowy: 123-456-789."
        );

        Console.WriteLine("=== 1. Console + anonimizacja ===");
        Client(new AnonymizingSender(new ConsoleMessageSender()), message);

        Console.WriteLine("\n=== 2. Unreliable + logowanie + ponawianie (max 5) ===");
        Client(
            new RetrySender(
                new LoggingSender(new UnreliableMessageSender()),
                maxAttempts: 5),
            message);

        Console.WriteLine("\n=== 3. Za mało prób (max 2) ===");
        Client(
            new RetrySender(
                new LoggingSender(new UnreliableMessageSender()),
                maxAttempts: 2),
            message);

        Console.WriteLine("\n=== 4. Limit 2 udanych wysyłek ===");
        IMessageSender limited = new LimitSender(
            new AnonymizingSender(new ConsoleMessageSender()), limit: 2);
        for (int i = 0; i < 3; i++)
            Client(limited, message);

        Console.WriteLine("\n=== 5. Wszystko naraz + walidacja ===");
        IMessageSender full =
            new ValidatingSender(
                new LimitSender(
                    new RetrySender(
                        new LoggingSender(
                            new AnonymizingSender(new UnreliableMessageSender())),
                        maxAttempts: 5),
                    limit: 1));

        Client(full, new Message("zly-adres", "Test", "Kod: 1234"));
        Client(full, message);
        Client(full, message);
    }
}