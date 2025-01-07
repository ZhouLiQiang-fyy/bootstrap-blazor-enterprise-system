using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class JureEditor:BaseEditorForm
    {
        /// <summary>
        /// 菜单数据
        /// </summary>
        [Parameter]
        public SysEntity.MainSys.b_menu MenuItem { get; set; }

        protected List<Me_jure_num> JurStandardList = new List<Me_jure_num>();

        protected List<string> JurStandardList_ = new List<string>();

        protected string SelectItemNorme = "";

        protected Me_jure_num Ext_Jure = new Me_jure_num();

        protected List<Me_jure_num> MenuJure = new List<Me_jure_num>();

        protected Me_jure_num MenuJure_Value { get; set; }

        private static string? GetItemDisplayText(Me_jure_num item) => $"[{item.ID.ToString().PadLeft(3, '0')}] [{item.SNO.ToString().PadLeft(3, '0')}] {item.JurName}";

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
                JurStandardList = EormClient_Main.QueryableList<Me_jure_num>().ToList();
                foreach (var jure in JurStandardList)
                {
                    JurStandardList_.Add(jure.JurName);
                }

                MenuJure = EormFun.FromJSON<List<Me_jure_num>>(MenuItem.JurDef).OrderBy(i => i.SNO).ToList();

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        protected async Task<Task> OnDel()
        {
            if (null == MenuJure_Value)
            {
                _MsgBox.Show("请先选择要删除的以下权限！", AlertTypes.Info);
                return Task.CompletedTask;
            }
            try
            {
                if (MenuJure_Value.ID==1 || MenuJure_Value.ID==2)
                {
                    _MsgBox.Show("不能删除显示或打开权限！", AlertTypes.Info);
                    return Task.CompletedTask;
                }

                foreach (Me_jure_num item in MenuJure)
                {
                    if (item.ID== MenuJure_Value.ID)
                    {
                        MenuJure.Remove(item);
                        break;
                    }
                }

                this.MenuItem.JurDef = EormFun.ToJSON(MenuJure);

               
                UpJur();

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        protected Task OnClose()
        {
            return Task.CompletedTask;
        }

        private async void UpJur()
        {
            //EormClient_Main.Updateable(this.MenuItem);
            EormClient_Main.ExecuteSql("Update `b_menu`\r\n   Set `JurDef` = @JurDef\r\n Where ID=@ID",new EormSqlParameter("ID", this.MenuItem.ID),
                new EormSqlParameter("JurDef", this.MenuItem.JurDef));

           await EditSaveOk.InvokeAsync(new SaveDatEvent() { Data= MenuItem });
        }

        protected void AddNorme()
        {
            if (string.IsNullOrEmpty(SelectItemNorme))
            {
                return;
            }

            Me_jure_num mjn=null;
            foreach (var item in JurStandardList)
            {
                if (item.JurName == SelectItemNorme)
                {
                    mjn = item;
                    break;
                }
            }

            if (null == mjn)
            {
                _MsgBox.Show($"标准权限不包含[{SelectItemNorme}]", AlertTypes.Info);
                return;
            }

            bool IsHave=false;
            foreach (Me_jure_num item in MenuJure)
            {
                if (item.JurName == SelectItemNorme)
                {
                    IsHave = true;
                    break;
                }
            }
            if (IsHave) 
            {
                _MsgBox.Show($"[{SelectItemNorme}]已存在此权限", AlertTypes.Info);
                return;
            }
            try
            {
                Me_jure_num mejure=new Me_jure_num();
                EormFun.PropertObjTo(mjn,mejure);
                MenuJure.Add(mejure);

                MenuJure=MenuJure.OrderBy(i => i.SNO).ToList();
                this.MenuItem.JurDef = EormFun.ToJSON(MenuJure);

                UpJur();

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected void AddExt()
        {
            if (Ext_Jure.ID < 100)
            {
                _MsgBox.Show("ID必须大于100的值", AlertTypes.Info);
                return;
            }
            if (Ext_Jure.SNO < 100)
            {
                _MsgBox.Show("序号必须大于100的值", AlertTypes.Info);
                return;
            }
            if (string.IsNullOrWhiteSpace(Ext_Jure.JurName))
            {
                _MsgBox.Show("权限名不能为空", AlertTypes.Info);
                return;
            }
            if (string.IsNullOrWhiteSpace(Ext_Jure.JurEname))
            {
                _MsgBox.Show("标识名不能为空", AlertTypes.Info);
                return;
            }

            bool IsHave =false;
            foreach (var item in JurStandardList)
            {
                if (item.JurName == Ext_Jure.JurName || item.JurEname==Ext_Jure.JurEname)
                {
                    IsHave = true;
                    break;
                }
            }
            if (IsHave)
            {
                _MsgBox.Show($"{Ext_Jure.JurName}权限名在或标识名在标准权限中存在，或请从标准权限中添加。", AlertTypes.Info);
                return;
            }

            IsHave = false;
            foreach (var item in MenuJure)
            {
                if (item.JurName == Ext_Jure.JurName || item.JurEname == Ext_Jure.JurEname ||
                    item.ID==Ext_Jure.ID || item.SNO==Ext_Jure.SNO)
                {
                    IsHave = true;
                    break;
                }
            }
            if (IsHave)
            {
                _MsgBox.Show($"ID、权限名、标识名、序号在已定义权限中存在。", AlertTypes.Info);
                return;
            }
            try
            {
                Me_jure_num mejure = new Me_jure_num();
                mejure.ID = Ext_Jure.ID;
                mejure.SNO = Ext_Jure.SNO;
                mejure.JurName = Ext_Jure.JurName;
                mejure.JurEname = Ext_Jure.JurEname;
                MenuJure.Add(mejure);

                MenuJure = MenuJure.OrderBy(i => i.SNO).ToList();
                this.MenuItem.JurDef = EormFun.ToJSON(MenuJure);

                UpJur();

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }
    }
}
