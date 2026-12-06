public class Program
{
    public static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street",
            "Denver",
            "Colorado",
            "USA");

        Customer customer1 = new Customer(
            "Alex Johnson",
            address1);

        Product product1 = new Product(
            "Keyboard",
            "K100",
            25.00,
            1);

        Product product2 = new Product(
            "Mouse",
            "M200",
            15.00,
            2);

        Order order1 = new Order(customer1);

        order1.AddProduct(product1);
        order1.AddProduct(product2);

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine("Total Price: $" + order1.GetTotalPrice());
    }
}