using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    public class Car : Icar
    {
        private string name_car;
        public string Name_Car
        {
            get
            {
                return name_car;
            }
            set
            {
                if (value == "")
                {
                    name_car = "bennana";
                }
                else
                {
                    name_car = value;
                }
            }
        }

        public Car(string name_Car)
        {
            Name_Car = name_Car;

        }
        public void Drive()
        {
            Console.WriteLine($"{Name_Car} Is Driving....");
        }
        
        public void Stop()
        {
            Console.WriteLine($"{Name_Car} Is Stop ! ");
        }


    }
}
