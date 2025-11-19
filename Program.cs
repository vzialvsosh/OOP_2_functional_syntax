class Program
{
  static void Main()
  {
    var subscribers = new List<Subscriber>
    {
      new Subscriber("A-1", "EU", SubscriptionStatus.Trial, 0, 1, 9.99),
      new Subscriber("B-2", "US", SubscriptionStatus.Pro, 18, 4, 14.99),
      new Subscriber("C-3", "EU", SubscriptionStatus.Student, 6, 2, 12.99)
    };
  }
}