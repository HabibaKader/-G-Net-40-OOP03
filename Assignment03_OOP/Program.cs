using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01: Question01

            // a) Composition
            // because there is strong ownership and lifetime dependency, if whole do not exist part do not exist

            // b) Association
            // because it just uses another class but does not own it, both can exist independently

            // c) Inheritance
            // because it is a "is-a" relationship

            // d) Aggregation
            // because weak ownership and player can exist independently of team

            // e) Dependency
            // because it is used temporarily and does not have a strong relationship


            #endregion

            #region Part01: Question02

            // a) yes if it inherits from the parent class as protected allows access to same class and derived classes
            // no protected members cannot be accessed from outside the class hierarchy

            // b) protected internal: same assembly or derived classes
            //    private protected: same assembly and derived classes only

            // c) when applied to a class: prevents inheritance
            //    when applied to a method: prevents overriding in derived classes but allows inheritance

            // d) yes I can, as sealed classes cannot be inherited but can be instantiated

            #endregion
        }
    }
}
