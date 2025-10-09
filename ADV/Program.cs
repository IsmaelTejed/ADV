using System;
using System.IO;
using ADV.service;
using ADV.clases;

namespace ADV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
               
                CustomerService customerService = new CustomerService(
                    @"C:\Users\ferna\Desktop\Archivo CSV Análisis de Ventas-20250928\customers.csv");
                customerService.ReadCustomers();

                Console.WriteLine("\n=== Órdenes ===");
                OrderService orderService = new OrderService(
                    @"C:\Users\ferna\Desktop\Archivo CSV Análisis de Ventas-20250928\orders.csv");
                orderService.ReadOrders();

                Console.WriteLine("\n=== Detalles de Órdenes ===");
                OrderDetailService orderDetailService = new OrderDetailService(
                    @"C:\Users\ferna\Desktop\Archivo CSV Análisis de Ventas-20250928\order_details.csv");
                orderDetailService.ReadOrderDetails();

                Console.WriteLine("\n=== Productos ===");
                ProductService productService = new ProductService(
                    @"C:\Users\ferna\Desktop\Archivo CSV Análisis de Ventas-20250928\products.csv");
                productService.ReadProducts();
            }
            catch (ArgumentNullException aex)
            {
                Console.WriteLine($"Error: {aex.Message}");
            }
            catch (FileNotFoundException fex)
            {
                Console.WriteLine($"Error: {fex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
