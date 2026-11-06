#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using System;
#if NETFRAMEWORK
using AB.ModelMini.Settings.Model.Entity;
#else
using AB.ModelMini.Settings.Model.Entity.Context;
#endif

namespace AB.ModelMini.Settings
{
    public class ABModelMiniSettings : GenericLinqDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; protected set; }
        public ModulesRepository Modules { get; protected set; }
        public SettingsRepository Settings { get; protected set; }
        public SettingsValuesRepository SettingsValues { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        public ABModelMiniSettings()
        {
            Type contextType = typeof(setContext);
            object[] contextParameters = new object[] { };

            Initialize(contextType, contextParameters);
        }
    }
}
