using System;
using System.Collections.Generic;
using System.Text;

namespace o10
{
    public class Car
    {
        public string Model { get; set; }
        public int Speed { get; set; }

        public Car(string model)
        {
            Model = model;
            Speed = 0;
        }
    }
}
