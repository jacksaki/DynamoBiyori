using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.Model;

namespace DynamoBiyori.Models.DynamoDB
{
    public class DynamoConnection
    {
        public static async Task TestConnectAsync(DbType dbType)
        {
            using var client = CreateDbClient(dbType);
            var response = await client.ListTablesAsync(new ListTablesRequest()
            {
                Limit = 1
            });
        }

        public static Amazon.DynamoDBv2.AmazonDynamoDBClient CreateDbClient(DbType dbType)
        {
            var config = new Amazon.DynamoDBv2.AmazonDynamoDBConfig()
            {
                ServiceURL = dbType.Url,
                UseHttp = dbType.IsLocal,
            };
            var credentials = new Amazon.Runtime.BasicAWSCredentials(dbType.AccessKey, dbType.SecretKey);
            return new Amazon.DynamoDBv2.AmazonDynamoDBClient(credentials, config);
        }
    }
}
