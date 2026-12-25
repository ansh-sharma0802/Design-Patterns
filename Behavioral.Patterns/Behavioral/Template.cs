using System.Globalization;

namespace Behavioral
{
    class Order
    {
        public string Id { get; }
        public double Subtotal { get; }

        public Order(string id, double subtotal)
        {
            Id = id;
            Subtotal = subtotal;
        }
    }

    abstract class OrderProcessor
    {
        public void ProcessOrder(Order order)
        {
            ValidateOrder(order);
            CalculateTotal(order);
            ApplyDiscount(order);
            ProcessPayment(order);
            SendConfirmation(order);
            Console.WriteLine("Order processing complete: " + order.Id);
        }

        protected abstract void ValidateOrder(Order order);
        protected abstract void CalculateTotal(Order order);
        protected abstract void ProcessPayment(Order order);

        protected virtual void ApplyDiscount(Order order) { }

        protected virtual void SendConfirmation(Order order)
        {
            Console.WriteLine("Sending email confirmation for order " + order.Id);
        }
    }

    class StandardOrderProcessor : OrderProcessor
    {
        private const double shipping = 5.99;

        protected override void CalculateTotal(Order order)
        {
            double total = order.Subtotal + shipping;
            Console.WriteLine($"Standard total: {total:C2} (including {shipping:C2} shipping)");
        }

        protected override void ProcessPayment(Order order)
        {
            Console.WriteLine("Processing payment via standard gateway...");
        }

        protected override void ValidateOrder(Order order)
        {
            Console.WriteLine("Validating standard order: checking stock and address...");
        }
    }

    class PrimeOrderProcessor : OrderProcessor
    {
        protected override void CalculateTotal(Order order)
        {
            Console.WriteLine($"Prime total: {order.Subtotal:C2} (free shipping)");
        }

        protected override void ProcessPayment(Order order)
        {
            Console.WriteLine("Processing payment via Prime billing...");
        }

        protected override void ValidateOrder(Order order)
        {
            Console.WriteLine("Validating Prime order: checking membership and stock...");
        }

        protected override void ApplyDiscount(Order order)
        {
            Console.WriteLine("Applying 10% Prime member discount...");
        }
    }

    class InternationalOrderProcessor : OrderProcessor
    {
        private const double shipping = 24.99;

        protected override void ValidateOrder(Order order)
        {
            Console.WriteLine("Validating international order: customs, restricted items...");
        }

        protected override void CalculateTotal(Order order)
        {
            double customs = order.Subtotal * 0.15;
            double total = order.Subtotal + shipping + customs;
            Console.WriteLine($"International total: {total:C2} (shipping: {shipping:C2}, customs: {customs:C2})");
        }

        protected override void ProcessPayment(Order order)
        {
            Console.WriteLine("Processing payment with currency conversion...");
        }

        protected override void SendConfirmation(Order order)
        {
            Console.WriteLine("Sending multi-language confirmation with tracking for order " + order.Id);
        }
    }


    class Template
    {
        //static void Main()
        //{
        //    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

        //    var order1 = new Order("ORD-001", 49.99);
        //    var order2 = new Order("ORD-002", 149.99);
        //    var order3 = new Order("ORD-003", 89.99);

        //    OrderProcessor standard = new StandardOrderProcessor();
        //    standard.ProcessOrder(order1);

        //    Console.WriteLine();

        //    OrderProcessor prime = new PrimeOrderProcessor();
        //    prime.ProcessOrder(order2);

        //    Console.WriteLine();

        //    OrderProcessor international = new InternationalOrderProcessor();
        //    international.ProcessOrder(order3);
        //}
    }
}
