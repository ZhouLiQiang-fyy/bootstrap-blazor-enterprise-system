using EntityOrm.DbObj;
using Microsoft.AspNetCore.Components;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;

namespace PaasEnergy.SysPages.MainSys
{
    public partial class SysAppMg
    {
        /// <summary>
        /// 公共本地化对象
        /// </summary>
        [Inject]
        [NotNull]
        protected IStringLocalizer<PaasEnergy.Pages.Index>? CommonLocalizer { get; set; }

        /// <summary>
        /// 当前页面本地化对象
        /// </summary>
        [Inject]
        [NotNull]
        protected IStringLocalizer<SysAppMg>? Localizer { get; set; }

        private List<b_sys> Dat;
        protected List<EormDicStruct> DBLabel_Select = new List<EormDicStruct>();

        /// <summary> 
        /// 组件初始化 
        /// </summary> 
        /// <returns></returns> 
        protected override async Task OnInitializedAsync()
        {
            try
            {
                DBLabel_Select=EormFun.GetEnumList(DBLabel.MainSys);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            await base.OnInitializedAsync();
        }

        /// <summary>
        /// 异步查询事件
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        protected Task<QueryData<b_sys>> OnQueryAsync(QueryPageOptions options)
        {
            string sqlstr;
            string LanCol_SysName = "SysName";
            string LanCol_LabelTitle = "LabelTitle";
            switch (_StateProvider.NowLanguageType)
            {
                case EormLanguageType.en_US:
                    LanCol_SysName = "Case When `SysName_en_US` is null then `SysName` else `SysName_en_US` END AS `SysName`";
                    LanCol_LabelTitle = "Case When `LabelTitle_en_US` is null then `LabelTitle` else `LabelTitle_en_US` END AS `LabelTitle`";
                    break;
            }
            if (_StateProvider._LoginInfo.RoleDataIs)
            {
                sqlstr = $"Select ID,{LanCol_SysName},DBLabel,{LanCol_LabelTitle},IsOk,IsNoDel,BootPageUrl,IsSinglePage From b_sys";
            }
            else
            {
                sqlstr = $"Select ID,{LanCol_SysName},DBLabel,{LanCol_LabelTitle},IsOk,IsNoDel,BootPageUrl,IsSinglePage From b_sys\r\n" +
                    "Where ID IN(Select ID_Sys From b_user_sys Where ID_User =" + _ID_User.ToString() + ")";
            }
            List<b_sys> Dataitems = EormClient_Main.ExecuteReader<b_sys>(sqlstr).ToList();

            foreach (b_sys item in Dataitems)
            {
                EormDicStruct dstx = new EormDicStruct();
                foreach (EormDicStruct itemdst in DBLabel_Select)
                {
                    if (itemdst.ID == item.DBLabel)
                    {
                        dstx = itemdst;
                        break;
                    }
                }

                item.DBLabelName = dstx.ID + " " + dstx.Title;
            }

            Dat = Dataitems; 
            return Task.FromResult(new QueryData<b_sys>() { Items = Dataitems, TotalCount = Dataitems.Count});
        }

        protected void Sys_AddItem()
        {
            OnToggleDialog_Editor(new b_sys() { IsOk = true }, Localizer["AddItemTitle"]);
        }

        protected void Sys_UpdateItem(b_sys items)
        {
            OnToggleDialog_Editor(items, Localizer["EditItemTitle"]);
        }

        private void OnToggleDialog_Editor(b_sys dat,string titles)
        {
            List<CascaderItem> DBLabel_items = new List<CascaderItem>();
            foreach (var item in DBLabel_Select)
            {
                if (item.ID == 0)
                {
                    continue;
                }
                DBLabel_items.Add(new CascaderItem(Convert.ToString(item.ID),item.Title));
            }

            MyFun.OnToggleDialog_Editor<SysAppEditor>(_DialogService, _StateProvider, titles,
               new Dictionary<string, object?>()
               {
                   [nameof(SysAppEditor.Value)] = dat,
                   [nameof(SysAppEditor.DBLabel_items)] = DBLabel_items,
                   [nameof(SysAppEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk)
               });
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {
                Dat.Add((b_sys)sde.Data);
            }
        }


        protected async Task<Task> OnDelSys(b_sys itemSys)
        {
            if (itemSys.IsNoDel)
            {
                _MsgBox.Show(Localizer["NoDelText"], AlertTypes.Warning);
                return Task.CompletedTask;
            }
            var IsYes = await _MsgBox.ShowDialog(Localizer["RemoveSecConfirmText1"] + "[" + itemSys.SysName + "]" + Localizer["QuestionMark"] + Localizer["RemoveSecConfirmText2"]);
            if (!(IsYes== DialogResult.Yes))
            {
                return Task.CompletedTask;
            }
            try
            {
                List<string> strList = new List<string>();

                strList.Add("Delete from b_user_sys where ID_Sys=" + itemSys.ID.ToString());
                strList.Add("Delete from b_role_menu where ID_Role IN (Select ID From b_role Where ID_Sys=" + itemSys.ID.ToString() + ")");
                strList.Add("Delete from b_user_role where ID_Role IN (Select ID From b_role Where ID_Sys=" + itemSys.ID.ToString() + ")");
                strList.Add("Delete from b_user_role_data where ID_RoleData IN (Select ID From b_role_data Where ID > 8 AND ID_Sys=" + itemSys.ID.ToString() + ")");
                strList.Add("Delete from b_role_data where ID > 8 AND ID_Sys=" + itemSys.ID.ToString());
                strList.Add("Delete from b_menu where ID_Sys=" + itemSys.ID.ToString());
                strList.Add("Delete from b_role where ID_Sys=" + itemSys.ID.ToString());
                strList.Add("Delete from b_enterprise_sys where ID_Sys=" + itemSys.ID.ToString());
                strList.Add("Delete from b_sys where ID=" + itemSys.ID.ToString());

                EormClient_Main.ExecuteSql(strList);

                Dat.Remove(itemSys);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(Localizer["RemoveErrorText"], AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        protected Task OnClose()
        {
            return Task.CompletedTask;
        }
    }
}
