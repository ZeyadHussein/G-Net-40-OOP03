using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_OOP_3
{
    public class Cinema
    {
        public string CinemaName { get; set; }

        private Projector projector = new Projector();
        private Ticket[] tickets = new Ticket[20];

        public Cinema(string name)
        {
            CinemaName = name;
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return;
                }
            }
        }

        public void PrintGroupDiscount(int quantity, decimal pricePerTicket)
        {
            decimal total = quantity * pricePerTicket;
            decimal discount = total * 0.10m;
            decimal finalPrice = total - discount;

            Console.WriteLine($"\nGroup Discount ({quantity} x {pricePerTicket} EGP): {finalPrice} EGP (10% off)");
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========");

            foreach (var ticket in tickets)
            {
                if (ticket != null)
                    Console.WriteLine(ticket);
            }

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");

            // Group Discount Example
            PrintGroupDiscount(5, 100);
        }

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Start();
        }


        public void CloseCinema()
        {
            Console.WriteLine("========== Cinema Closed ==========");
            projector.Stop();
        }
    }
}
