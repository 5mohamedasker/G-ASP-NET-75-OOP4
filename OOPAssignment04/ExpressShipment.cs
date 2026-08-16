using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value < 0)
                    return;
                extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"\n        Express Shipment\n\n" +
                              $"Tracking Code     : {TrackingCode}.\n" +
                              $"Description       : {Description}.\n" +
                              $"Weight            : {Weight}.\n" +
                              $"Delivery Fee      : {DeliveryFee}.\n" +
                              $"Destination       : {Destination.GetFullAddress()}.\n" +
                              $"Extra Fee         : {ExtraFee}.\n" +
                              $"Estimated Cost    : {EstimatedCost} EGP.\n" +
                              "-----------------------------------------");

        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * (decimal)0.08;
        }
    }

}
