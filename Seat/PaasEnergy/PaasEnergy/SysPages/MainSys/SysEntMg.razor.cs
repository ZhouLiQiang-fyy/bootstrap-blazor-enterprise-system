using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity.MainSys;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaasEnergy.SysPages.MainSys
{
    public partial class SysEntMg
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
        protected IStringLocalizer<SysEntMg>? Localizer { get; set; }

        private List<b_enterprise> Dat;

        protected b_enterprise_Where Where_Enterprise =new b_enterprise_Where();

        /// <summary>
        /// 异步查询事件
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        protected Task<QueryData<b_enterprise>> OnQueryAsync(QueryPageOptions options)
        {
            if (!string.IsNullOrWhiteSpace(Where_Enterprise.EnterpriseName))
            {
                //EormClient_Main.ParameterEntityAttributeChange<b_enterprise>(Where_Enterprise, new EntityAttributeOpt<b_enterprise, object>[]
                //    {
                //        new EntityAttributeOpt<b_enterprise, object>(x=>x.EnterpriseName,new System.ComponentModel.DataAnnotations.RequiredAttribute(), EntityAttributeOptType.Del)
                //    });
                Where_Enterprise.EnterpriseName = $"%{Where_Enterprise.EnterpriseName}%";
            }

            List<b_enterprise> Dataitems = EormClient_Main.QueryableList<b_enterprise, b_enterprise_Where>(Where_Enterprise).ToList();
            Dat = Dataitems;
            return Task.FromResult(new QueryData<b_enterprise>() { Items = Dataitems, TotalCount = Dataitems.Count });
        }


        protected void Sys_AddItem()
        {
            OnToggleDialog_Editor(new b_enterprise() { IsOk = true }, Localizer["AddItemTitle"]);
        }

        protected void Sys_UpdateItem(b_enterprise items)
        {
            OnToggleDialog_Editor(items, Localizer["EditItemTitle"]);
        }

        private void OnToggleDialog_Editor(b_enterprise dat, string titles)
        {
            MyFun.OnToggleDialog_Editor<EnterpriseEditor>(_DialogService, _StateProvider, titles,
               new Dictionary<string, object?>()
               {
                   [nameof(EnterpriseEditor.Value)] = dat,
                   [nameof(EnterpriseEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk)
               });
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {
                Dat.Add((b_enterprise)sde.Data);
            }
        }


        protected async Task<Task> OnDelSys(b_enterprise itemSys)
        {
            if (itemSys.IsDel)
            {
                _MsgBox.Show(Localizer["NoDelText"], AlertTypes.Warning);
                return Task.CompletedTask;
            }
            var IsYes = await _MsgBox.ShowDialog($"{Localizer["RemoveSecConfirmText1"]}[" + itemSys.EnterpriseName + "]?");
            if (!(IsYes == DialogResult.Yes))
            {
                return Task.CompletedTask;
            }
            try
            {

                List<string> strList = new List<string>();

                strList.Add("Delete from b_enterprise_sys where ID_Ent=" + itemSys.ID.ToString());
                strList.Add("Delete from b_enterprise where ID=" + itemSys.ID.ToString());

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

        protected void SysSet(b_enterprise items)
        {
            MyFun.OnToggleDialog_Editor<EntSetSys>(_DialogService, _StateProvider, Localizer["AllocateEnterprises"],
               new Dictionary<string, object?>()
               {
                   [nameof(EntSetSys.Value)] = items
               });
        }
    }
}
