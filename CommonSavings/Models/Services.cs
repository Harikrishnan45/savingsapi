using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;

namespace Models
{
    public class FtpService
    {
        private readonly string _ftpServer;
        private readonly string _username;
        private readonly string _password;

        public FtpService(string ftpServer, string username, string password)
        {
            _ftpServer = ftpServer;
            _username = username;
            _password = password;
        }

        public async Task<bool> TempUploadFileAsync(string localFilePath)
        {
            try
            {
                var fileInfo = new FileInfo(localFilePath);
                var requestUri = new Uri($"{_ftpServer}/{fileInfo.Name}");

                var request = (FtpWebRequest)WebRequest.Create(requestUri);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(_username, _password);
                request.UseBinary = true;
                request.UsePassive = true;

                using (var fileStream = fileInfo.OpenRead())
                using (var requestStream = await request.GetRequestStreamAsync())
                {
                    await fileStream.CopyToAsync(requestStream);
                }

                using (var response = (FtpWebResponse)await request.GetResponseAsync())
                {
                    if (response.StatusCode == FtpStatusCode.ClosingData)
                    {
                        Console.WriteLine($"Upload successful: {response.StatusDescription}");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"FTP Upload failed: {response.StatusDescription}");
                        return false;
                    }
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine($"Error during FTP upload: {Ex.InnerException.Message}");
                return false;
            }
        }

        public async Task UploadFileAsync(string localFilePath)
        {
            var fileInfo = new FileInfo(localFilePath);
            var requestUri = new Uri($"{_ftpServer}/{fileInfo.Name}");

            var request = (FtpWebRequest)WebRequest.Create(requestUri);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(_username, _password);
            request.UseBinary = true;
            request.UsePassive = true;

            using (var fileStream = fileInfo.OpenRead())
            using (var requestStream = await request.GetRequestStreamAsync())
            {
                await fileStream.CopyToAsync(requestStream);
            }

            using (var response = (FtpWebResponse)await request.GetResponseAsync())
            {
                Console.WriteLine($"Upload status: {response.StatusDescription}");
            }
        }


        public async Task DeleteallFiles(string imageprefix)
        {
            var requestUri = new Uri($"{_ftpServer}");
            var request = (FtpWebRequest)WebRequest.Create(requestUri);
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(_username, _password);

            var fileNamesToDelete = new List<string>();
            using (var response = (FtpWebResponse)await request.GetResponseAsync())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                while (!reader.EndOfStream)
                {
                    var fileName = reader.ReadLine();
                    if (!string.IsNullOrEmpty(fileName) && fileName.StartsWith(imageprefix, StringComparison.OrdinalIgnoreCase))
                    {
                        fileNamesToDelete.Add(fileName);
                    }
                }
            }
            foreach (var fileName in fileNamesToDelete)
            {
                var deleteRequestUri = new Uri($"{_ftpServer}/{fileName}");
                var deleteRequest = (FtpWebRequest)WebRequest.Create(deleteRequestUri);
                deleteRequest.Method = WebRequestMethods.Ftp.DeleteFile;
                deleteRequest.Credentials = new NetworkCredential(_username, _password);

                using (var response = (FtpWebResponse)await deleteRequest.GetResponseAsync())
                {
                    if (response.StatusCode != FtpStatusCode.CommandOK && response.StatusCode != FtpStatusCode.FileActionOK)
                    {
                        throw new Exception($"Failed to delete file '{fileName}' from FTP server: {response.StatusDescription}");
                    }
                }
            }
        }


        public async Task deletelist_images(string image)
        {
            var requestUri = new Uri($"{_ftpServer}");
            var request = (FtpWebRequest)WebRequest.Create(requestUri);
            request.Method = WebRequestMethods.Ftp.ListDirectory;
            request.Credentials = new NetworkCredential(_username, _password);

            var deleteRequestUri = new Uri($"{_ftpServer}/{image}");
            var deleteRequest = (FtpWebRequest)WebRequest.Create(deleteRequestUri);
            deleteRequest.Method = WebRequestMethods.Ftp.DeleteFile;
            deleteRequest.Credentials = new NetworkCredential(_username, _password);

            using (var response = (FtpWebResponse)await deleteRequest.GetResponseAsync())
            {
                if (response.StatusCode != FtpStatusCode.CommandOK && response.StatusCode != FtpStatusCode.FileActionOK)
                {
                    throw new Exception($"Failed to delete file from FTP server: {response.StatusDescription}");
                }
            }
        }


    }
}
