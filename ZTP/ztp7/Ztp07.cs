using System;
using System.Collections.Generic;

public class Order
{
    private readonly Dictionary<string, bool> products = new(); // Produkty: nazwa -> czy spakowany
    private bool IsPaid => state.IsPaid; // Czy zamówienie zostało opłacone?
    private OrderState state = new CreatedState();

    private void SetState(OrderState newState)
    {
        state = newState;
        Console.WriteLine($"Stan zamówienia: {state.Name}");
    }

    // Dodaje produkt do zamówienia
    public void AddProduct(string product) => state.AddProduct(this, product);

    // Zatwierdza zamówienie
    public void SubmitOrder() => state.SubmitOrder(this);

    // Oznacza zamówienie jako opłacone
    public void ConfirmPayment() => state.ConfirmPayment(this);

    // Oznacza dany produkt jako spakowany
    public void PackProduct(string product) => state.PackProduct(this, product);

    // Wysyła zamówienie
    public void ShipOrder() => state.ShipOrder(this);

    // Anuluje zamówienie
    public void CancelOrder() => state.CancelOrder(this);

    // Wyświetla szczegóły zamówienia
    public void ShowOrderDetails()
    {
        Console.WriteLine($"Zamówienie [{state.Name}, {(IsPaid ? "Opłacone" : "Nieopłacone")}]:");
        foreach (var product in products)
        {
            Console.WriteLine($" - {product.Key}: {(product.Value ? "Spakowany" : "Nie spakowany")}");
        }
    }

    private abstract class OrderState
    {
        public abstract string Name { get; }
        public virtual bool IsPaid => false;

        public virtual void AddProduct(Order order, string product) => NotAllowed("dodanie produktu");
        public virtual void SubmitOrder(Order order) => NotAllowed("złożenie zamówienia");
        public virtual void ConfirmPayment(Order order) => NotAllowed("potwierdzenie płatności");
        public virtual void PackProduct(Order order, string product) => NotAllowed("pakowanie produktu");
        public virtual void ShipOrder(Order order) => NotAllowed("wysłanie zamówienia");
        public virtual void CancelOrder(Order order) => NotAllowed("anulowanie zamówienia");

        protected void NotAllowed(string operation)
        {
            Console.WriteLine($"Błąd: {operation} jest niedozwolone w stanie {Name}.");
        }

        protected void Cancel(Order order)
        {
            if (IsPaid)
            {
                Console.WriteLine("Środki zostały zwrócone klientowi.");
            }

            Console.WriteLine("Zamówienie zostało anulowane.");
            order.SetState(new CanceledState());
        }
    }

    private class CreatedState : OrderState
    {
        public override string Name => "Nowe";

        public override void AddProduct(Order order, string product)
        {
            if (order.products.ContainsKey(product))
            {
                Console.WriteLine($"Błąd: produkt {product} jest już w zamówieniu.");
                return;
            }

            order.products.Add(product, false);
            Console.WriteLine($"Dodano produkt: {product}");
        }

        public override void SubmitOrder(Order order)
        {
            if (order.products.Count == 0)
            {
                Console.WriteLine("Błąd: nie można złożyć pustego zamówienia.");
                return;
            }

            Console.WriteLine("Zamówienie zostało złożone i oczekuje na opłatę.");
            order.SetState(new SubmittedState());
        }

        public override void CancelOrder(Order order) => Cancel(order);
    }

    private class SubmittedState : OrderState
    {
        public override string Name => "Złożone";

        public override void ConfirmPayment(Order order)
        {
            Console.WriteLine("Płatność została potwierdzona.");
            order.SetState(new PaidState());
        }

        public override void CancelOrder(Order order) => Cancel(order);
    }

    private class PaidState : OrderState
    {
        public override string Name => "Opłacone";
        public override bool IsPaid => true;

        public override void PackProduct(Order order, string product)
        {
            if (!order.products.ContainsKey(product))
            {
                Console.WriteLine($"Błąd: produkt {product} nie należy do zamówienia.");
                return;
            }

            if (order.products[product])
            {
                Console.WriteLine($"Błąd: produkt {product} jest już spakowany.");
                return;
            }

            order.products[product] = true;
            Console.WriteLine($"Produkt {product} został spakowany.");

            if (!order.products.ContainsValue(false))
            {
                Console.WriteLine("Wszystkie produkty zostały spakowane.");
                order.SetState(new PackedState());
            }
        }

