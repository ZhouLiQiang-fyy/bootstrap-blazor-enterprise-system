using EntityOrm.DbObj;
using PaasEnergy.SysEntity;

namespace PaasEnergy.SysPages.MainSys
{
    public partial class OperationLog
    {
        /// <summary>
        /// Mongodb数据库管理对象
        /// </summary>
        [Inject]
        protected EnergyAssembly.DB.DbMongodb.MongodbMg _MongodbMg { get; set; }

        List<CascaderItem> LogType_items = new List<CascaderItem>();
        List<CascaderItem> OperationType_items = new List<CascaderItem>();

        /// <summary> 
        /// 组件呈现之后事件 
        /// </summary> 
        /// <param name="firstRender"></param> 
        /// <returns></returns> 
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender == false)
            {
                return;
            }

            try
            {
                List<EormDicStruct> LogType_Select = EormFun.GetEnumList(LogTypes.None);
                foreach (var item in LogType_Select)
                {
                    if (item.ID == 0)
                    {
                        continue;
                    }
                    LogType_items.Add(new CascaderItem(Convert.ToString(item.ID), item.Title));
                }

                List<EormDicStruct> OperationTypes_Select = EormFun.GetEnumList(OperationTypes.Login);
                foreach (var item in OperationTypes_Select)
                {
                    if (item.ID == 0)
                    {
                        continue;
                    }
                    OperationType_items.Add(new CascaderItem(Convert.ToString(item.ID), item.Title));
                }
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        protected LogDataQueryWhere LDQW = new LogDataQueryWhere();

        /// <summary>
        /// 异步查询事件
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        protected Task<QueryData<Operation_Log_Dat>> OnQueryAsync(QueryPageOptions options)
        {
            if (!_StateProvider.IsMongodb)
            {
                _MsgBox.Show("日志库功能未开启！", AlertTypes.Error);
                return Task.FromResult(new QueryData<Operation_Log_Dat>() { Items = null, TotalCount = 0, IsSorted = true, IsFiltered = true, IsSearch = true });
            }
            try
            {
                LDQW.PageInfo = new EormPageInfo() { PageSize = options.PageItems, PageInx = options.PageIndex };

                List<Operation_Log_Dat> dat = MyFun.GetLogDat(_MongodbMg, LDQW);
                return Task.FromResult(new QueryData<Operation_Log_Dat>() { Items = dat, TotalCount = LDQW.PageInfo.DataCount, IsSorted = true, IsFiltered = true, IsSearch = true });
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error); 
                return Task.FromResult(new QueryData<Operation_Log_Dat>() { Items = null, TotalCount = 0, IsSorted = true, IsFiltered = true, IsSearch = true });
            }
        }

        protected void ViewSql(Operation_Log_Dat items)
        {

        }
    }
}
