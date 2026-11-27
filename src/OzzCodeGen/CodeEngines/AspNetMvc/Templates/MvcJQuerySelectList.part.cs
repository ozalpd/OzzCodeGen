using OzzCodeGen.Definitions;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OzzCodeGen.CodeEngines.AspNetMvc.Templates
{
    public partial class MvcJQuerySelectList
    {
        public MvcJQuerySelectList(AspNetMvcEntitySetting entity, AspNetMvcPropertySetting fKeyProperty)
            : base(entity, fKeyProperty)
        { }

        public override string GetDefaultFileName()
        {
            return "_Select" + Entity.Name + "By" + FKeyProperty.Name + ".cshtml";
        }

        public override string GetDefaultFilePath()
        {
            var folder = RelatedEntity == null ? "IHas" + Entity.Name : RelatedEntity.ControllerName;
            return Path.Combine(CodeEngine.SnippetsDir, folder, GetDefaultFileName());
        }
    }
}
