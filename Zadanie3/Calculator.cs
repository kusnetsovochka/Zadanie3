namespace CalculatorSpace;

class Calculator
{
    private int Plus(int one, int two)
    {
        return one + two;
    }

    private int Minus(int one, int two)
    {
        return one - two;
    }

    private int Multiply(int one, int two)
    {
        return one * two;
    }

    private int Divide(int one, int two)
    {
        return one / two;
    }

    public int Calculate(int num1, int num2, char operand)
    {
        int answer = 0;
        switch (operand)
        {
            case '+':
                answer = Plus(num1, num2);
                break;
            case '-':
                answer = Minus(num1, num2);
                break;
            case '*':
                answer = Multiply(num1, num2);
                break;
            case '/':
                if (num2 == 0)
                {
                    Console.WriteLine("Ошибка");
                    break;
                }
                answer = Divide(num1, num2);
                break;
            default:
                Console.WriteLine("Неизвестный оператор");
                break;
        }

        return answer;
    }
}