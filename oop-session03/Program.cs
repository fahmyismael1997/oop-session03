using System.Drawing;
using System.Xml.Linq;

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

            #region Part 02 — Practical
            // a. Create a Driver.
            Driver driver = new Driver();
            driver.FullName = "fahmy";
            driver.DriverID = "29993842";
            driver.PhoneNumber = "1234567890";

            //b.Create a DeliveryCenter.

            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = "Giza Center";
            // c.Assign the Driver to the DeliveryCenter.
            center.Driver= driver;

            // d.Create one StandardShipment.
            StandardShipment standardShipment=new StandardShipment("SH001", "Laptop", 3, 80);


            // e.Create one ExpressShipment.
            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30);

            //  f.Create one InternationalShipment.

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100);

            //  g.Add all shipments to the DeliveryCenter.
            bool add=center.AddShipment(standardShipment);
            PrintStateAddShipment(add);
            add=center.AddShipment(expressShipment);
            PrintStateAddShipment(add);
            add =center.AddShipment(internationalShipment);
            PrintStateAddShipment(add);
            //  h.Print all shipments using PrintAllShipments(). 
            center.PrintAllShipment();

            //  i.Call DeliveryHelper.PrintShipmentDetails() for each shipment.
           
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            //  j.Demonstrate both versions of UpdateWeight().
            Console.WriteLine($"Original Weight : {standardShipment.Weight}");

            standardShipment.UpdateWeight(6);
            Console.WriteLine($"Updated Weight :{standardShipment.Weight}");

            standardShipment.UpdateWeight(standardShipment.Weight,20);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight}");
            Console.WriteLine("==========================================\n\n");
            //  k.Build a Shipment[] holding mixed types and print all of them in a loop.
            Shipment[] shipments =
                {
                new StandardShipment("234","car",3000,343),
                new ExpressShipment("235","tv",8,20,10),
                new InternationalShipment("236","computer",13,30,"USA",12)
                };
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine("================================");
            }
            //  l.Demonstrate the sealed class and sealed method(comments or code). 
            CompletedShipment completedShipment = new CompletedShipment("2321", "boxes", 12, 12);
            Console.WriteLine("completedShipment (sealed class)\n");
            completedShipment.PrintShipment();

            PriorityInternationalShipment priorityInternationalShipment=new PriorityInternationalShipment("234","anything",12,34,"Egypt",23);
            priorityInternationalShipment.GenerateCustomsReport();



            #endregion
        }
        static void PrintStateAddShipment(bool add)
        {
            if (add)
                Console.WriteLine("Added shipment sucssefull");
            else
                Console.WriteLine("Added shipment Faild");
        }
}
}
