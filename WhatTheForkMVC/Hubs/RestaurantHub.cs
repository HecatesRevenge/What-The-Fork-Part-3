using Microsoft.AspNetCore.SignalR;
namespace WhatTheForkMVC.Hubs
{
    public class RestaurantHub:Hub
    {
        public static String GroupName(int restaurantId)
        {
            return $"restaurant-{restaurantId}";
        }

        public static String UserGroupName(int userID)
        {
            return "user-" + userID;
        }

        public static String ReservationGroupName(int reservationID)
        {
            return "reservation-" + reservationID;
        }
    }
}
