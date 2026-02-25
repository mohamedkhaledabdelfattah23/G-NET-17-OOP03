using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments_03.BookingTicket.Inheritance
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }

        public decimal ServiceFee { get; } = 50;
        public VIPTicket(string movieName , decimal price , bool louAccs) : base(movieName , price + 50)
        {
              
            LoungeAccess = louAccs;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Lounge : {(LoungeAccess ? "Yes" : "No")} | Service Fee : {ServiceFee}EGP";
        }


       
    }
}
