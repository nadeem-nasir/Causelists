using System;
using System.Collections.Generic;
using System.Text;

namespace Causelists.Common.DTO
{
    /// <summary>
    /// helper class for select list. using in multiselect component from primeng
    /// </summary>
   public class SelectItem
    {
        public string Label { get; set; }
        public string value { get; set; }
    }

    public class SelectedSelectItem
    {
        public string value { get; set; }
    }
}
