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
                CustomerService customerService = new CustomerService(@"C:\Users\ferna\Desktop\Archivo CSV Análisis de Ventas-20250928\customers.csv");
                customerService.ReadCustomers();
            }
            catch (ArgumentNullException aex)
            {
                Console.WriteLine($"Error: {aex.Message}");
            }
            catch (FileNotFoundException fex)
            {
                // Aquí podrías loggear el error y notificar al administrador
                Console.WriteLine($"Error: {fex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
            }
        }
    }
}
