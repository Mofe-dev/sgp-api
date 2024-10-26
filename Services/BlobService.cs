using System;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using System.Reflection.Metadata;

namespace sgp_api.Services
{

    public interface IBlobService
    {
        Task<string> UploadBlobAsync(Stream fileStream, string fileName, string contentType, string containerName, string directoryName);
    }

    public class BlobService: IBlobService
	{
        private readonly IConfiguration _configuration;
		public BlobService(IConfiguration configuration)
		{
            _configuration = configuration;
		}

        public async Task<string> UploadBlobAsync(Stream fileStream, string fileName, string contentType, string containerName, string directoryName)
        {
            var connString = _configuration["AzureStorage:ConnectionString"];
            

            var blobServiceClient = new BlobServiceClient(connString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            // Incluir el nombre del directorio en el nombre del blob
            var blobName = $"{directoryName}/{fileName}";

            var blobClient = containerClient.GetBlobClient(blobName);

            var blobHttpHeaders = new BlobHttpHeaders { ContentType = contentType };

            using (var optimizedStream = new MemoryStream())
            {
                // Optimizar la imagen
                await OptimizeImageAsync(fileStream, optimizedStream, contentType);

                // Subir la imagen optimizada
                optimizedStream.Position = 0;
                await blobClient.UploadAsync(optimizedStream, new BlobUploadOptions { HttpHeaders = blobHttpHeaders });
            }



            return blobClient.Uri.ToString();

        }

        private static async Task OptimizeImageAsync(Stream input, Stream output, string contentType)
        {
            using var image = await Image.LoadAsync(input);
            // Redimensionar la imagen
            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Mode = ResizeMode.Max,
                Size = new Size(1024, 768) // Ajusta el tamaño según tus necesidades
            }));

            // Guardar la imagen optimizada
            IImageEncoder encoder = contentType switch
            {
                "image/jpeg" => new JpegEncoder { Quality = 75 }, // Ajusta la calidad según tus necesidades
                "image/png" => new PngEncoder(),
                // Agrega otros formatos si es necesario
                _ => throw new NotSupportedException($"Content type {contentType} is not supported")
            };

            await image.SaveAsync(output, encoder);
        }

        public async Task DeleteBlobAsync(string blobUrl, string containerName)
        {
            var blobServiceClient = new BlobServiceClient(_configuration["AzureStorage:ConnectionString"]);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Obtener el nombre del blob desde la URL
            var blobName = blobUrl.Substring(blobUrl.LastIndexOf('/') + 1);
            var blobClient = containerClient.GetBlobClient(blobName);

            // Eliminar el blob
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<byte[]> GetBlobAsync(string containerName, string blobName)
        {
            var blobServiceClient = new BlobServiceClient(_configuration["AzureStorage:ConnectionString"]);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var response = await blobClient.DownloadAsync();
            using (var memoryStream = new MemoryStream())
            {
                await response.Value.Content.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }
    }
}

