using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs
{
    public class ChartDataset
    {
        public string Label { get; set; }
        public string[] Data { get; set; }
        public string BorderColor { get; set; }
        public object BackgroundColor { get; set; }
    }
}
