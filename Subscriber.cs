public enum SubscriptionStatus { Trial, Basic, Pro, Student }

public class Subscriber
{
  private string _id;
  private string _region;
  private SubscriptionStatus _status;
  private int _tunereMonth;
  private int _devices;
  private double _basePrice;

  public string Id { get => _id; private set => _id = value; }
  public string Region { get => _region; private set => _region = value; }
  public SubscriptionStatus Status { get => _status; private set => _status = value; }
  public int TunereMonth { get => _tunereMonth; private set => _tunereMonth = value; }
  public int Devices { get => _devices; private set => _devices = value; }
  public double BasePrice { get => _basePrice; private set => _basePrice = value; }

  public Subscriber(string id, string region, SubscriptionStatus status, int tunereMonth, int devices, double basePrice)
  {
    Id = !string.IsNullOrWhiteSpace(id) ? id : throw new Exception("Id is null or whitespace");
    Region = !string.IsNullOrWhiteSpace(region) ? region : throw new Exception("Region is null or whitespace");
    // Status = !string.IsNullOrWhiteSpace(status) ? status : throw new Exception("Status is null or whitespace");
    Status = status;
    TunereMonth = tunereMonth >= 0 ? tunereMonth : throw new Exception("TunereMonth must be at least 0");
    Devices = devices >= 0 ? devices : throw new Exception("There must be at least 0 devices");
    BasePrice = basePrice >= 0 ? basePrice : throw new Exception("basePrice should be at least 0");
  }
}

public class BillingService
{
  public double CalcTotal(Subscriber s)
  {
    var (ok, error) = TryValidate(s);
    if (!ok) throw new Exception(error);

    double PriceAfterStatus() => ApplyStatusDiscount(s.Status, s.TunereMonth, s.BasePrice);
    double WithDevices(double price) => AddDevicesSurcharge(s.Devices, price);
    double WithTax(double price) => AddRegionTax(s.Region, price);
    
    return WithTax(WithDevices(PriceAfterStatus()));
  }

  private static double ApplyStatusDiscount(SubscriptionStatus status, int tenure, double basePrice) =>
  status switch
  {
    SubscriptionStatus.Trial => 0,
    SubscriptionStatus.Student => 0.5 * basePrice,
    SubscriptionStatus.Pro when tenure >= 24 => 0.85 * basePrice,
    SubscriptionStatus.Pro when tenure >= 12 => 0.9 * basePrice,
  //   SubscriptionStatus.Pro => tenure switch
  //   {
  //     >= 24 => 0.85 * basePrice,
  //     >= 12 => 0.9 * basePrice,
  //     _ => 0
  //   },
    _ => basePrice
  };

  private static double AddDevicesSurcharge(int devices, double basePrice) =>
  devices switch
  {
    > 3 => basePrice + 4.99,
    _ => basePrice
  };

  private static double AddRegionTax(string region, double basePrice) =>
  region switch
  {
    "EU" => basePrice * 1.21,
    "US" => basePrice * 1.07,
    _ => basePrice
  };

  public (bool Ok, string Error) TryValidate(Subscriber s) {
    if (s is null) return (false, "No subcriber");
    if (string.IsNullOrWhiteSpace(s.Id)) return (false, "Id missing");
    if (s.BasePrice < 0) return (false, "Price < 0");
    return (true, "");
  }
}