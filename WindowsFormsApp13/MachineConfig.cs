using System.Collections.Generic;

namespace WindowsFormsApp13
{
    internal class MachineConfig
    {
        public IEnumerable<object> MachineGroups { get; internal set; }
        public IEnumerable<object> Machines { get; internal set; }
    }
}