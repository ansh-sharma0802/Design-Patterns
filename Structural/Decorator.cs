namespace Structural
{
    interface ITextView
    {
        void Render();
    }

    class PlainTextView : ITextView
    {
        private readonly string _text;

        public PlainTextView(string text)
        {
            _text = text;
        }

        public void Render()
        {
            Console.WriteLine(_text);
        }
    }

    abstract class TextDecorator : ITextView
    {
        protected readonly ITextView _inner;

        public TextDecorator(ITextView inner)
        {
            _inner = inner;
        }

        public abstract void Render();
    }

    class BoldDecorator : TextDecorator
    {
        public BoldDecorator(ITextView inner) : base(inner)
        {

        }

        public override void Render()
        {
            Console.WriteLine("<b>");
            _inner.Render();
            Console.WriteLine("</b>");
        }
    }

    class ItalicDecorator : TextDecorator
    {
        public ItalicDecorator(ITextView inner) : base(inner)
        {

        }

        public override void Render()
        {
            Console.WriteLine("<i>");
            _inner.Render();
            Console.WriteLine("</i>");
        }
    }

    class UnderlineDecorator : TextDecorator
    {
        public UnderlineDecorator(ITextView inner) : base(inner)
        {

        }

        public override void Render()
        {
            Console.WriteLine("<u>");
            _inner.Render();
            Console.WriteLine("</u>");
        }
    }

    //class Decorator
    //{
    //    static void Main()
    //    {
    //        ITextView text = new PlainTextView("Hello, World!");

    //        // Plain text
    //        Console.Write("Plain:                   ");
    //        text.Render();
    //        Console.WriteLine();

    //        // Single decorator: Bold
    //        Console.Write("Bold:                    ");
    //        ITextView boldText = new BoldDecorator(text);
    //        boldText.Render();
    //        Console.WriteLine();

    //        // Two decorators: Italic + Underline
    //        Console.Write("Italic + Underline:      ");
    //        ITextView italicUnderline = new UnderlineDecorator(new ItalicDecorator(text));
    //        italicUnderline.Render();
    //        Console.WriteLine();

    //        // Three decorators: Bold + Italic + Underline
    //        Console.Write("Bold + Italic + Underline: ");
    //        ITextView allStyles = new UnderlineDecorator(
    //            new ItalicDecorator(new BoldDecorator(text)));
    //        allStyles.Render();
    //        Console.WriteLine();
    //    }
    //}
}

namespace CoffeeExample
{
    interface ICoffee
    {
        double GetCost();
        string GetDescription();
    }

    class SimpleCoffee : ICoffee
    {
        public double GetCost() => 1.00;

        public string GetDescription() => "Simple Coffee";
    }

    abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee _inner;

        protected CoffeeDecorator(ICoffee inner)
        {
            _inner = inner;
        }

        public abstract double GetCost();
        public abstract string GetDescription();
    }

    class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee inner) : base(inner)
        {
            
        }

        public override double GetCost()
            => _inner.GetCost() + 0.50;

        public override string GetDescription()
            => _inner.GetDescription() + ", milk";
    }

    class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee inner) : base(inner)
        {

        }

        public override double GetCost() => _inner.GetCost() + 0.20;

        public override string GetDescription() => _inner.GetDescription() + ", sugar";
    }

    class WhippedCreamDecorator : CoffeeDecorator
    {
        public WhippedCreamDecorator(ICoffee inner) : base(inner)
        {

        }

        public override double GetCost() => _inner.GetCost() + 1.00;

        public override string GetDescription() => _inner.GetDescription() + ", whipped cream";
    }

    //public class CoffeeShopDemo
    //{
    //    public static void Main()
    //    {
    //        ICoffee order1 = new SimpleCoffee();
    //        Console.WriteLine($"Order 1: {order1.GetDescription()} | ${order1.GetCost():F2}");

    //        ICoffee order2 = new SugarDecorator(new MilkDecorator(new SimpleCoffee()));
    //        Console.WriteLine($"Order 2: {order2.GetDescription()} | ${order2.GetCost():F2}");

    //        ICoffee order3 = new WhippedCreamDecorator(
    //            new SugarDecorator(new MilkDecorator(new MilkDecorator(new SimpleCoffee()))));
    //        Console.WriteLine($"Order 3: {order3.GetDescription()} | ${order3.GetCost():F2}");
    //    }
    //}
}
