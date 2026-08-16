using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;


        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value == " ")
                    return;
                destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value < 0)
                    return;
                customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {                     
            Console.WriteLine($"\n       International Shipment\n\n" +
                              $"Tracking Code      : {TrackingCode}.\n" +
                              $"Description        : {Description}.\n" +
                              $"Weight             : {Weight}.\n" +
                              $"Delivery Fee       : {DeliveryFee}.\n" +
                              $"Destination        : {Destination.GetFullAddress()}.\n" +
                              $"Destination Country: {destinationCountry}.\n" +
                              $"Customs Fee        : {customsFee}.\n" +
                              $"Estimated Cost     : {EstimatedCost} EGP.\n" +
                              "-----------------------------------------");

        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}\n" +
                            $"Destination: {DestinationCountry}\n" +
                            $"Customs Fee: {CustomsFee}");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * (decimal)0.12;
        }
    }

}
