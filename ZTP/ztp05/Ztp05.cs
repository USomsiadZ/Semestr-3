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

// COMPOSITE - wspólna klasa dla zadań i grup
public abstract class TaskComponent
{
    public string Name { get; }

    internal TaskGroup Parent { get; set; }

    protected TaskComponent(string name)
    {
        Name = name;
    }

    public abstract DateTime? StartDate { get; }
    public abstract DateTime? EndDate { get; }

    public abstract bool IsCompleted { get; }
    public abstract bool IsLate { get; }

    public abstract int TotalTasks { get; }
    public abstract int CompletedTasks { get; }

    public abstract void MarkAsCompleted(DateTime date);

    public double GetProgress()
    {
        if (TotalTasks == 0)
            return 0;

        return 100.0 * CompletedTasks / TotalTasks;
    }

    public string GetStatus()
    {
        if (!IsCompleted)
            return CompletedTasks > 0 ? "[In Progress]" : "[Pending]";

        return IsLate ? "[Completed Late]" : "[Completed]";
    }

    public virtual void Print(int level = 0)
    {
        string indent = new string(' ', level * 2);

        Console.WriteLine(
            $"{indent}{Name} {GetStatus()} " +
            $"({GetProgress():F1}%)"
        );
    }
}

// Pojedyncze zadanie
public class Task : TaskComponent
{
    public override DateTime? StartDate { get; }
    public override DateTime? EndDate { get; }

    private bool completed = false;
    private bool late = false;

    public override bool IsCompleted => completed;
    public override bool IsLate => late;

    public override int TotalTasks => 1;
    public override int CompletedTasks => completed ? 1 : 0;

    public Task(string name, DateTime start, DateTime end)
        : base(name)
    {
        if (end < start)
            throw new ArgumentException("Niepoprawne daty.");

        StartDate = start;
        EndDate = end;
    }

    public override void MarkAsCompleted(DateTime date)
    {
        if (completed)
            return;

        completed = true;
        late = date > EndDate;
    }
}

// STRATEGY - interfejs reguły ukończenia grupy
public interface ICompletionPolicy
{
    bool IsCompleted(IReadOnlyList<TaskComponent> tasks);
    bool IsLate(IReadOnlyList<TaskComponent> tasks);
}

// STRATEGY - wszystkie zadania muszą być wykonane
public class AllCompletionPolicy : ICompletionPolicy
{
    public bool IsCompleted(IReadOnlyList<TaskComponent> tasks)
    {
        // Puste podgrupy nie blokują ukończenia; sama pusta grupa oczekuje.
        return tasks.Any(t => t.TotalTasks > 0) &&
               tasks.All(t => t.TotalTasks == 0 || t.IsCompleted);
    }

    public bool IsLate(IReadOnlyList<TaskComponent> tasks)
    {
        return IsCompleted(tasks) &&
               tasks.Any(t => t.IsLate);
    }
}

// STRATEGY - wystarczy jedno wykonane zadanie
public class AnyCompletionPolicy : ICompletionPolicy
{
    public bool IsCompleted(IReadOnlyList<TaskComponent> tasks)
    {
        return tasks.Any(t => t.IsCompleted);
    }

    public bool IsLate(IReadOnlyList<TaskComponent> tasks)
    {
        return IsCompleted(tasks) &&
               tasks.Where(t => t.IsCompleted)
                    .All(t => t.IsLate);
    }
}

// COMPOSITE - grupa zadań korzystająca ze strategii ukończenia
public class TaskGroup : TaskComponent
{
    protected readonly List<TaskComponent> children = new();

    // Strategia określa warunki ukończenia grupy
    private readonly ICompletionPolicy policy;

    public TaskGroup(
        string name,
        ICompletionPolicy policy = null
    ) : base(name)
    {
        this.policy = policy ?? new AllCompletionPolicy();
    }

    public void Add(TaskComponent task)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task));

        if (task.Parent != null)
            throw new InvalidOperationException(
                "Zadanie należy już do innej grupy.");

        // Zapobieganie cyklom w hierarchii
        for (TaskComponent current = this;
             current != null;
             current = current.Parent)
        {
            if (ReferenceEquals(current, task))
                throw new InvalidOperationException(
                    "Nie można utworzyć cyklu.");
        }

        if (children.Contains(task))
            throw new InvalidOperationException(
                "Zadanie już dodano.");

        children.Add(task);
        task.Parent = this;
    }

    // Daty obliczane dynamicznie
    public override DateTime? StartDate =>
        children.Select(t => t.StartDate).Min();

    public override DateTime? EndDate =>
        children.Select(t => t.EndDate).Max();

    // Delegowanie sprawdzania statusu do polityki
    public override bool IsCompleted =>
        policy.IsCompleted(children);

    public override bool IsLate =>
        policy.IsLate(children);

    // Rekurencyjne zliczanie zadań elementarnych
    public override int TotalTasks =>
        children.Sum(t => t.TotalTasks);

    public override int CompletedTasks =>
        children.Sum(t => t.CompletedTasks);

    // Sprawdza, czy można ukończyć całą grupę
    private bool CanCompleteAll()
    {
        foreach (var child in children)
        {
            if (child.TotalTasks == 0 || child.IsCompleted)
                continue;

            if (child is TaskGroup group)
            {
                if (group.policy is AnyCompletionPolicy)
                    return false;

                if (!group.CanCompleteAll())
                    return false;
            }
        }

        return true;
    }

    public override void MarkAsCompleted(DateTime date)
    {
        // Grupa alternatywna nie wybiera zadania za nas
        if (policy is AnyCompletionPolicy)
            throw new InvalidOperationException(
                "Wybierz konkretne zadanie alternatywne.");

        if (!CanCompleteAll())
            throw new InvalidOperationException(
                "Najpierw wybierz zadanie w grupie alternatywnej.");

        foreach (var child in children)
        {
            if (child.TotalTasks > 0 && !child.IsCompleted)
                child.MarkAsCompleted(date);
        }
    }

    public override void Print(int level = 0)
    {
        base.Print(level);

        foreach (var child in children)
            child.Print(level + 1);
    }
}

