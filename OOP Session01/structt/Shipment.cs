using OOP_Session01.i;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01.structt
{
}

internal struct Shipment
{

    private string TrackingCodeField;
    private string DescriptionField;
    private double WeightField;
    private double DeliveryFeeField;

    public string TrackingCode
    {
        get { return TrackingCodeField; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                TrackingCodeField = value;
        }
    }

    public string Description
    {
        get { return DescriptionField; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                DescriptionField = value;
        }
    }

    public double Weight
    {
        get { return WeightField; }
        set
        {
            if (value > 0)
                WeightField = value;
        }
    }

    public double DeliveryFee
    {
        get { return DeliveryFeeField; }
        private set
        {
            if (value > 0)
                DeliveryFeeField = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public double EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    public Shipment(string trackingCode, string description,
        double weight, double deliveryFee, DeliveryAddress destination)
    {
        TrackingCodeField = "";
        DescriptionField = "";
        WeightField = 0;
        DeliveryFeeField = 0;
        Destination = destination;

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;

    }

}  