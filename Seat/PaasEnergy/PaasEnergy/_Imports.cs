global using EntityOrm;
global using EntityOrm.DB;
global using EntityOrm.Sys;
global using EntityOrm.Extensions;
global using EnergyAssembly;
global using BootstrapBlazor.Components;
global using EnergyAssembly.Entity;
global using EnergyAssembly.Fun;
global using EnergyAssembly.Components;
global using System.ComponentModel.DataAnnotations.Schema;
global using PaasEnergy.Extensions;
global using Microsoft.Extensions.Localization;
global using System.Diagnostics.CodeAnalysis;
global using Microsoft.AspNetCore.Components;

global using Blazor.ECharts.Options.Enum;
global using Blazor.ECharts.Options;

#region 注入引用
//[Inject]
//[NotNull]
//protected DialogService? _DialogService { get; set; }

///// <summary>
///// Redis数据库操作对象
///// </summary>
//[Inject] protected RedisDB _RedisDB { get; set; }

///// <summary>
///// Mongodb数据库管理对象
///// </summary>
//[Inject] protected MongodbMg _MongodbMg { get; set; }

///// <summary>
///// 常用JS功能调用
///// </summary>
//[Inject]
//protected ExampleJsInterop? _JsInterop { get; set; }
#endregion 注入引用