using System.Net.Sockets;

namespace Assigment_OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1: Theoretical Questions
            #region Question 1
            /*
            Q1 : Identify the type of relationship in each scenario below
            (Inheritance, Association, Aggregation, Composition, or Dependency):
            
            a) A University has Departments. If the university is closed, the departments no longer exist.
            b) A Driver uses a Car. The driver does not own the car.
            c) A Dog is an Animal.
            d) A Team has Players. If the team is deleted, the players still exist.
            e) A method receives a Logger as a parameter and calls it inside the method only.
            */

            /*
            Answer:

            a) Composition: Departments cannot exist without the University
            b) Association: Driver uses Car but does not own it
            c) Inheritance: Dog IS-A Animal
            d) Aggregation: Players can exist independently of the Team
            e) Dependency: (Logger is used temporarily inside the method
            */
            #endregion

            #region Question 2
            /*
            Q2 : Answer the following questions about access modifiers and sealed:

            a) A parent class has a protected field. Can a child class in a different assembly access it?
               What about through an object instance from outside?

            b) What is the difference between protected internal and private protected?

            c) What does the sealed keyword do when applied to a class?
               What about when applied to a method?

            d) Can you create an object from a sealed class using new? Why or why not?
            */

            /*
            Answer:

            a) Yes, a child class in a different assembly can access it ONLY through inheritance.
               No, it cannot be accessed through an object instance from outside the class.

            b) protected internal: Accessible from same assembly OR derived classes in other assemblies.
               private protected: Accessible only within the same assembly AND derived classes.

            c) sealed class:Prevents inheritance (no class can inherit from it).
               sealed method:Prevents overriding in derived classes.

            d) Yes, you can create an object from a sealed class using new.
               Sealed only prevents inheritance, not object creation.
            */
            #endregion


            #endregion

            #region Part02 : Practical (Extending the Movie Ticket Booking System)
            /*
            Part 02 : Practical (Extending the Movie Ticket Booking System)
            */

            Cinema cinema = new Cinema("VOX Cinema");
            cinema.OpenCinema();

            Ticket standard = new StandardTicket("Avengers", 150, "A5");
            Ticket vip = new VIPTicket("Oppenheimer", 300, true);
            Ticket imax = new IMAXTicket("Avatar 2", 200, true);

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);

            cinema.PrintAllTickets();

            cinema.CloseCinema();
            #endregion
        }
    }
}