        public override void ShipOrder(Order order)
        {
            Console.WriteLine("Błąd: nie można wysłać zamówienia, nie wszystkie produkty są spakowane.");
        }

        public override void CancelOrder(Order order) => Cancel(order);
    }

    private class PackedState : OrderState
    {
        public override string Name => "Spakowane";
        public override bool IsPaid => true;

        public override void ShipOrder(Order order)
        {
            Console.WriteLine("Zamówienie zostało wysłane.");
            order.SetState(new ShippedState());
        }

        public override void CancelOrder(Order order) => Cancel(order);
    }

    private class ShippedState : OrderState
    {
        public override string Name => "Wysłane";
        public override bool IsPaid => true;
    }

    private class CanceledState : OrderState
    {
        public override string Name => "Anulowane";
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== 1. Poprawny przebieg zamówienia ===");
        Order order = new Order();

        // Dodawanie produktów
        order.AddProduct("Laptop");
        order.AddProduct("Myszka");
        order.ShowOrderDetails();

        // Złożenie zamówienia
        order.SubmitOrder();

        // Potwierdzenie płatności
        order.ConfirmPayment();

        // Spakowanie produktów
        order.PackProduct("Laptop");
        order.PackProduct("Myszka");
        order.ShowOrderDetails();

        // Wysłanie zamówienia
        order.ShipOrder();
        order.ShowOrderDetails();

        Console.WriteLine();
        Console.WriteLine("=== 2. Operacje niedozwolone w różnych stanach ===");
        Order order2 = new Order();
        order2.SubmitOrder();
        order2.ConfirmPayment();
        order2.PackProduct("Laptop");
        order2.ShipOrder();
        order2.AddProduct("Laptop");
        order2.AddProduct("Laptop");
        order2.AddProduct("Monitor");
        order2.SubmitOrder();

        order2.AddProduct("Klawiatura");
        order2.SubmitOrder();
        order2.PackProduct("Laptop");
        order2.ShipOrder();
        order2.ConfirmPayment();

        order2.ConfirmPayment();
        order2.AddProduct("Klawiatura");
        order2.PackProduct("Telefon");
        order2.PackProduct("Laptop");
        order2.PackProduct("Laptop");
        order2.ShipOrder();
        order2.PackProduct("Monitor");

        order2.AddProduct("Klawiatura");
        order2.PackProduct("Monitor");
        order2.ConfirmPayment();
        order2.ShipOrder();

        order2.AddProduct("Klawiatura");
        order2.PackProduct("Laptop");
        order2.ShipOrder();
        order2.CancelOrder();
        order2.ShowOrderDetails();

        Console.WriteLine();
        Console.WriteLine("=== 3. Anulowanie przed płatnością ===");
        Order order3 = new Order();
        order3.AddProduct("Książka");
        order3.SubmitOrder();
        order3.CancelOrder();
        order3.ConfirmPayment();
        order3.AddProduct("Długopis");
        order3.CancelOrder();
        order3.ShowOrderDetails();

        Console.WriteLine();
        Console.WriteLine("=== 4. Anulowanie po potwierdzeniu płatności ===");
        Order order4 = new Order();
        order4.AddProduct("Telefon");
        order4.AddProduct("Etui");
        order4.SubmitOrder();
        order4.ConfirmPayment();
        order4.PackProduct("Telefon");
        order4.CancelOrder();
        order4.PackProduct("Etui");
        order4.ShipOrder();
        order4.ShowOrderDetails();

        Console.WriteLine();
        Console.WriteLine("=== 5. Rozbudowa: anulowanie spakowanego zamówienia ===");
        Order order5 = new Order();
        order5.AddProduct("Słuchawki");
        order5.SubmitOrder();
        order5.ConfirmPayment();
        order5.PackProduct("Słuchawki");
        order5.CancelOrder();
        order5.ShipOrder();
        order5.ShowOrderDetails();
    }
}
