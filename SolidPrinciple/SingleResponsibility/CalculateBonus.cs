namespace SolidPrinciple.SingleResponsibility;

public class CalculateBonus
{
    public virtual double CalculateBonuses(Emoloyee employee)
    {
        if (employee.Designation == "Manager")
        {
            return employee.Salary * 0.1;
        }
        else if (employee.Designation == "Sales")
        {
            return employee.Sale * 0.05;
        }
        else
        {
            return 0;
        }
    }
}
/*in this class SRP is done 
So the 2nd Solid Principle is Open Closed Principle(OCP) which states that
"Software entities (classes, modules, functions, etc.) should be open for extension but closed for modification."
 _____So I have a cese_________
this class calculates bonus based on employee designation.
if another type of employee is added then *obivously* we need to modify this class to add the bonus calculation for New EMployee.
So the main case is this 
********what happen if we change this function*********
if we change this function then it will affect all the classes Or {function} that are using this class.
mean ju class CalculateBonus use kar rhi hai wo sab change ho jayege.so it create a bugs {agar ye function 100 of places man use hu rh hu ga tu is ka asar sab pe pary ga }
tu in jessi problem ko solve krny k liye hum OCP use krty hain.
class ,fuction and module ko ham extend kar den but in ko modify na krain.
aik aur simple line ye hy k chalty hwy kaam ko nhi c6erna chahiye.
------------------------
how to implement OCP?
Ocp ko implement krny k liye hum polymorphism ka use krty hain.
OCp ko implement krny k liye hum aik base class ya interface banaty hain jisme aik method define krty hain jese k CalculateBonus.
OCp ko implement karny k lie hum Inheritance ka use krty hain.
tu filhal ju upper wala case hy is ko handle karny liye man inheritance ka use kar rha hon.
Steps To Implement OCP:
1.isi class as a base class use kren gy jisme CalculateBonuses method define hy.
2. is method pe polymorphism apply kren gy.mean is methos {CalculateBonuses()} ko virtual banayen gy.
   taky is ko derived class man override kr skyn aur aik is ka behavoure change kar saky.

*/