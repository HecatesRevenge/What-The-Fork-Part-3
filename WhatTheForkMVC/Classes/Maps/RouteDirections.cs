using System;
using System.Collections.Generic;

namespace WhatTheForkMVC.Classes.Maps
{
    public class RouteDirections
    {
        private double miles = 0;
        private double minutes = 0;
        private List<String> steps = new List<String>();

        public double Miles
        {
            get { return miles; }
            set { miles = value; }
        }

        public double Minutes
        {
            get { return minutes; }
            set { minutes = value; }
        }

        public List<String> Steps
        {
            get { return steps; }
            set { steps = value; }
        }
    }
}
