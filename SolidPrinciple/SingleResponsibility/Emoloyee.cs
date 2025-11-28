namespace SolidPrinciple.SingleResponsibility;

public class Emoloyee
{
    public int Id { get; set; } 
    public string Name { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public double Salary { get; set; } 
    public double Sale { get; set; }

    //public double CalculateBonus()
    //{
    //    if (Designation == "Manager")
    //    {
    //        return Salary * 0.1;
    //    }
    //    else if (Designation == "Sales")
    //    {
    //        return Sale * 0.05;
    //    }
    //    else
    //    {
    //        return 0;
    //    }
    //} write it in separate class
    public string DoTask()
    {
        if (Designation == "Manager")
        {
            return "Managing team and projects.";
        }
        else if (Designation == "Sales")
        {
            return "Selling products and services.";
        }
        else
        {
            return "Performing general tasks.";
        }
    }
}
/*
this class have some Properties and Methods to calculate bonus and do task based on designation.
but according to solid principle this class is violating the single responsibility principle because it has more than one reason to change.
SRP states that One class should have only one one thing so here CalculateBonus is not a job of employee calss 
CalculateBonus by Account department so Account class is responsible to calculate Bonus.
so we need to create the seprate class for CalculateBonus.
*/