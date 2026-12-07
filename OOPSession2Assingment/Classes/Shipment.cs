using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession2Assingment.Classes
{
    internal class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination{ get; set; }

        public virtual decimal EstimatedCost { 
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee =newFee>0 ? newFee:DeliveryFee;

        }
        public void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode}, {Description}, {Weight}");
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();


        }
        public Shipment()
        {
            TrackingCode = "";
            Description = "";
            Weight= 0;
            DeliveryFee = 0;
            Destination = new DeliveryAddress();
        }



    }
}
