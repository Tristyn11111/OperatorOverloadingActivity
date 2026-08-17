using System;
namespace OperatorOverloadingActivity
{
    class Program
    {
        static void Main(string[] args)
        {
            // Question 1: Fraction
            Console.WriteLine("Question 1: Fraction");
            Fraction fraction1 = new Fraction(1, 2);
            Fraction fraction2 = new Fraction(3, 4);
            Console.WriteLine($"Fraction 1: {fraction1}");
            Console.WriteLine($"Fraction 2: {fraction2}");
            Fraction product = fraction1 * fraction2;
            Fraction quotient = fraction1 / fraction2;
            Console.WriteLine($"Multiplication: {product}");
            Console.WriteLine($"Division: {quotient}");
            Console.WriteLine();
            // Question 2: GameTimer
            Console.WriteLine("Question 2: GameTimer");
            GameTimer timer = new GameTimer(1, 58);
            Console.WriteLine($"Original Timer: {timer}");
            ++timer;
            Console.WriteLine($"Pre-Increment: {timer}");
            GameTimer oldTimer = timer++;
            Console.WriteLine($"Post-Increment: {oldTimer}");
            Console.WriteLine($"Timer After Post-Increment: {timer}");
            --timer;
            Console.WriteLine($"Pre-Decrement: {timer}");
            GameTimer oldTimer2 = timer--;
            Console.WriteLine($"Post-Decrement: {oldTimer2}");
            Console.WriteLine($"Timer After Post-Decrement: {timer}");
            Console.WriteLine();
            // Question 3: Temperature
            Console.WriteLine("Question 3: Temperature");
            Temperature temp1 = new Temperature(25, "C");
            Temperature temp2 = new Temperature(25, "C");
            Temperature temp3 = new Temperature(18, "C");
            Console.WriteLine($"Temp 1: {temp1}");
            Console.WriteLine($"Temp 2: {temp2}");
            Console.WriteLine($"Temp 3: {temp3}");
            Console.WriteLine($"Temp 1 == Temp 2: {temp1 == temp2}");
            Console.WriteLine($"Temp 1 != Temp 3: {temp1 != temp3}");
            Console.WriteLine();
            // Question 4: Delivery
            Console.WriteLine("Question 4: Delivery");
            Delivery delivery1 = new Delivery("123 Main Street", 5.5);
            Delivery delivery2 = new Delivery("45 Church Road", 8.2);
            Console.WriteLine($"Delivery 1: {delivery1}");
            Console.WriteLine($"Delivery 2: {delivery2}");
            Console.WriteLine($"delivery1 < delivery2 : {delivery1 < delivery2}");
            Console.WriteLine($"delivery1 > delivery2 : {delivery1 > delivery2}");
            Console.WriteLine($"delivery1 <= delivery2 : {delivery1 <= delivery2}");
            Console.WriteLine($"delivery1 >= delivery2 : {delivery1 >= delivery2}");
        }
    }
}