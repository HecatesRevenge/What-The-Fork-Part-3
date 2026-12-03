using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text.Json;
using WhatTheForkMVC.Classes.Maps;
using WhatTheForkMVC.Database;

namespace WhatTheForkMVC.Controllers
{
    public class MapController : Controller
    {
        MapHelper objMapHelper = new MapHelper();
        MapDB objMapDB = new MapDB();
        RestaurantDB objRestaurantDB = new RestaurantDB();

        public IActionResult Nearby()
        {
            LoadNearbyForm("", 10, "drive");
            return View("Nearby");
        }

        [HttpPost]
        public IActionResult Nearby(String address, int maxMiles, String mode)
        {
            if (address == null)
            {
                address = "";
            }
            address = address.Trim();
            mode = CheckMode(mode);
            if (maxMiles != 5 && maxMiles != 10 && maxMiles != 25 && maxMiles != 50)
            {
                maxMiles = 10;
            }

            LoadNearbyForm(address, maxMiles, mode);

            if (address == "")
            {
                ViewData["Validation"] = "Please enter an address, city or ZIP code to search from.";
                return View("Nearby");
            }

            if (!objMapHelper.Geoapify.HasKey)
            {
                ViewData["Error"] = "The map service isn't set up yet. Add a Geoapify API key to appsettings.json.";
                return View("Nearby");
            }

            try
            {
                GeoLocation start = objMapHelper.Geoapify.FindAddress(address);
                if (start == null)
                {
                    ViewData["Validation"] = "We couldn't find that address. Try adding a city and state or a ZIP code.";
                    return View("Nearby");
                }

                HttpContext.Session.SetString("MapAddress", address);
                HttpContext.Session.SetString("MapMode", mode);
                ViewData["StartAddress"] = start.FormattedAddress;

                DataTable objResults = FindNearby(start, maxMiles);
                AddTravelTimes(start, objResults, mode);

                if (objResults.Rows.Count == 1)
                {
                    ViewData["ResultCount"] = "1 restaurant within " + maxMiles + " miles";
                }
                else
                {
                    ViewData["ResultCount"] = objResults.Rows.Count + " restaurants within " + maxMiles + " miles";
                }

                List<MapPin> lstPins = new List<MapPin>();
                foreach (DataRow row in objResults.Rows)
                {
                    MapPin pin = new MapPin();
                    pin.Number = Convert.ToInt32(row["Number"]);
                    pin.Name = row["RestaurantName"].ToString();
                    pin.Cuisine = row["CuisineName"].ToString();
                    pin.Address = row["StreetAddress"] + ", " + row["City"] + ", " + row["State"];
                    pin.Rating = "New";
                    if (row["OverallRating"] != DBNull.Value)
                    {
                        pin.Rating = String.Format("{0:0.0}", row["OverallRating"]);
                    }
                    pin.Latitude = Convert.ToDouble(row["Latitude"]);
                    pin.Longitude = Convert.ToDouble(row["Longitude"]);
                    pin.ProfileUrl = Url.Content("~/Restaurant/Profile/" + row["RestaurantID"]);
                    lstPins.Add(pin);
                }

                ViewData["Pins"] = JsonSerializer.Serialize(lstPins);
                ViewData["StartLat"] = start.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                ViewData["StartLon"] = start.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
                ViewData["MapKey"] = objMapHelper.Geoapify.ApiKey;

                return View("Nearby", objResults);
            }
            catch (Exception ex)
            {
                ViewData["Error"] = "We couldn't search near that address right now. Please try again later.";
            }

            return View("Nearby");
        }

        private DataTable FindNearby(GeoLocation start, int maxMiles)
        {
            DataSet dsAll = objMapDB.GetAllLocations();
            DataTable objAll = dsAll.Tables[0];
            objAll.Columns.Add("StraightMiles", typeof(double));

            foreach (DataRow row in objAll.Rows)
            {
                GeoLocation place = objMapHelper.GetRestaurantLocation(row);
                if (place == null)
                {
                    row["StraightMiles"] = 99999;
                }
                else
                {
                    row["Latitude"] = Convert.ToDecimal(place.Latitude);
                    row["Longitude"] = Convert.ToDecimal(place.Longitude);
                    row["StraightMiles"] = objMapHelper.Geoapify.GetStraightMiles(start, place);
                }
            }

            DataView objView = new DataView(objAll);
            objView.RowFilter = "StraightMiles <= " + maxMiles;
            objView.Sort = "StraightMiles ASC";
            DataTable objNearby = objView.ToTable();

            while (objNearby.Rows.Count > 10)
            {
                objNearby.Rows.RemoveAt(objNearby.Rows.Count - 1);
            }

            objNearby.Columns.Add("Number", typeof(int));
            objNearby.Columns.Add("PriceLevel", typeof(String));
            objNearby.Columns.Add("TravelMiles", typeof(String));
            objNearby.Columns.Add("TravelTime", typeof(String));

            int number = 1;
            foreach (DataRow row in objNearby.Rows)
            {
                row["Number"] = number;
                row["PriceLevel"] = RestaurantDB.GetDollarSigns(Convert.ToDouble(row["PriceRange"]));
                row["TravelMiles"] = "-";
                row["TravelTime"] = "-";
                number++;
            }
            return objNearby;
        }

        private void AddTravelTimes(GeoLocation start, DataTable objNearby, String mode)
        {
            List<GeoLocation> lstPlaces = new List<GeoLocation>();
            foreach (DataRow row in objNearby.Rows)
            {
                lstPlaces.Add(new GeoLocation(Convert.ToDouble(row["Latitude"]), Convert.ToDouble(row["Longitude"]), ""));
            }

            List<TravelInfo> lstTravel = objMapHelper.Geoapify.GetTravelTimes(start, lstPlaces, mode);

            for (int i = 0; i < objNearby.Rows.Count; i++)
            {
                if (lstTravel[i].HasRoute)
                {
                    objNearby.Rows[i]["TravelMiles"] = lstTravel[i].Miles + " mi";
                    objNearby.Rows[i]["TravelTime"] = lstTravel[i].Minutes + " min";
                }
            }
        }

        private void LoadNearbyForm(String address, int maxMiles, String mode)
        {
            ViewData["Address"] = address;
            ViewData["MaxMiles"] = maxMiles;
            ViewData["Mode"] = mode;

            if (address == "" && HttpContext.Session.GetString("MapAddress") != null)
            {
                ViewData["Address"] = HttpContext.Session.GetString("MapAddress");
            }
        }

        private String CheckMode(String mode)
        {
            if (mode == "walk" || mode == "bicycle")
            {
                return mode;
            }
            return "drive";
        }
    }
}
