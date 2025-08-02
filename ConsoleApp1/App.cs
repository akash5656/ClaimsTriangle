using ClaimsTriangle.Application.Interfaces;
using ClaimsTriangle.Application.Options;
using Microsoft.Extensions.Options;

namespace ClaimsTriangle
{
    public class App
    {
        private readonly FileConfig fileConfig;
        private readonly ICsvReaderService _reader;
        private readonly IDataProcessor _processor;
        private readonly ICsvWriter csvWriter;

        public App(IOptions<FileConfig> fileConfig,
                   ICsvReaderService reader,
                   IDataProcessor dataProcessor,
                   ICsvWriter csvWriter)
        {
            this.fileConfig = fileConfig?.Value
                              ?? throw new ArgumentNullException(nameof(fileConfig), "Missing File Configuration.");

            ArgumentNullException.ThrowIfNull(reader, nameof(reader));
            this._reader = reader;

            ArgumentNullException.ThrowIfNull(dataProcessor, nameof(dataProcessor));
            this._processor = dataProcessor;

            ArgumentNullException.ThrowIfNull(csvWriter, nameof(csvWriter));
            this.csvWriter = csvWriter;
        }

        public async Task RunAsync()
        {
            try
            {
                Console.WriteLine(fileConfig.InputPath);
                var records = await _reader.ReadAsync(fileConfig.InputPath);
                var result = _processor.Process(records);
                await csvWriter.WriteAsync(fileConfig.OutputPath, result);

                Console.WriteLine("Processed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to process {ex}");
                throw;
            }
            
        }
    }
}
