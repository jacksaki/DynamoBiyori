using Amazon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamoBiyori.Models.DynamoDB
{
    public class DbType
    {
        public string Name { get; }
        public bool IsLocal { get; }    
        public string? Url { get; }  
        public string? AccessKey { get; }
        public string? SecretKey { get; }
        public DbType(string name, bool isLocal)
        {
            var conf = App.GetService<AppConfig>()!.LocalDynamoDb;
            this.Name = name;
            this.IsLocal = isLocal;
            this.Url = $"http://localhost:{conf.Port}";
            this.AccessKey = "Dummy";
            this.SecretKey = "Dummy";
        }

        public DbType(string name, RegionEndpoint region, string accessKey,string secretKey)
        {
            this.Name = name;
            this.IsLocal = false;
            this.Url = $"https://dynamodb.{region.DisplayName}.amazonaws.com";
            this.AccessKey = accessKey;
            this.SecretKey = secretKey;
        }
    }
}
