namespace Zadanie2;

public class Menu
{
    private Database _database;

    public Menu()
    {
        _database = new Database();
    }


    public async Task AddCalculation(CalculationDb calculation)
    {
        await _database.WriteCalculation(calculation);
    }
// возвращение вычислений из базы данных
    public async Task<List<CalculationDb>> AllList()
    {
        return await _database.GetAllCalculations();
    }
// возвращение вычисления под номером от пользователя
    public async Task<CalculationDb> GetCalculation(int calculationNumber)
    {
        var list = await _database.GetAllCalculations();
        return list[calculationNumber - 1];
    }
}