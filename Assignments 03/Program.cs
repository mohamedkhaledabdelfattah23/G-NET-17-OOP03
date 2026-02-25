using Assignments_03.BookingTicket;
using Assignments_03.BookingTicket.Inheritance;
using System.Security.AccessControl;

namespace Assignments_03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01
            //Question 01


            //    a) Composition

            //    b) Association

            //    c) Inheritance

            //    d) Aggregation

            //    e) Dependency 
            #endregion


            #region Question 02
            //Question 02




            //        a)

            //        Yes, a child class in a different assembly can access a protected member if it inherits from the parent.

            //        It cannot be accessed from outside the class via an object instance.


            //        b)

            //        protected internal → Accessible within the same assembly or via inheritance.


            //        private protected → Accessible only within the same assembly and via inheritance.


            //        c)

            //        sealed class → Cannot be inherited from.

            //        sealed method → ​​Cannot be overridden in a child class.


            //        d)

            //        Yes, an object can be created from a sealed class using `new`.

            //        However, it cannot inherit from a sealed class. 
            #endregion


            Cinema c1 = new Cinema("City Cinema");
            c1.OpenCinema();



            Ticket t1 = new StandardTicket("Inception", 120, "A-5");

            Ticket t2 = new VIPTicket("Avengers", 200, true);

            Ticket t3 = new IMAXTicket("Dune", 180, false);




            c1.AddTicket(t1);

            c1.AddTicket(t2);
            
            c1.AddTicket(t3);

            c1.PrintAllTickets();

            c1.CloseCinema();







        }
    }
}
