using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CsVelocityFlow.Core.Interfaces;
using CsvHelper;

namespace CsVelocityFlow.Core.Services;

public class CsvParser: IParser
{
    public async Task OpenAndProcessAsync(IReadOnlyList<IStorageFile> files)
    {
        if (files.Count >= 1)
        {
            await using var stream = await files[0].OpenReadAsync();
            using var reader = CsvReader.Create(stream); 

            int rowCount = 0;
            while (reader.Read())
            {
                var id = reader.GetString(0);
                var name = reader.GetString("Name");
                
                // ...

                if (++rowCount % 500 == 0)
                {
                    await Task.Delay(1);
                }
            }
        }
    }
}