#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.LinqData.Model;
using AB.ModelMini.Settings.Entity.Context;
using System;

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
        /// <param name="connectionString"></param>
        public ABModelMiniSettings(string connectionString)
        {
            Type contextType = typeof(abs_setEntitiesContext);
            object[] contextParameters = new object[] { connectionString };

            Initialize(contextType, contextParameters);
        }
    }
}
