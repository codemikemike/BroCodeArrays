namespace BroCodeArrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // array = a variable that can hold multiple values. fixed in size (cannot add some not excisting).

            string[] cars = new string[3]; // create an array of strings with 3 elements

            //String[] cars = { "BMW", "Mustand", "Corvette" };

            cars[0] = "Tesla"; // change the value of the first element
            cars[1] = "Mustang"; // change the value of the second element
            cars[2] = "Corvette"; // change the value of the third element

            /*Console.WriteLine(cars[0]);
            Console.WriteLine(cars[1]);
            Console.WriteLine(cars[2]);*/

            // for loop
            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i]);
            }


            Console.ReadKey();
        }
    }
}
