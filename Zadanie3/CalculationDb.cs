namespace Zadanie2;

public class CalculationDb
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public decimal Num1 { get; set; }
    public decimal Num2 { get; set; }
    public char Operand { get; set; }
    public decimal Answer { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public override string ToString()
    {
        return
            $"{Num1} {Operand} {Num2} = {Answer}";
    }
}