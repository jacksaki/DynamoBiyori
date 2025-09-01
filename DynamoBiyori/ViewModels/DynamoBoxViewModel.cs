using Amazon;
using DynamoBiyori.Models;
using DynamoBiyori.Models.DynamoDB;
using ObservableCollections;
using R3;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace DynamoBiyori.ViewModels
{
    public class DynamoBoxViewModel:BoxViewModelBase
    {
        public List<DbType> DbTypes { get; }
        public ObservableCollection<DynamoTable> AllTablesSource { get; }
        public ICollectionView AllTables { get; }
        public BindableReactiveProperty<DynamoTable> SelectedTable { get; }
        public BindableReactiveProperty<DbType> SelectedDbType { get; } 
        public ReactiveCommand ConnectCommand { get; }
        public ReactiveCommand ExecuteCommand { get; }
        public ICSharpCode.AvalonEdit.Document.TextDocument PartiQLDocument { get; }
        public BindableReactiveProperty<string> PartiQL { get; }
        public ReactiveCommand DeleteCheckedCommand { get; }
        public ReactiveCommand ExportCheckedCommand { get; }
        public BindableReactiveProperty<System.Data.DataTable?> PartiQLResult { get; private set; }
        public ICollectionView? ResultView { get; private set; }

        public DynamoBoxViewModel()
        {
            var conf = App.GetService<AppConfig>()!;
            var localDb = conf.LocalDynamoDb;
            this.DbTypes = new List<DbType>();
            if (localDb != null)
            {
                this.DbTypes.Add(new DbType("Local", true));
            }
            this.DbTypes.Add(new DbType("AWS", RegionEndpoint.APSoutheast1, "aaa", "bbb"));

            this.AllTablesSource  = new ObservableCollection<DynamoTable>();
            this.AllTables = CollectionViewSource.GetDefaultView(this.AllTablesSource);
            this.SelectedDbType = new BindableReactiveProperty<DbType>(this.DbTypes.First());
            this.ConnectCommand=this.SelectedDbType.Select(x=>x != null).ToReactiveCommand();
            this.ConnectCommand.SubscribeAwait(async (x,ct) =>
            {
                try
                {
                    this.AllTablesSource.Clear();
                    if (this.SelectedDbType.Value.IsLocal)
                    {
                        await localDb.LaunchLocalDynamoDbAsync();
                    }

                    await DynamoConnection.TestConnectAsync(SelectedDbType.Value);
                    OnSnackBarMessage(new Models.SnackBarMessageEventArgs($"Connected to {(SelectedDbType.Value.IsLocal ? "Local" : "AWS")} DynamoDB successfully."));
                    await foreach(var table in DynamoTable.EnumerateTablesAsync(SelectedDbType.Value))
                    {
                        this.AllTablesSource.Add(table);
                    }
                }
                catch (Exception ex)
                {
                    OnErrorOccurred(new Models.ErrorOccurredEventArgs("Connection Failed", ex.Message));
                }
            });
            this.SelectedTable = new BindableReactiveProperty<DynamoTable>();
            this.SelectedTable.Subscribe(x =>
            {
                if (x != null)
                {
                    Console.WriteLine(JsonSerializer.Serialize(x));
                }
            });
            this.PartiQLDocument = new ICSharpCode.AvalonEdit.Document.TextDocument();
            this.PartiQL = new BindableReactiveProperty<string>();
            this.PartiQLDocument.TextChanged += (sender, e) => this.PartiQL.Value = this.PartiQLDocument.Text;
            this.PartiQLResult = new BindableReactiveProperty<System.Data.DataTable?>();
            this.ExecuteCommand = this.PartiQL.Select(x => !string.IsNullOrEmpty(x)).ToReactiveCommand();
            this.ExecuteCommand.SubscribeAwait(async (x, ct) =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    var partiQL = this.PartiQL.Value;
                    var executor = new PartiQLExecutor();
                    this.PartiQLResult.Value = executor.GetEmptyDataTable(partiQL);

                    this.ResultView = this.PartiQLResult.Value != null
                            ? CollectionViewSource.GetDefaultView(PartiQLResult.Value.DefaultView)
                            : null;

                    await foreach (System.Data.DataRow row in executor.GetRowsAsync(this.SelectedDbType.Value, partiQL, this.PartiQLResult.Value))
                    {
                        this.PartiQLResult.Value.Rows.Add(row);
                        RaisePropertyChanged(nameof(this.ResultView));
                    }
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            });
            this.DeleteCheckedCommand = this.PartiQLResult.Select(x => x != null && x.Rows.Count > 0).ToReactiveCommand();
            this.DeleteCheckedCommand.SubscribeAwait(async (x, ct) =>
            {

            });
            this.ExportCheckedCommand = this.PartiQLResult.Select(x => x != null && x.Rows.Count > 0).ToReactiveCommand();
            this.ExportCheckedCommand.SubscribeAwait(async (x, ct) =>
            {

            });
        }
    }
}
