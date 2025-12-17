using CalculatorSpace;
using Microsoft.AspNetCore.Mvc;
using Zadanie2;

namespace Zadanie3;
// создание контроллера
[ApiController]
[Route("calculations")]
[Produces("application/json")] // возвращает тип данных
public class CalculationsController : ControllerBase // : наследование
{
    Calculator _calculator = new Calculator();
    Menu _menu = new Menu();
// описание эндпоинта
    [HttpPost("calculate")] // адрес
    public async Task<int> Calculate( // данные от пользователя
        [FromQuery] int num1, // Query - то, что ожидается от пользователя (в ссылке после ? ааа=ааа)
        [FromQuery] int num2,
        [FromQuery] char operand)
    {
        int answer = _calculator.Calculate(num1, num2, operand);
        
        CalculationDb calculation = new CalculationDb()
        {
            Num1 = num1,
            Num2 = num2,
            Answer = answer,
            Operand = operand
        };
        await _menu.AddCalculation(calculation);
        
        return answer;
    }
    // HttpGet - обозначение действия эндпоинта (получение всего списка)
    [HttpGet("list")]
    public async Task<List<CalculationDb>> GetList()
    {
        return await _menu.AllList();
    }
    // получение одного значения из списка
    [HttpGet("list/element")]
    public async Task<CalculationDb> GetListElement([FromQuery] int calculationNumber)
    {
        return await _menu.GetCalculation(calculationNumber);
    }
}