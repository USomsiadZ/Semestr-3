// Twoim celem jest poprawienie systemu do zarządzania zadaniami. Służy on porządkowaniu zadań do wykonania i śledzeniu ich realizacji. Każde zadanie (Task) ma nazwę, planowaną datę rozpoczęcia i zakończenia oraz informację o stanie realizacji. Zadanie można oznaczyć jako wykonane, podając datę jego ukończenia. System rozróżnia zadania wykonane terminowo, wykonane z opóźnieniem oraz niewykonane.

// Obecna implementacja pozwala na porządkowanie ich jedynie przy pomocy nazwy. W praktycznych projektach zadania są jednak zwykle organizowane hierarchicznie - projekt może składać się z etapów, etapy z mniejszych grup zadań, a te z konkretnych czynności.

// Zaproponuj rozwiązanie, które pozwoli na tworzenie hierarchii zadań i jednolite zarządzanie zarówno pojedynczymi zadaniami, jak i ich grupami.

// Krok 1 – hierarchia zadań
// Rozbuduj system o możliwość tworzenia grup zadań.

// Grupa może zawierać dowolną liczbę pojedynczych zadań oraz innych grup. Powinno być możliwe tworzenie hierarchii o dowolnej liczbie poziomów zagłębienia.

// Rozstrzygnij, w jaki sposób grupa ma określać swoją datę rozpoczęcia i zakończenia oraz stan realizacji (ale nie przechowuj w grupie kopii tych informacji, wartości te powinny odzwierciedlać aktualny stan zawartych w niej zadań), a także jak ma działać oznaczenie grupy jako wykonanej.

// Zaproponuj sposób obsługi pustej grupy.

// Krok 2 – prezentacja hierarchii i postępu projektu
// Dodaj możliwość czytelnego wyświetlenia struktury projektu, uwzględniając:

// nazwy zadań i grup;
// poziomy zagłębienia(np.poprzez wcięcia);
// stan realizacji poszczególnych elementów.
// Przykładowy wynik:

// Projekt aplikacji[W trakcie]
//   Backend [Ukończony]
// Implementacja API[Ukończony]
//     Testy API [Ukończony]
// Frontend[W trakcie]
//     Projekt interfejsu[Ukończony]
//     Implementacja widoków [Oczekuje]

// Dodaj również możliwość obliczania procentowego postępu realizacji dowolnego elementu hierarchii. Przyjmij następujące zasady:

// Pojedyncze zadanie ma postęp 0% (niewykonane) albo 100% (wykonane).
// Postęp grupy jest obliczany na podstawie liczby ukończonych zadań elementarnych w całej jej hierarchii (niezależnie od poziomu zagłębienia i czasu trwania). Grupy nie są liczone jako dodatkowe zadania.
// Zwróć uwagę, że średnia arytmetyczna procentów ukończenia bezpośrednich podgrup nie zawsze daje poprawny wynik.

// Krok 3 – grupa zadań opcjonalnych
// Wprowadź dodatkowy rodzaj grupy, reprezentujący alternatywne sposoby realizacji zadania.

// W odróżnieniu od zwykłej grupy, która wymaga wykonania wszystkich podzadań, grupa zadań opcjonalnych jest uznawana za ukończoną, gdy wykonano przynajmniej jedno z jej podzadań.

// Zastanów się, jakie znaczenie powinna mieć operacja oznaczenia całej grupy alternatywnej jako wykonanej. Zaproponuj i uzasadnij przyjęte rozwiązanie.

// Krok 4 – testowanie rozwiązania
// Zmodyfikuj program demonstracyjny, tworząc przykładowy projekt zawierający:

// przynajmniej trzy poziomy hierarchii (licząc od korzenia);
// kilka grup i zadań elementarnych;
// zadania wykonane terminowo, z opóźnieniem oraz niewykonane;
// grupy o różnym stopniu ukończenia.

//Task po nazwie → Herarchicznie po subtask itp
//AED grupami
//Obliczać % wykonania zadania
using System;
using System.Collections.Generic;
using System.Linq;

public class Task
{
    public string Name { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public bool IsCompleted { get; private set; } = false;
    public bool IsLate { get; private set; } = false;

    // Konstruktor klasy Task, ustawiający nazwę oraz daty początku i końca zadania
    public Task(string name, DateTime startDate, DateTime endDate)
    {
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
    }

    // Metoda oznaczająca zadanie jako wykonane; przyjmuje datę wykonania i sprawdza, czy zadanie wykonano na czas
    public void MarkAsCompleted(DateTime completionDate)
    {
        if (IsCompleted)
            return;

        IsCompleted = true;
        IsLate = completionDate > EndDate;
    }

    // Zwraca status zadania: "Completed", "Completed Late" lub "Pending"
    public string GetStatus()
    {
        if (IsCompleted)
            return IsLate ? "[Completed Late]" : "[Completed]";
        return "[Pending]";
    }

    // Używana do wyświetlenia szczegółów zadania wraz ze statusem
    public override string ToString()
    {
        return $"{Name} ({StartDate:dd.MM.yyyy} to {EndDate:dd.MM.yyyy}) - Status: {GetStatus()}";
    }
}

public class Program
{
    public static void Main()
    {
        // Przykładowe zadania
        var task1 = new Task("1A - Implementacja algorytmu sortowania", new DateTime(2026, 10, 21), new DateTime(2026, 10, 27));
        var task2 = new Task("1B - Analiza złożoności czasowej", new DateTime(2026, 10, 24), new DateTime(2026, 10, 31));
        var task3 = new Task("2A - Projektowanie schematu bazy danych", new DateTime(2026, 10, 28), new DateTime(2026, 11, 3));
        var task4 = new Task("2B - Tworzenie zapytań SQL", new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

        // Oznaczanie przykładowych zadań jako wykonane (z różnymi datami ukończenia)
        task1.MarkAsCompleted(new DateTime(2026, 10, 25)); // Wykonane na czas
        task2.MarkAsCompleted(new DateTime(2026, 11, 1)); // Wykonane z opóźnieniem
        // task3 i task4 są jeszcze niewykonane

        // Lista zadań (przykładowa organizacja wyłącznie według nazw)
        var tasks = new List<Task> { task1, task2, task3, task4 };

        // Wyświetlanie listy zadań i ich statusów
        Console.WriteLine("Lista zadań:");
        foreach (var task in tasks)
        {
            Console.WriteLine(task);
        }
    }
}
