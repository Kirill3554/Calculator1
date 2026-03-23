// Declare variables and then initialize to zero.
double num1 = 0; double num2 = 0;

// Display title as the C# console calculator app.
Console.WriteLine("Консольный Калькулятор в C#\r");
Console.WriteLine("------------------------\n");

// Ask the user to type the first number.
Console.WriteLine("Напишите число, и нажмите Enter");
num1 = Convert.ToInt32(Console.ReadLine());

// Ask the user to type the second number.
Console.WriteLine("Напишите другое число, и нажмите Enter");
num2 = Convert.ToInt32(Console.ReadLine());

// Ask the user to choose an option.
Console.WriteLine("Выберите действие из предложенного списка:");
Console.WriteLine("\ta - Сложение");
Console.WriteLine("\ts - Вычитание");
Console.WriteLine("\tm - Умножение");
Console.WriteLine("\td - Деление");
Console.Write("Ваш выбор? ");

// Use a switch statement to do the math.
switch (Console.ReadLine())
{
    case "a":
        Console.WriteLine($"Ваш результат: {num1} + {num2} = " + (num1 + num2));
        break;
    case "s":
        Console.WriteLine($"Ваш результат: {num1} - {num2} = " + (num1 - num2));
        break;
    case "m":
        Console.WriteLine($"Ваш результат: {num1} * {num2} = " + (num1 * num2));
        break;
    case "d":
        // Ask the user to enter a non-zero divisor until they do so.
        while (num2 == 0)
        {
            Console.WriteLine("Введите не нулевое число: ");
            num2 = Convert.ToDouble(Console.ReadLine());
        }
        Console.WriteLine($"Ваш результат: {num1} / {num2} = " + (num1 / num2));
        break;

}
// Wait for the user to respond before closing.
Console.Write("Нажмите любую клавишу чтобы закрыть Консольный Калькулятор...");
Console.ReadKey();
