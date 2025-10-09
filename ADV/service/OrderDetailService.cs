using System;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using ADV.clases;

namespace ADV.service
{
    public class OrderDetailService
    {
        private readonly string _pathFile;

        public OrderDetailService(string pathFile)
        {
            _pathFile = pathFile;
        }

        public void ReadOrderDetails()
        {
            try
            {
                if (File.Exists(_pathFile))
                {
                    using (var reader = new StreamReader(_pathFile))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Orders_Details>().ToList();

                        foreach (var record in records)
                        {
                            Console.WriteLine(
                                $"OrderID: {record.OrderID}, " +
                                $"ProductID: {record.ProductID}, " +
                                $"Cantidad: {record.Quantity}, " +
                                $"Precio Unitario: {record.UnitPrice:C}"
                            );
                        }
                    }
                }
                else
                {
                    throw new FileNotFoundException("El archivo de detalles de orden no existe.", _pathFile);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
