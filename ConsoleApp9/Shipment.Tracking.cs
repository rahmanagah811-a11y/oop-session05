using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp9
{
    namespace SmartDeliverySystem
    {
        // Q9
        public abstract partial class Shipment : ITrackable
        {
            private string _trackingStatus = "Ready";

            public string TrackingStatus
            {
                get { return _trackingStatus; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingStatus = value;
                }
            }

            protected void SetInitialTrackingStatus(string status)
            {
                TrackingStatus = status;
            }

            public string GetTrackingStatus()
            {
                if (string.Equals(TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase))
                    return $"Shipment {TrackingCode} has been Delivered.";

                return $"Shipment {TrackingCode} is {TrackingStatus}.";
            }

            // Q10
            partial void OnTrackingStatusChanged(string newStatus);

            public void UpdateTrackingStatus(string newStatus)
            {
                if (string.IsNullOrWhiteSpace(newStatus))
                    return;

                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }
    }
}
