/*************************
 * Автор: Дорожко Ксения *
 * ***********************/

using System;

class Program {
  static void Main() {

    // задание 1
    int a;
    int n;
    int result;
    
    Console.Write("Enter the number: ");
    a = int.Parse(Console.ReadLine());
        
    Console.Write("Enter the power of the number: ");
    n = int.Parse(Console.ReadLine());

    result = 1;

    for (int index = 0; index < n; ++index) {
      result = result * a;
    }

    Console.WriteLine("a^n = " + result);

    // задание 2
    int x;
    string text;
    char secondNumber;
    string withoutSecondNumber;
    string nResult;
    
    Console.Write("\nEnter the number: ");
    x = int.Parse(Console.ReadLine());

    if (x < 100) {
      Console.WriteLine("The number must be >=100");
      return;
}
    
    text = x.ToString();
    secondNumber = text[1];
    withoutSecondNumber = text.Remove(1, 1);
    nResult = withoutSecondNumber + secondNumber;

    Console.WriteLine("n = " + nResult);
  }
}
