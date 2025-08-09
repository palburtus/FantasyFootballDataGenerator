namespace CsvReader
{
    public class CsvReader : ICsvReader
    {
        public async Task<List<string[]>> ReadCsv(string filePath, string delimiter = ",", int minNumberOfColumns = 1)
        {
            var rows = new List<string[]>();

            using StreamReader streamReader = new(filePath);

            string? line;
            while ((line = await streamReader.ReadLineAsync()) != null)
            {
                string[] columns = line.Split(delimiter);

                int numberOfFields = columns.Count(t => !string.IsNullOrEmpty(t));

                if (numberOfFields > minNumberOfColumns)
                {
                    rows.Add(columns);
                }
            }

            return rows;
        }
    }
}
