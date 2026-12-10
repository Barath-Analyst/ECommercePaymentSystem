namespace ECommercePaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment");
            Console.WriteLine("PayPal Login Verified");
            Console.WriteLine("Payment Processed Successfully");
        }
    }
}