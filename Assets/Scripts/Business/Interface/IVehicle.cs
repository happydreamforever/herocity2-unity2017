using System;

public interface IVehicle
{
    //VehicleModel.VehicleInfo CurrentVehicle();

    bool OnVehicle { get; set; }

    int VehicleId { get; set; }

    int VehicleResId { get; set; }
}

