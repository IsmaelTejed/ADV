
using System.Globalization;
using ADV.clases;
using CsvHelper;

namespace ADV.service
{
    public class CustomerService
    {


        private readonly string _pathFile;
        public CustomerService(string pathFile)
        {

            _pathFile = pathFile;

        }
        public void ReadCustomers()
        {
            try
            {
                if (File.Exists(_pathFile))
                {
                    using (var reader = new StreamReader(_pathFile))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Customer>().ToList();

                        // Ejemplo de filtro: clientes cuyo país sea "USA"
                        var query = from customer in records
                                    where customer.Country == "Colombia"
                                    select customer;

                        foreach (var record in query)
                        {
                            Console.WriteLine(
                                $"ID: {record.CustomerID}, " +
                                $"Nombre: {record.FirstName} {record.LastName}, " +
                                $"Email: {record.Email}, " +
                                $"Ciudad: {record.City}, " +
                                $"Teléfono: {record.Phone}, " +
                                $"País: {record.Country}"
                            );
                        }
                    }
                }
                else
                {
                    throw new FileNotFoundException("El archivo no existe.", _pathFile);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }






























}
   