// Specjalny rodzaj grupy
public class OptionalTaskGroup : TaskGroup
{
    public OptionalTaskGroup(string name)
        : base(name, new AnyCompletionPolicy())
    {
    }
}

// Program demonstracyjny
public class Program
{
    public static void Main()
    {
        // Główny projekt
        var project = new TaskGroup("Projekt aplikacji");

        // Grupy
        var backend = new TaskGroup("Backend");
        var frontend = new TaskGroup("Frontend");
        var database = new TaskGroup("Baza danych");
        var api = new TaskGroup("Implementacja API");

        // Grupa alternatywna
        var technologies = new OptionalTaskGroup(
            "Wybór technologii"
        );

        // Zadania API
        var task1 = new Task(
            "Endpointy API",
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 10)
        );

        var task2 = new Task(
            "Testy API",
            new DateTime(2026, 10, 5),
            new DateTime(2026, 10, 15)
        );

        // Zadania bazy danych
        var task3 = new Task(
            "Schemat bazy danych",
            new DateTime(2026, 10, 10),
            new DateTime(2026, 10, 25)
        );

        var task4 = new Task(
            "Zapytania SQL",
            new DateTime(2026, 10, 25),
            new DateTime(2026, 11, 20)
        );

        // Zadania frontend
        var task5 = new Task(
            "Projekt interfejsu",
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 20)
        );

        var task6 = new Task(
            "Implementacja widoków",
            new DateTime(2026, 10, 20),
            new DateTime(2026, 11, 30)
        );

        // Alternatywne technologie
        var react = new Task(
            "React",
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 10)
        );

        var angular = new Task(
            "Angular",
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 10)
        );

        // Zadania wykonane terminowo
        task1.MarkAsCompleted(new DateTime(2026, 10, 8));
        task5.MarkAsCompleted(new DateTime(2026, 10, 15));
        react.MarkAsCompleted(new DateTime(2026, 10, 9));

        // Zadania wykonane z opóźnieniem
        task2.MarkAsCompleted(new DateTime(2026, 10, 18));
        task3.MarkAsCompleted(new DateTime(2026, 10, 28));

        // Budowanie hierarchii
        api.Add(task1);
        api.Add(task2);

        database.Add(task3);
        database.Add(task4);

        backend.Add(api);
        backend.Add(database);

        technologies.Add(react);
        technologies.Add(angular);

        frontend.Add(task5);
        frontend.Add(task6);
        frontend.Add(technologies);

        project.Add(backend);
        project.Add(frontend);

        // Wyświetlenie struktury
        Console.WriteLine("=== PROJEKT ===");
        project.Print();

        // Statystyki
        Console.WriteLine("\n=== STATYSTYKI ===");

        Console.WriteLine(
            $"Wszystkie zadania: {project.TotalTasks}");

        Console.WriteLine(
            $"Ukończone zadania: {project.CompletedTasks}");

        Console.WriteLine(
            $"Postęp: {project.GetProgress():F1}%");

        Console.WriteLine(
            $"Początek: {project.StartDate:dd.MM.yyyy}");

        Console.WriteLine(
            $"Koniec: {project.EndDate:dd.MM.yyyy}");

        // Ukończenie całej grupy
        Console.WriteLine("\n=== UKOŃCZENIE BAZY ===");

        database.MarkAsCompleted(new DateTime(2026, 11, 18));
        database.Print();

        // Pusta grupa
        Console.WriteLine("\n=== PUSTA GRUPA ===");

        var empty = new TaskGroup("Pusta grupa");
        empty.Print();

        Console.WriteLine(
            $"Data: {empty.StartDate?.ToString("dd.MM.yyyy") ?? "Brak"}");

        // Grupa alternatywna
        Console.WriteLine("\n=== ALTERNATYWY ===");

        technologies.Print();

        try
        {
            technologies.MarkAsCompleted(DateTime.Now);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        // Końcowy postęp projektu
        Console.WriteLine("\n=== POSTĘP KOŃCOWY ===");
        project.Print();
    }
}
