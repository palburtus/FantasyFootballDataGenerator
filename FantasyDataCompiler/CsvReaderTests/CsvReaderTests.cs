using Microsoft.VisualStudio.TestTools.UnitTesting;
using CsvReader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using FluentAssertions;

namespace CsvReader.Tests
{
    [TestClass]
    public class CsvReaderTests
    {
        [TestMethod]
        public async Task ReadCsv_ReadsCsvFile_ReturnsStringArray()
        {
            //Arrange
            string filePath = GetTestDataPath("BasicTest.csv");
            ICsvReader csvReader = new CsvReader();

            //Act
            List<string[]>? result = await csvReader.ReadCsv(filePath);

            //Assert
            result.Count().Should().Be(3);
        }

        [TestMethod]
        public async Task ReadCsv_ReadsCsvFileWithDifferentSchema_ReturnsStringArray()
        {
            //Arrange
            string filePath = GetTestDataPath("BasicTest.csv");
            ICsvReader csvReader = new CsvReader();

            //Act
            List<string[]>? result = await csvReader.ReadCsv(filePath);

            //Assert
            result.Count().Should().Be(3);
        }

        private static string GetTestDataPath(string fileName, string? prefix = null)
        {
            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
            return prefix == null ?
                Path.Combine($"{directory}/TestData", fileName) :
                Path.Combine($"{directory}/TestData", $"{prefix}{fileName}");
        }
    }
}