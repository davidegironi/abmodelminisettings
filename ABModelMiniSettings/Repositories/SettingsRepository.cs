#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using AB.ModelMini.Settings.Entity;

namespace AB.ModelMini.Settings
{
    public class SettingsRepository : GenericLinqDataRepository<set_setting, ABModelMiniSettings>
    {
        public SettingsRepository() : base() { }
    }
}
