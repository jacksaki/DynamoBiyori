using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DynamoBiyori.Models.DynamoDB
{
    public class PartiQLExecutor
    {
        private static string[] GetColumns(string partiQL)
        {
            var match = Regex.Match(partiQL, @"select\s+(.*?)\s+from", RegexOptions.IgnoreCase);

            var cols = Array.Empty<string>();
            if (match.Success)
            {
                cols = match.Groups[1].Value
                    .Split(',')
                    .Select(c => c.Trim())
                    .ToArray();
            }
            return cols;
        }

        public System.Data.DataTable GetEmptyDataTable(string partiQL)
        {
            var cols = GetColumns(partiQL);
            var dt = new System.Data.DataTable();
            foreach (var col in cols)
            {
                dt.Columns.Add(col, typeof(string));
            }
            return dt;
        }

        public async IAsyncEnumerable<System.Data.DataRow> GetRowsAsync(
            DbType dbType,
            string partiQL,
            System.Data.DataTable table)
        {
            var client = DynamoConnection.CreateDbClient(dbType);

            string? nextToken = null;

            do
            {
                var request = new ExecuteStatementRequest
                {
                    Statement = partiQL,
                    Limit = 100,
                    NextToken = nextToken
                };

                var response = await client.ExecuteStatementAsync(request);

                foreach (var item in response.Items)
                {
                    var row = table.NewRow();

                    foreach (System.Data.DataColumn col in table.Columns)
                    {
                        var colName = col.ColumnName;

                        // ネスト属性 (例: ccc.ddd) に対応
                        if (colName.Contains("."))
                        {
                            var parts = colName.Split('.');
                            Dictionary<string, AttributeValue> current = item;

                            for (int i = 0; i < parts.Length; i++)
                            {
                                var part = parts[i];

                                if (!current.TryGetValue(part, out var attr))
                                {
                                    break;
                                }

                                if (i == parts.Length - 1)
                                {
                                    row[colName] = ToSimpleString(attr);
                                }
                                else
                                {
                                    current = attr.M;
                                }
                            }
                        }
                        else
                        {
                            if (item.TryGetValue(colName, out var attr))
                            {
                                row[colName] = ToSimpleString(attr);
                            }
                        }
                    }

                    yield return row;
                }

                nextToken = response.NextToken;
            }
            while (!string.IsNullOrEmpty(nextToken));
        }

        /// <summary>
        /// AttributeValueをシンプルな文字列に変換
        /// </summary>
        private static string ToSimpleString(AttributeValue attr)
        {
            if (attr.S != null)
            {
                return attr.S;
            }
            if (attr.N != null)
            {
                return attr.N;
            }
            if (attr.IsBOOLSet)
            {
                return attr.BOOL.ToString();
            }

            if (attr.IsMSet)
            {
                return "{Map}";
            }
            if (attr.IsLSet)
            {
                return "[List]";
            }
            return string.Empty;
        }

    }
}
