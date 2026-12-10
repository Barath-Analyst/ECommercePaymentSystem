namespace ECommercePaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment");
            Console.WriteLine("Card Authorization Successful");
            Console.WriteLine("Payment Processed Successfully");
        }
    }
}