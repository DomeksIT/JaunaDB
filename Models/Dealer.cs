using System.Collections.Generic;

namespace CarConsoleApp.Models;

public class Dealer
{
    public int DealerId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }

    public List<Car> Cars { get; set; }
}
