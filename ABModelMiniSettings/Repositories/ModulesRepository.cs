#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
#if NETFRAMEWORK
using AB.ModelMini.Settings.Model.Entity;
#else
using AB.ModelMini.Settings.Model.Entity.Models;
#endif

namespace AB.ModelMini.Settings
{
    public class ModulesRepository : GenericLinqDataRepository<set_modules, ABModelMiniSettings>
    {
        public ModulesRepository() : base() { }
    }
}
