using SolidPrinciple.SingleResponsibility;

namespace SolidPrinciple.OCP;

public class Manager : CalculateBonus
{
    public override double CalculateBonuses(Emoloyee employee)
    {
        return employee.Salary * 0.1;
    }
}
    /* so in this calss we done OCP by inheritance and use polymorphism 
    we can achive OCP by interface also.
    we can create an interface ICalculateBonus with method CalculateBonuses then implement this interface in different classes for different employee types.
     */