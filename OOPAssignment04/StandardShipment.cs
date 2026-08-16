using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment04
{
    internal class StandardShipment : Shipment,ITrackable, IInsurable
    {


        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"\n         Standerd Shipment\n\n" +
                              $"Tracking Code     : {TrackingCode}.\n" +
                              $"Description       : {Description}.\n" +
                              $"Weight            : {Weight}.\n" +
                              $"Delivery Fee      : {DeliveryFee}.\n" +
                              $"Destination       : {Destination.GetFullAddress()}.\n" +
                              $"Estimated Cost    : {EstimatedCost} EGP.\n" +
                              "-----------------------------------------");

        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * (decimal) 0.05;
        }
    }

}
