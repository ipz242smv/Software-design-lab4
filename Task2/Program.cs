using System;
using System.Collections.Generic;

namespace Task2
{
    // Посередник
    public class CommandCentre
    {
        private List<Runway> _runways = new List<Runway>();
        private List<Aircraft> _aircrafts = new List<Aircraft>();

        public void RegisterRunway(Runway runway)
        {
            _runways.Add(runway);
            runway.SetMediator(this);
        }

        public void RegisterAircraft(Aircraft aircraft)
        {
            _aircrafts.Add(aircraft);
            aircraft.SetMediator(this);
        }

        public bool RequestLanding(Aircraft aircraft, Runway runway)
        {
            Console.WriteLine($"Aircraft {aircraft.Name} is landing.");
            Console.WriteLine("Checking runway.");

            if (runway.IsBusyWithAircraft == null)
            {
                Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
                runway.Occupy(aircraft);
                runway.HighLightRed();
                aircraft.AssignRunway(runway);
                return true;
            }
            else
            {
                Console.WriteLine($"Could not land, the runway is busy.");
                return false;
            }
        }

        public void RequestTakeoff(Aircraft aircraft, Runway runway)
        {
            Console.WriteLine($"Aircraft {aircraft.Name} is taking off.");
            runway.Free();
            aircraft.ClearRunway();
            runway.HighLightGreen();
            Console.WriteLine($"Aircraft {aircraft.Name} has took off.");
        }
    }

    // Літак
    public class Aircraft
    {
        public string Name { get; private set; }
        public Runway? CurrentRunway { get; private set; }
        public bool IsTakingOff { get; set; }
        private CommandCentre _mediator;

        public Aircraft(string name, int size)
        {
            this.Name = name;
        }

        public void SetMediator(CommandCentre mediator)
        {
            _mediator = mediator;
        }

        public void Land(Runway runway)
        {
            _mediator.RequestLanding(this, runway);
        }

        public void TakeOff(Runway runway)
        {
            _mediator.RequestTakeoff(this, runway);
        }

        public void AssignRunway(Runway runway)
        {
            CurrentRunway = runway;
        }

        public void ClearRunway()
        {
            CurrentRunway = null;
        }
    }

    // Злітно-посадкова смуга
    public class Runway
    {
        public readonly Guid Id = Guid.NewGuid();
        public Aircraft? IsBusyWithAircraft { get; private set; }
        private CommandCentre _mediator;

        public void SetMediator(CommandCentre mediator)
        {
            _mediator = mediator;
        }

        public bool CheckIsActive()
        {
            bool result = false;
            if (this.IsBusyWithAircraft != null)
            {
                result = this.IsBusyWithAircraft.IsTakingOff;
            }
            return result;
        }

        public void Occupy(Aircraft aircraft)
        {
            IsBusyWithAircraft = aircraft;
        }

        public void Free()
        {
            IsBusyWithAircraft = null;
        }

        public void HighLightRed()
        {
            Console.WriteLine($"Runway {this.Id} is busy!");
        }

        public void HighLightGreen()
        {
            Console.WriteLine($"Runway {this.Id} is free!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Завдання 2: Посередник (Авіадиспетчер) ===\n");

            Runway runway1 = new Runway();
            Runway runway2 = new Runway();

            Aircraft aircraft1 = new Aircraft("Boeing 747", 100);
            Aircraft aircraft2 = new Aircraft("Airbus A320", 80);
            Aircraft aircraft3 = new Aircraft("Embraer E195", 60);

            CommandCentre commandCentre = new CommandCentre();
            commandCentre.RegisterRunway(runway1);
            commandCentre.RegisterRunway(runway2);
            commandCentre.RegisterAircraft(aircraft1);
            commandCentre.RegisterAircraft(aircraft2);
            commandCentre.RegisterAircraft(aircraft3);

            Console.WriteLine("Спроба посадки на вільну смугу");
            aircraft1.Land(runway1);
            Console.WriteLine();

            Console.WriteLine("Спроба посадки на зайняту смугу");
            aircraft2.Land(runway1);
            Console.WriteLine();

            Console.WriteLine("Спроба посадки на іншу вільну смугу");
            aircraft2.Land(runway2);
            Console.WriteLine();

            Console.WriteLine("Зліт літака");
            aircraft1.TakeOff(runway1);
            Console.WriteLine();

            Console.WriteLine("Тепер смуга 1 вільна, спроба посадки");
            aircraft3.Land(runway1);

            Console.ReadLine();
        }
    }
}