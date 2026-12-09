using System.Collections.Generic;
using System.IO;
using Microsoft.VisualBasic.FileIO;
using KueteMaintenanceApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace KueteMaintenanceTests
{
    [TestClass]
    public class KueteMaintenanceTests
    {
        [TestMethod]
        public void KueteValidRecordReturnsSavedAndParsedCost()
        {
            string result = KueteMaintenanceRules.Validate("AA101BB", "120.50", out decimal cost);
            Assert.AreEqual("Saved", result);
            Assert.AreEqual(120.50m, cost);
        }

        [TestMethod]
        public void KueteBlankVehicleIsRejected()
        {
            string result = KueteMaintenanceRules.Validate(" ", "120.50", out _);
            Assert.AreEqual("Enter a vehicle number", result);
        }

        public static IEnumerable<object[]> KueteCsvCases()
        {
            string folder = Path.GetDirectoryName(typeof(KueteMaintenanceTests).Assembly.Location);
            string path = Path.Combine(folder, "KueteMaintenanceCases.csv");
            using (var csv = new TextFieldParser(path))
            {
                csv.SetDelimiters(",");
                csv.HasFieldsEnclosedInQuotes = true;
                string[] header = csv.ReadFields();
                if (header == null || header.Length != 3
                    || header[0] != "Vehicle" || header[1] != "Cost" || header[2] != "ExpectedStatus")
                    throw new InvalidDataException("Unexpected header in KueteMaintenanceCases.csv.");

                if (csv.EndOfData)
                    throw new InvalidDataException("KueteMaintenanceCases.csv contains no test rows.");

                while (!csv.EndOfData)
                {
                    string[] row = csv.ReadFields();
                    if (row.Length != 3)
                        throw new InvalidDataException("Expected three columns in KueteMaintenanceCases.csv.");

                    yield return new object[] { row[0], row[1], row[2] };
                }
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(KueteCsvCases), DynamicDataSourceType.Method)]
        public void KueteCsvRecordReturnsExpectedStatus(string vehicle, string cost, string expected)
        {
            string result = KueteMaintenanceRules.Validate(vehicle, cost, out _);

            Assert.AreEqual(expected, result);
        }
    }
}
