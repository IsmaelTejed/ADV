using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ADV.clases;
using CsvHelper;

namespace ADV.service
{
    public class OrderService
    {
        private readonly string _pathFile;

        public OrderService(string pathFile)
        {
            _pathFile = pathFile;
        }

        public void ReadOrders()
        {
            try
            {
                if (File.Exists(_pathFile))
                {
                    using (var reader = new StreamReader(_pathFile))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Order>().ToList();

                        foreach (var record in records)
                        {
                            Console.WriteLine(
                                $"OrderID: {record.OrderID}, " +
                                $"CustomerID: {record.CustomerID}, " +
                                $"Fecha: {record.OrderDate.ToShortDateString()}, " +
                                $"Ciudad envío: {record.ShipCity}, " +
                                $"País envío: {record.ShipCountry}"
                            );
                        }
                    }
                }
                else
                {
                    throw new FileNotFoundException("El archivo de órdenes no existe.", _pathFile);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
