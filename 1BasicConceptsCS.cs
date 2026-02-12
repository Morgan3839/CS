/*************************
 * Автор: Дорожко Ксения *
 * ***********************/

using System;

class Program {
  static void Main() {

    // задание 1
    Console.Write("Enter the number: ");
    int a = int.Parse(Console.ReadLine());
        
    Console.Write("Enter the power of the number: ");
    int n = int.Parse(Console.ReadLine());

    int result = 1;

    for (int index = 0; index < n; index++) {
      result = result * a;
    }

    Console.WriteLine("a^n = " + result);

    // задание 2
    Console.Write("\nEnter the number: ");
    int x = int.Parse(Console.ReadLine());

    if (x < 100) {
  Console.WriteLine("The number must be >=100");
  return;
}

    string text = x.ToString();

    char secondNumber = text[1];
    string withoutSecondNumber = text.Remove(1, 1);
    string nResult = withoutSecondNumber + secondNumber;

    Console.WriteLine("n = " + nResult);
  }
}