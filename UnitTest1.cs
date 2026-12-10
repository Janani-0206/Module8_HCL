
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Xunit;

public class PaymentProcessorTests
{
    private readonly Assembly module1Assembly =
        Assembly.Load("Module1");

    // Test 1: Credit Card Payment
    [Fact]
    public void CreditCardPayment_ShouldProcessSuccessfully()
    {
        var type = module1Assembly.GetType("CreditCardProcessor");

        var payment = Activator.CreateInstance(type, 1000m);

        var output = new StringWriter();
        Console.SetOut(output);

        type.GetMethod("ProcessPayment").Invoke(payment, null);

        Assert.Contains(
            "Credit Card Payment Successful!",
            output.ToString());
    }

    // Test 2: PayPal Payment
    [Fact]
    public void PayPalPayment_ShouldProcessSuccessfully()
    {
        var type = module1Assembly.GetType("PayPalProcessor");

        var payment = Activator.CreateInstance(type, 2000m);

        var output = new StringWriter();
        Console.SetOut(output);

        type.GetMethod("ProcessPayment").Invoke(payment, null);

        Assert.Contains(
            "PayPal Payment Successful!",
            output.ToString());
    }

    // Test 3: Print Receipt
    [Fact]
    public void PrintReceipt_ShouldDisplayPaymentAmount()
    {
        var type = module1Assembly.GetType("CreditCardProcessor");

        var payment = Activator.CreateInstance(type, 1000m);

        var output = new StringWriter();
        Console.SetOut(output);

        type.GetMethod("PrintReceipt").Invoke(payment, null);

        Assert.Contains("Payment Receipt", output.ToString());
        Assert.Contains("1000", output.ToString());
    }
}
