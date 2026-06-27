using System;
using System.Collections.Generic;
using System.Text;

namespace SQLConsoleApp2;

class TemperatureTracker
{
    public delegate bool ResetHandler();
    public event ResetHandler Notify;

    public List<Room> rooms { get; set; } = new();

    public void NotifyTemperatureChange()
    {
        for (int i = 0; i < 50; i++)
        {
            Thread.Sleep(Random.Shared.Next(200, 1000));
            Room ChosenRoom = rooms[Random.Shared.Next(0, rooms.Count)];
            Console.WriteLine("temperature of {0}: {1}",ChosenRoom.name,ChosenRoom.temperature = Random.Shared.Next(18, 28));
            if (Notify.Invoke()) break;
        }
    }
}

public class Room
{
    public string name { get; set; }
    public int temperature { get; set; }
}
class Program
{
    static void Main()
    {
        List<Room> rooms = new List<Room>
        {
            new Room{name = "Kitchen", temperature = 0},
            new Room{name = "Bedroom", temperature = 0},
            new Room{name = "Bathroom", temperature = 0},
            new Room{name = "Hallway", temperature = 0},
        };

        TemperatureTracker trackers = new TemperatureTracker();
        trackers.Notify += () => false;
        trackers.rooms.AddRange(rooms);
        Thread thread = new Thread(trackers.NotifyTemperatureChange);
        thread.Start();
        Thread.Sleep(5000);

        trackers.Notify += () => true;
        Console.ReadLine();
    }
}
