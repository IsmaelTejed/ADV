using System;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using ADV.clases;

namespace ADV.service
{
    public class ProductService
    {
        private readonly string _pathFile;

        public ProductService(string pathFile)
        {
            _pathFile = pathFile;
        }

        public void ReadProducts()
        {
            try
            {
                if (File.Exists(_pathFile))
                {
                    using (var reader = new StreamReader(_pathFile))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var records = csv.GetRecords<Products>().ToList();

                        foreach (var record in records)
                        {
                            Console.WriteLine(
                                $"ProductID: {record.ProductID}, " +
                                $"Nombre: {record.ProductName}, " +
                                $"Categoría: {record.Category}, " +
                                $"Precio: {record.UnitPrice:C}, " +
                                $"Descontinuado: {(record.Discontinued ? "Sí" : "No")}"
                            );
                        }
                    }
                }
                else
                {
                    throw new FileNotFoundException("El archivo de productos no existe.", _pathFile);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
