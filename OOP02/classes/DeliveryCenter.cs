using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02.classes
{
    internal struct DeliveryCenter

    {
        #region Attributes
        private Shipment[] shipments;



        #endregion
        #region Constructor
        public DeliveryCenter(int size) {  
            shipments = new Shipment[size];
            
        }



        #endregion

        #region indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];

                }
                return default;
            }


            set
            {
                if (index >= 0 && index < shipments.Length)
                {

                    shipments[index] = value!;
                }


            }
        }

        public Shipment ?this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {

                    if (shipments[i].TrackingCode == trackingcode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }

        }
        #endregion
        #region methods



        public bool AddShipment(Shipment shipment) {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
                return false;
        
        }   
        #endregion




    }
}
