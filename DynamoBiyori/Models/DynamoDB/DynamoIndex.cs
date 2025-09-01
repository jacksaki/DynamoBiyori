using Amazon.DynamoDBv2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamoBiyori.Models.DynamoDB
{
    public class DynamoIndex
    {
        public DynamoIndex(List<KeySchemaElement> keySchema)
        {
            this.PartitionKey = keySchema.Where(x => x.KeyType.Equals("HASH")).First().AttributeName;
            this.SortKey = keySchema.Where(x => x.KeyType.Equals("RANGE")).FirstOrDefault()?.AttributeName;
            this.Name = null;
            this.Status = null;
            this.Arn = null;
        }
        public DynamoIndex(GlobalSecondaryIndexDescription desc)
        {
            this.Name = desc.IndexName;
            this.PartitionKey = desc.KeySchema.Where(x => x.KeyType.Equals("HASH")).First().AttributeName;
            this.SortKey = desc.KeySchema.Where(x => x.KeyType.Equals("RANGE")).FirstOrDefault()?.AttributeName;
            this.Arn = desc.IndexArn;
            this.Status = desc.IndexStatus;
        }
        public bool IsPrimaryKey => this.Name == null;
        public string PartitionKey { get; }
        public string? SortKey { get; }
        public string? Name { get; }
        public string? Status { get; }
        public string? Arn { get; }
    }
}
