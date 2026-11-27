namespace OzzCodeGen.CodeEngines.AspNetMvc.Templates
{
    public partial class MvcPartialPager : AbstractMvcView
    {
        public MvcPartialPager(AspNetMvcEntitySetting entity) : base(entity) { }

        public static string ViewName = "_PagerPartial";
        public static string DefaultFileName = ViewName + ".cshtml";

        public override string GetDefaultFileName()
        {
            return DefaultFileName;
        }
    }
}
