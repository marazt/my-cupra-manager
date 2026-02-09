namespace Management.Dtos;

public class TripPriceDto
{
    public string TripId { get; set; }

    public List<double> TravellerFuelPrices { get; set; }
}
