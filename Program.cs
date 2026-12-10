using System;
using System.Collections.Generic;

namespace ECommercePaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> payments = new List<PaymentProcessor>();

            payments.Add(new CreditCardProcessor(2500));
            payments.Add(new PayPalProcessor(1500));

            foreach (PaymentProcessor payment in payments)
            {
                Console.WriteLine("----------------------------");

                payment.ProcessPayment();
                payment.PrintReceipt();
            }

            Console.WriteLine("----------------------------");
            Console.WriteLine("All Payments Completed");
        }
    }
}