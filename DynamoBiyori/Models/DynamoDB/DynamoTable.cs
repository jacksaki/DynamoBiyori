using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using System.Text.Json;

namespace DynamoBiyori.Models.DynamoDB
{
    public class DynamoTable
    {
        public static async IAsyncEnumerable<DynamoTable> EnumerateTablesAsync(DbType dbType)
        {
            var client = DynamoConnection.CreateDbClient(dbType);
            var response = await client.ListTablesAsync(new ListTablesRequest()
            {
                Limit = 100
            });
            foreach (var tableName in response.TableNames)
            {
                var desc = await client.DescribeTableAsync(new DescribeTableRequest()
                {
                    TableName = tableName
                });
                yield return new DynamoTable(desc.Table);
            }
        }

        public DynamoTable(TableDescription desc)
        {
            this.Description = desc;
            this.Indexes = new List<DynamoIndex>();
            this.Indexes.Add(new DynamoIndex(desc.KeySchema));
            this.Indexes.AddRange(desc.GlobalSecondaryIndexes.Select(x => new DynamoIndex(x)));
        }

        public override string ToString()
        {
            return JsonSerializer.Serialize(this.Description);
        }

        public DynamoIndex? PrimaryKey => this.Indexes.Where(x => x.IsPrimaryKey).FirstOrDefault();
        public IEnumerable<DynamoIndex> GlobalSecondaryIndexes => this.Indexes.Where(x => !x.IsPrimaryKey).OrderBy(x => x.Name);
        public TableDescription Description { get; }
        public List<DynamoIndex> Indexes { get; }
        public List<AttributeDefinition> AttributeDefinitions => this.Description.AttributeDefinitions;
        public DateTime CreationDateTime => this.Description.CreationDateTime;
        public List<GlobalSecondaryIndexDescription> GlobalSecondaryIndexDescriptions => this.Description.GlobalSecondaryIndexes;
        public long ItemCount => this.Description.ItemCount;
        public List<KeySchemaElement> KeySchema => this.Description.KeySchema;
        public ProvisionedThroughputDescription ProvisionedThroughput => this.Description.ProvisionedThroughput;
        public string TableArn => this.Description.TableArn;
        public string TableName => this.Description.TableName;
        public long TableSizeBytes => this.Description.TableSizeBytes;
        public TableStatus TableStatus => this.Description.TableStatus;
    }
}
