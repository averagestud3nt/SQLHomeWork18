using System;
using System.Collections.Generic;
using System.Text;

namespace SQLConsoleApp2;

class TemperatureTracker
{
    public delegate bool ResetHandler();
    public event ResetHandler Notify;

    public Room room { get; set; }

    public void NotifyTemperatureChange()
    {
        for (int i = 0; i < 50; i++)
        {
            Thread.Sleep(Random.Shared.Next(200, 1000));
            Console.WriteLine("temperature of {0}: {1}", room.name, room.temperature = Random.Shared.Next(18, 28));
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

        List<TemperatureTracker> temperatureTrackers = new List<TemperatureTracker>
        {
            new TemperatureTracker{room = rooms[0]},
            new TemperatureTracker{room = rooms[1]},
            new TemperatureTracker{room = rooms[2]},
            new TemperatureTracker{room = rooms[3]},
        };

        temperatureTrackers.ForEach(e => e.Notify += () => false);

        Thread[] threads = new Thread[4];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(temperatureTrackers[i].NotifyTemperatureChange);
        }

        Array.ForEach(threads, e=>e.Start());

        Thread.Sleep(5000);

        temperatureTrackers.ForEach(e => e.Notify += () => true);
        Console.ReadLine();
    }
}
