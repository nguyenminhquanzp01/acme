namespace ACME.HttpModel;

public class OrdersList(IEnumerable<string> orders)
{
    public List<string> Orders { get; set; } = orders.ToList();
}