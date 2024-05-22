namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Select();
            Where();
            OrderBy();
            GroupBy();
            Join();
        }

        static void Select()
        {
            // Query-Syntax
            List<int> numbers = new() { 1, 2, 3, 4, 5 };
            List<int> squaredNumbers = (from number in numbers
                                        select number * number).ToList();

            // Methodensyntax
            squaredNumbers = numbers.Select(number => number * number).ToList();

        }

        static void Where()
        {
            List<int> numbers = new() { 1, 2, 3, 4, 5 };

            //Query-Syntax
            List<int> evenNumbers = (from number in numbers
                                     where number % 2 == 0
                                     select number).ToList();

            //Methodensyntax
            evenNumbers = numbers.Where(x => x % 2 == 0).ToList();

        }

        static void OrderBy()
        {
            List<string> names = new() { "Charlie", "Bob", "Alice" };

            // Query-Syntax
            List<string> sortedNames = (from x in names
                                        orderby x
                                        select x).ToList();

            //Methodensyntax
            sortedNames = names.OrderBy(x => x).ToList();
        }

        static void GroupBy()
        {
            List<Person> people = new()
            {
                new Person { Name = "Alice", Age = 30 },
                new Person { Name = "Bob", Age = 20 },
                new Person { Name = "Charlie", Age = 30 }
            };

            //Query-Syntax
            List<IGrouping<int, Person>> groupedByAge = (from p in people
                               group p by p.Age).ToList();

            //methodensyntax
            groupedByAge = people.GroupBy(p => p.Age).ToList();

        }

        static void Join()
        {
            List<Customer> customers = new List<Customer>
            {
                new Customer { CustomerId = 1, Name = "Alice" },
                new Customer { CustomerId = 2, Name = "Bob" }
            };
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, CustomerId = 1, Amount = 50 },
                new Order { OrderId = 2, CustomerId = 2, Amount = 100 }
            };

            //Query-Syntax
            var customerOrders = from customer in customers
                                 join order in orders on customer.CustomerId equals order.CustomerId
                                 select new { customer.Name, order.Amount };

            //Methoden-Syntax
            customerOrders = customers.Join(orders,
                customer => customer.CustomerId,
                order => order.CustomerId,
                (c, o) => new { c.Name, o.Amount }
                );
        }

        static void Sum()
        {
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5};

            //Querysyntax
            int sum = (from number in numbers
                      select number).Sum();

            //Methodensyntax
            sum = numbers.Sum();
        }

        static void DistinctSum()
        {
            List<int> numbers = new List<int>() { 1, 1, 1, 2, 3, 4, 4, 5 };

            //Querysyntax
            int sum = (from number in numbers
                       select number).Distinct().Sum();

            //Methodensyntax
            sum = numbers.Distinct().Sum();
        }
    }
}
