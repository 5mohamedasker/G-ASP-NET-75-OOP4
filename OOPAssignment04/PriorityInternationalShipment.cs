using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment04
{
    internal class PriorityInternationalShipment : InternationalShipment
    {

        /// <summary>
        /// sealed method: No derived class can override this method again.
        /// </summary>
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report for {TrackingCode}\n" +
                              $"Destination: {DestinationCountry}\n" +
                              $"Customs Fee: {CustomsFee}");
        }
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

    }

}
