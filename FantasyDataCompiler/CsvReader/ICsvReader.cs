using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvReader
{
    public interface ICsvReader
    {
        Task<List<string[]>> ReadCsv(string path, string delimiter = ",", int minNumberOfColumns = 1);
    }
}
