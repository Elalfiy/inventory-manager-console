using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_Task
{
    public class Program
    {
        static List<Product> inven = new List<Product>(); //make list of product

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("choose 1 for view all product");
                Console.WriteLine("choose 2 for add product");
                Console.WriteLine("choose 3 for update product");
                Console.WriteLine("choose 4 for delete product");
                Console.WriteLine("choose 5 for exit");

                int input = ReadInt();
                if (input == 1)
                {
                    ViewAll();

                }
                else if (input == 2)
                {
                    Addproduct();

                }
                else if (input == 3)
                {
                    Updateproduct();

                }
                else if (input == 4)
                {
                    Deleteproduct();

                }
                else if (input == 5)
                {
                    return;


                }
                else
                {
                    Console.WriteLine("invalid input try again");
                }

            }
        }
        static int ReadInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("invalid number try again");
            }
            return value;
        }

        static float ReadPrice()
        {
            float value;
            while (!float.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("invalid price try again");
            }
            return value;
        }

        static void Addproduct()
        {
            Console.WriteLine("enter product ID");
            int id = ReadInt();

            if (inven.Any(x => x.Id == id))
            {
                Console.WriteLine("this ID already exist");
                return;
            }

            Console.WriteLine("enter name of product");
            string name = Console.ReadLine();

            Console.WriteLine("enter quantity ");
            int quantity = ReadInt();

            Console.WriteLine("enter price");
            float price = ReadPrice();

            Product newproduct = new Product(id, name, quantity, price);
            inven.Add(newproduct);

            Console.WriteLine("you make add scuss new product");


        }
        static void Updateproduct()
        {
            Console.WriteLine("enter product ID to edit details");
            int id = ReadInt();
            var pro = inven.FirstOrDefault(x => x.Id == id);
            if (pro != null)
            {

                Console.WriteLine("enter name of product");
                pro.Name = Console.ReadLine();

                Console.WriteLine("enter quantity ");
                pro.Quantity = ReadInt();

                Console.WriteLine("enter price");
                pro.Price = ReadPrice();

                Console.WriteLine("you make edit scuss on this product");
            }
            else
            {
                Console.WriteLine("sorry this product not found");
            }


        }
        static void Deleteproduct()
        {
            Console.WriteLine("enter product ID to delete ");
            int id = ReadInt();
            var pro = inven.FirstOrDefault(x => x.Id == id);
            if (pro != null)
            {

                inven.Remove(pro);


            }
            else
            {

                Console.WriteLine("sorry this product not found");


            }


        }
        static void ViewAll()
        {
            foreach (var item in inven)
            {

                Console.WriteLine($"ID :{item.Id} ,  Name:{item.Name},  price:{item.Price} ,Qunatity:{item.Quantity}");
                Console.WriteLine();

            }

        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }

        public Product(int id, string name, int quantity, float price)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            Price = price;


        }
    }

}
