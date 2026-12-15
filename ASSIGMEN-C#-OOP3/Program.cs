namespace ASSIGMEN_C__OOP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region             Q1
            //a) What is the difference between Method Overloading and Method Overriding?

            //            Method Overloading:
            //-Having multiple methods with the same name but different parameters in the same class.
            //- It can have different numbers or types of parameters.

            //Method Overriding:
            //- Redefining a parent class method in a child class using the same name and parameters.
            //- It is used to provide a different implementation.

            // b) What is the difference between Static Binding and Dynamic Binding?

            // Static Binding:
            //-The method call is decided at compile time.
            //-Usually happens with method overloading and static methods.

            //Dynamic Binding:
            //-The method call is decided at runtime.
            //- Happens with method overriding using virtual and override methods.
            #endregion


            #region Q2
            //Q2: Sealed Classes and Methods

            //a) What is the purpose of the sealed keyword when applied to a class?

            //- The sealed keyword prevents a class from being inherited by another class.
            //- It means no child classes can be created from it.

            //b) What is the difference between a sealed class and a sealed method?

            //- Sealed Class: Prevents other classes from inheriting from it.
            //- Sealed Method: Prevents child classes from overriding that method again.

            //c) Can a sealed method be overridden? Why?

            //-No, a sealed method cannot be overridden again because it prevents further overriding in child classes.
            //- In C#, a sealed method must be an overridden method using sealed override.

            #endregion
        }
    }
}
