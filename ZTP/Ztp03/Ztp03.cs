// Dany jest kod klas reprezentujących:

// punkt na płaszczyźnie,
// figurę składającą się z kolejnych punktów oraz
// rysunek mogący zawierać wiele figur.
// Przykładowy kod Main pokazuje sposób użycia tych klas.

// Obecnie tworzenie rysunku wymaga ręcznego przygotowania list punktów i figur, co może stać się niewygodne i podatne na błędy.

// Chcemy uprościć ten proces, umożliwiając stopniowe konstruowanie rysunku za pomocą wygodnego interfejsu, bez konieczności bezpośredniego zarządzania listami.

// Wymagania
// Zaprojektuj mechanizm pozwalający tworzyć rysunek poprzez wykonywanie kolejnych operacji:

// Rozpoczęcie nowej figury - wskazanie jej punktu początkowego.
// Dodanie punktu - określenie kolejnego punktu aktualnie tworzonej figury.
// Zamknięcie figury - połączenie ostatniego punktu z pierwszym.
// Zakończenie budowania - uzyskanie gotowego obiektu Drawing.
// Rysunek może zawierać dowolną liczbę figur. Figury mogą być otwarte lub zamknięte.

// Rozpoczęcie nowej figury powinno automatycznie zakończyć konstruowanie poprzedniej, nawet jeśli nie została ona zamknięta.

// Zadbaj o zapewnienie wygodnego interfejsu umożliwiającego łańcuchowe wywoływanie operacji (fluent interface). Przykładowy sposób użycia może wyglądać następująco:

// Drawing drawing = new DrawingBuilder()
//     .MoveTo(100, 400)
//     .LineTo(200, 50)
//     .LineTo(450, 300)
//     .LineTo(250, 250)
//     .Close()
//     .MoveTo(300, 350)
//     .LineTo(350, 100)
//     .LineTo(50, 200)
//     .Build();

// Zadbaj o poprawną obsługę kolejności operacji, np.:

// Nie można dodawać punktów bez wcześniejszego rozpoczęcia figury.
// Nie można zamknąć figury, która nie została rozpoczęta.
// Zamknięcie figury powinno kończyć jej konstruowanie.
// Zakończenie budowania powinno uwzględniać również ostatnią figurę, nawet jeśli nie została zamknięta.
// Określ, co powinno dziać się z obiektem odpowiedzialnym za konstruowanie rysunku po pobraniu gotowego rezultatu:

// obiekt może zostać ponownie wykorzystany do stworzenia kolejnego rysunku,
// albo zakończenie budowania uniemożliwia jego dalsze używanie.
// Wybierz jedno z tych rozwiązań i zaimplementuj je konsekwentnie.

// Gotowy rysunek powinien być niezależny od dalszych operacji wykonywanych podczas konstruowania kolejnych obiektów.

// Testowanie
// Przygotuj program demonstracyjny, który zaprezentuje zarówno przykład poprawnego konstruowania rysunku, jak i zachowanie podczas wywołania operacji w niewłaściwej kolejności.
using System;
using System.Collections.Generic;

// Klasa reprezentująca punkt
class Point
{
    // Współrzędne punktu
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

// Klasa reprezentująca figurę
class Figure
{
    // Punkty, które tworzą figurę
    private readonly List<Point> points;

    public Figure(List<Point> points)
    {
        this.points = new List<Point>(points);
    }

    public override string ToString()
    {
        return $"Figura: {string.Join(", ", points)}";
    }
}

// Klasa reprezentująca rysunek
class Drawing
{
    // Lista figur tworzących rysunek
    private readonly List<Figure> figures;

    public Drawing(List<Figure> figures)
    {
        this.figures = new List<Figure>(figures);
    }

    public override string ToString()
    {
        return $"Rysunek: \n{string.Join("\n", figures)}";
    }
}

class DrawingBuilder
{
    private readonly List<Figure> figures = new List<Figure>();
    private List<Point> currentPoints;

    public DrawingBuilder MoveTo(int x, int y)
    {
        FinishCurrentFigure();

        currentPoints = new List<Point>();
        currentPoints.Add(new Point(x, y));
        return this;
    }

    public DrawingBuilder LineTo(int x, int y)
    {
        if (currentPoints == null)
        {
            throw new InvalidOperationException(
                "Najpierw trzeba rozpocząć figurę metodą MoveTo.");
        }

        currentPoints.Add(new Point(x, y));
        return this;
    }

    public DrawingBuilder Close()
    {
        if (currentPoints == null)
        {
            throw new InvalidOperationException(
                "Nie można zamknąć figury, która nie została rozpoczęta.");
        }

        Point firstPoint = currentPoints[0];
        currentPoints.Add(new Point(firstPoint.X, firstPoint.Y));
        FinishCurrentFigure();
        return this;
    }

    public Drawing Build()
    {
        FinishCurrentFigure();

        Drawing result = new Drawing(figures);

        // Po Build builder jest gotowy do tworzenia kolejnego rysunku.
        figures.Clear();
        return result;
    }

    private void FinishCurrentFigure()
    {
        if (currentPoints != null)
        {
            figures.Add(new Figure(currentPoints));
            currentPoints = null;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        DrawingBuilder builder = new DrawingBuilder();

        Drawing drawing = builder
            .MoveTo(100, 400)
            .LineTo(200, 50)
            .LineTo(450, 300)
            .LineTo(250, 250)
            .Close()
            .MoveTo(300, 350)
            .LineTo(350, 100)
            .LineTo(50, 200)
            .Build();

        Console.WriteLine("Poprawnie zbudowany rysunek:");
        Console.WriteLine(drawing);

        Console.WriteLine("\nOperacja w złej kolejności:");
        try
        {
            builder.LineTo(10, 20);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
        }

        // Pokazanie, że builder może być użyty ponownie.
        Drawing secondDrawing = builder
            .MoveTo(0, 0)
            .LineTo(10, 10)
            .Build();

        Console.WriteLine("\nDrugi, niezależny rysunek:");
        Console.WriteLine(secondDrawing);
    }
}
