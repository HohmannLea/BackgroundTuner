using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackgroundTuner.Core.Models
{
    public class CalculationHistory
    {
        public DateTime _lastUpdate { get; set; }
        public List<HistoryEntry> _historyEntries { get; set; } = new List<HistoryEntry>();
    }

    public class HistoryEntry
    {
        public DateTime _timeStamp { get; set; }
        public List<LineSnapshot> _lineSummary { get; set; } = new List<LineSnapshot>();
    }

    public class LineSnapshot
    {
        public string _name { get; set; }
        public Boolean _hasSensorBoost { get; set; }
        public double? _masterDriftIntensity { get; set; }
        public double? _currentDriftIntensity { get; set; }
        public double? _masterBlankIntensity { get; set; }
        public double? _currentBlankIntensity { get; set; }
        public double? _theoBGFactorOld { get; set; }
        public double? _correctedBGFactor { get; set; }
    }
}
