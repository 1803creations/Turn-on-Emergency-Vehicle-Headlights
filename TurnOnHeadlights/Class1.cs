using GTA;
using GTA.Native;
using GTA.Math;
using System;

public class EmergencyHeadlights : Script
{
    public EmergencyHeadlights()
    {
        Tick += OnTick;
        Interval = 500; // Run every 0.5 seconds
    }

    private void OnTick(object sender, EventArgs e)
    {
        try
        {
            Ped player = Game.Player.Character;
            Vehicle playerVeh = player.IsInVehicle() ? player.CurrentVehicle : null;

            foreach (Vehicle veh in World.GetAllVehicles())
            {
                if (veh == null || !veh.Exists())
                    continue;

                // Only emergency vehicles
                if (veh.ClassType != VehicleClass.Emergency)
                    continue;

                // Allow HUMAN PLAYER to control their own headlights
               // if (playerVeh != null && veh == playerVeh)
              //      continue;

                // Only if there is a driver inside (AI)
                if (veh.Driver != null && veh.Driver.Exists())
                {
                    // Force headlights ON for AI emergency vehicles
                    Function.Call(Hash.SET_VEHICLE_LIGHTS, veh.Handle, 2); // 2 = On
                    Function.Call(Hash.SET_VEHICLE_FULLBEAM, veh.Handle, true);

                    // Ensure engine is running
                    if (!veh.IsEngineRunning)
                        veh.IsEngineRunning = true;
                }
            }
        }
        catch (Exception)
        {
            // Ignore errors silently
        }
    }
}
