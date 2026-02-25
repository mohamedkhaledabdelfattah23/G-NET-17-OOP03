using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments_03.BookingTicket.Inheritance
{
    internal class StandardTicket : Ticket

    {
        public string seatNumber {  get; set; }
        public StandardTicket( string movieName , decimal price , string seat) : base (movieName,price)
        {
            seatNumber = seat;
            
        }
        public override string ToString()
        {
            return base.ToString() + $"| seat : {seatNumber}";
        }


    }
}
