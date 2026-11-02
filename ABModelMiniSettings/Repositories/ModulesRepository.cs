#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using AB.ModelMini.Settings.Entity.Models;

namespace AB.ModelMini.Settings
{
    public class ModulesRepository : GenericLinqDataRepository<set_modules, ABModelMiniSettings>
    {
        public ModulesRepository() : base() { }
    }
}
