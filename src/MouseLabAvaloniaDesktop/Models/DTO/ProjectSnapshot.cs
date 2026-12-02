using System;
using System.Collections.Generic;
using System.Text;

namespace MouseLabAvaloniaDesktop.Models.DTO
{
    public class ProjectSnapshot
    {
        public UiSettingsDto? UiSettings { get; set; }

        public ModelingSettingsDto? ModelingSettings { get; set; }

        public WorktopDto? Worktop { get; set; }

        public string? DockLayout { get; set; }

        public MouseDto? Mouse { get; set; }
    }
}
