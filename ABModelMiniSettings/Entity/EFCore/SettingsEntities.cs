using System.Collections.Generic;

namespace AB.ModelMini.Settings.Entity
{
    public partial class set_application
    {
        public set_application()
        {
            set_modules = new HashSet<set_module>();
        }

        public int applications_id { get; set; }
        public string applications_name { get; set; }
        public virtual ICollection<set_module> set_modules { get; set; }
    }

    public partial class set_settingsvalue
    {
        public int settingsvalues_id { get; set; }
        public int settings_id { get; set; }
        public int? users_id { get; set; }
        public string settingsvalues_value { get; set; }
        public string settingsvalues_notes { get; set; }
        public string settingsvalues_logusername { get; set; }
        public virtual set_setting set_setting { get; set; }
    }

    public partial class set_module
    {
        public set_module()
        {
            set_settings = new HashSet<set_setting>();
        }

        public int modules_id { get; set; }
        public int applications_id { get; set; }
        public string modules_name { get; set; }
        public virtual ICollection<set_setting> set_settings { get; set; }
        public virtual set_application set_application { get; set; }
    }

    public partial class set_setting
    {
        public set_setting()
        {
            set_settingsvalues = new HashSet<set_settingsvalue>();
        }

        public int settings_id { get; set; }
        public int modules_id { get; set; }
        public string settings_name { get; set; }
        public string settings_description { get; set; }
        public virtual ICollection<set_settingsvalue> set_settingsvalues { get; set; }
        public virtual set_module set_module { get; set; }
    }
}
