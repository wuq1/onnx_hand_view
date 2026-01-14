using System;
using System.Reflection;
using Grasshopper2.UI;
using Grasshopper2.UI.Icon;

namespace view
{
    public sealed class viewPluginInfo : Grasshopper2.Framework.Plugin
    {
        static T GetAttribute<T>() where T : Attribute => typeof(viewPluginInfo).Assembly.GetCustomAttribute<T>();

        public viewPluginInfo()
          : base(new Guid("be3ead5a-ce71-49cb-ac29-b75b41161d9a"),
                 new Nomen(
                    GetAttribute<AssemblyTitleAttribute>()?.Title,
                    GetAttribute<AssemblyDescriptionAttribute>()?.Description),
                 typeof(viewPluginInfo).Assembly.GetName().Version)
        {
            Icon = AbstractIcon.FromResource("viewPlugin", typeof(viewPluginInfo));
        }

        public override string Author => GetAttribute<AssemblyCompanyAttribute>()?.Company;

        public override sealed IIcon Icon { get; }

        public override sealed string Copyright => GetAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? base.Copyright;

        // public override sealed string Website => "https://mywebsite.example.com";

        // public override sealed string Contact => "myemail@example.com";

        // public override sealed string LicenceAgreement => "license or URL";

    }
}