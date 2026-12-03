using System;

namespace WhatTheForkMVC.Classes.Maps
{
    public class MapPin
    {
        private int number = 0;
        private String name = "";
        private String cuisine = "";
        private String address = "";
        private String rating = "";
        private double latitude = 0;
        private double longitude = 0;
        private String profileUrl = "";

        public int Number
        {
            get { return number; }
            set { number = value; }
        }

        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        public String Cuisine
        {
            get { return cuisine; }
            set { cuisine = value; }
        }

        public String Address
        {
            get { return address; }
            set { address = value; }
        }

        public String Rating
        {
            get { return rating; }
            set { rating = value; }
        }

        public double Latitude
        {
            get { return latitude; }
            set { latitude = value; }
        }

        public double Longitude
        {
            get { return longitude; }
            set { longitude = value; }
        }

        public String ProfileUrl
        {
            get { return profileUrl; }
            set { profileUrl = value; }
        }
    }
}
