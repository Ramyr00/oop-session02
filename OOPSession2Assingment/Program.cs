using OOPSession2Assingment.Classes;

namespace OOPSession2Assingment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            //a) class is a reference type and struct is a value type
            //classes support inheritance, while structs don't support inheritance


            //b) because classes support inheritance which makes it easier to create
            // objects that share the same properties and methods, and because they are referenace 
            //types which means we can work on the same objects from any part of the 
            //program rather than copies of it

            #endregion

            #region Question 2

            //a) the parent class is Shipment

            //b) the child class is Express Shipment

            //c) expressShipment inherits trackingCode from shipment

            //d) it makes it more reusable and easier to maintain

            #endregion

            // practical

            #region Question 3

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.Write("enter the Delivery Center name : ");
            deliveryCenter.CenterName = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine("standard shipment :-");
            
            Console.WriteLine();

            Console.WriteLine("enter shipment data ");

            Console.Write("tracking number : ");
            string tracking1 = Console.ReadLine();

            Console.Write("description : ");
            string description1 = Console.ReadLine();

            Console.Write("weight : ");
            decimal weight1 = decimal.Parse(Console.ReadLine());

            Console.Write("delivery fee : ");
            decimal fee1 = decimal.Parse(Console.ReadLine());

            StandardShipment standardShipment = new StandardShipment(tracking1, weight1, fee1,description1);

            Console.WriteLine("estimated cost : "+standardShipment.EstimatedCost);

            //-------------------- express shipment---------------------------

            Console.WriteLine();

            Console.WriteLine("express shipment :-");

            Console.WriteLine();

            Console.WriteLine("enter shipment data ");

            Console.Write("tracking number : ");
            string tracking2 = Console.ReadLine();

            Console.Write("description : ");
            string description2 = Console.ReadLine();

            Console.Write("weight : ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.Write("delivery fee : ");
            decimal fee2 = decimal.Parse(Console.ReadLine());

            Console.Write("extra fees : ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            ExpressShipment expressShipment = new ExpressShipment(tracking2, description2, weight2, fee2, null, extraFee);
            Console.WriteLine("estimated cost : " + expressShipment.EstimatedCost);


            //---------------------- international shipment -------------------------------------

            Console.WriteLine();

            Console.WriteLine("international shipment :-");

            Console.WriteLine();

            Console.WriteLine("enter shipment data ");

            Console.Write("tracking number : ");
            string tracking3 = Console.ReadLine();

            Console.Write("description : ");
            string description3 = Console.ReadLine();

            Console.Write("weight : ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.Write("delivery fee : ");
            decimal fee3 = decimal.Parse(Console.ReadLine());

            Console.Write("destination country : ");
            string destinationCountry = Console.ReadLine();

            Console.Write("customs fee: ");
            decimal customs = decimal.Parse(Console.ReadLine()); 

            InternationalShipment internationalShipment= new InternationalShipment(tracking3, description3, weight3, fee3, null, customs, destinationCountry);
            Console.WriteLine("estimated cost : " + internationalShipment.EstimatedCost);


            //-----------------------------------------------adding shipments -----------------
            Console.WriteLine();
            Console.WriteLine();

            deliveryCenter.AddShipment(internationalShipment);
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);

            deliveryCenter.PrintAllShipments();
            Console.WriteLine();
            Console.WriteLine(deliveryCenter[standardShipment.TrackingCode]); ;
            Console.WriteLine();
            deliveryCenter.RemoveShipment(expressShipment.TrackingCode);
            Console.WriteLine();
            deliveryCenter.PrintAllShipments();

            #endregion
        }
    }
}
