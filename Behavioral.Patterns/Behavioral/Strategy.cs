namespace Behavioral
{
    interface IPaymentStrategy
    {
        bool Pay(double amount);
    }

    class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        private readonly string _expiryDate;

        public CreditCardPayment(string cardNumber, string expiryDate)
        {
            _cardNumber = cardNumber;
            _expiryDate = expiryDate;
        }

        public bool Pay(double amount)
        {
            string last4 = _cardNumber.Length >= 4
                ? _cardNumber.Substring(_cardNumber.Length - 4)
                : _cardNumber;

            Console.WriteLine($"Charging ${amount} to credit card ending in {last4}");
            return true;
        }
    }

    class PayPalPayment : IPaymentStrategy
    {
        private readonly string email;

        public PayPalPayment(string email)
        {
            this.email = email;
        }

        public bool Pay(double amount)
        {
            Console.WriteLine("Sending $" + amount + " via PayPal to " + email);
            return true;
        }
    }

    class CryptoPayment : IPaymentStrategy
    {
        private readonly string walletAddress;

        public CryptoPayment(string walletAddress)
        {
            this.walletAddress = walletAddress;
        }

        public bool Pay(double amount)
        {
            Console.WriteLine("Transferring $" + amount + " in crypto to " + walletAddress);
            return true;
        }
    }

    class CheckoutService
    {
        private IPaymentStrategy _paymentStrategy;

        public CheckoutService(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        public bool Checkout(double amount)
        {
            return _paymentStrategy.Pay(amount);
        }
    }

    internal class Strategy
    {
        //static void Main()
        //{
        //    var checkout = new CheckoutService(new CreditCardPayment("4111111111111111", "12/26"));
        //    checkout.Checkout(99.99);

        //    checkout.SetPaymentStrategy(new PayPalPayment("user@example.com"));
        //    checkout.Checkout(49.99);

        //    checkout.SetPaymentStrategy(new CryptoPayment("0xABC123..."));
        //    checkout.Checkout(149.99);
        //}
    }
}
