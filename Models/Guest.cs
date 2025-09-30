using System;
using System.Collections.Generic;

namespace HotelWebApi.Models;

public partial class Guest
{
    public int GuestId { get; set; }

    public string? GuestName { get; set; }

    public int? RoomNo { get; set; }

    public int? PricePerNight { get; set; }

    public DateTime? CheckInDate { get; set; }

    public DateTime? CheckOutDate { get; set; }

    public int? BookingId { get; set; }
}
