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
    public class ApplicationsRepository : GenericLinqDataRepository<set_application, ABModelMiniSettings>
    {
        public ApplicationsRepository() : base() { }
    }
}
