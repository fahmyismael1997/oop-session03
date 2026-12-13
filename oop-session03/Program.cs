namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Question 1
            /* Q1 Overloading, Overriding, and Binding
            a)  What is the difference between Method Overloading and Method Overriding?

             //overLoading is a same name method but the parameters is differant [number of parameter,type of parameter]

             //overriding is a same method same signature but the implemntation is different with the classes with inhertance 

            b)  What is the difference between Static Binding and Dynamic Binding?

             //static binding is happend at compiler time by compiler it knows what is implement at compiler time ,happend with overLoading,static method and method hiding 

             //Dynamic Binding is happend at run time by clr ,it waits what is object need call method, happend with override , abstract method and interface method  
            
             */
            #endregion

            #region Question 2
            /* Q2  Sealed Classes and Methods 
               a)  What is the purpose of the sealed keyword when applied to a class? 
                
               //this class can not Inheretce its

               b)  What is the difference between a sealed class and a sealed method?
                
                // sealed class : can not can not any anthor class make a inherets from that
                // sealed method :any child from the class have sealed method cant make a override to this method just implement a last override
            
               c)  Can a sealed method be overridden? Why?

                 // yes , but with new but this is a different method have a same name not override

             */


            #endregion
            #endregion
        }
    }
}
