using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace WindowsFormsApp13
{
    public partial class MainForm : Form
    {
        private BindingList<MachineGroup> _machineGroups;
        private BindingList<Machine> _machines;
        private string _configFilePath = Path.Combine(Application.StartupPath, "Config", "MachineConfig.xml");

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGrids();
            LoadData();
        }

        private void InitializeDataGrids()
        {
            // 机器组DataGridView
            dgvMachineGroups.AutoGenerateColumns = false;
            dgvMachineGroups.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", ReadOnly = true });
            dgvMachineGroups.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "组名称", DataPropertyName = "Name" });
            dgvMachineGroups.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "Type",
                HeaderText = "类型",
                DataPropertyName = "Type",
                Items = { "SM1800/2500/2600/5500", "SM6000/8000" }
            });

            // 机器DataGridView
            dgvMachines.AutoGenerateColumns = false;
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", ReadOnly = true });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "机器名称", DataPropertyName = "Name" });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Number", HeaderText = "机器编号", DataPropertyName = "Number" });
            dgvMachines.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "GroupId",
                HeaderText = "机器组",
                DataPropertyName = "GroupId",
                DisplayMember = "DisplayText",
                ValueMember = "Id"
            });

            // 绑定数据源
            _machineGroups = new BindingList<MachineGroup>();
            _machines = new BindingList<Machine>();
            dgvMachineGroups.DataSource = _machineGroups;
            dgvMachines.DataSource = _machines;

            // 为机器组的ComboBox列设置数据源
            var groupColumn = (DataGridViewComboBoxColumn)dgvMachines.Columns["GroupId"];
            groupColumn.DataSource = _machineGroups;
            groupColumn.DisplayMember = "DisplayText";
            groupColumn.ValueMember = "Id";

            // 添加右键菜单
            dgvMachineGroups.ContextMenuStrip = new ContextMenuStrip();
            dgvMachineGroups.ContextMenuStrip.Items.Add("添加", null, (s, e) => AddMachineGroup());
            dgvMachineGroups.ContextMenuStrip.Items.Add("编辑", null, (s, e) => EditMachineGroup());
            dgvMachineGroups.ContextMenuStrip.Items.Add("删除", null, (s, e) => DeleteMachineGroup());

            dgvMachines.ContextMenuStrip = new ContextMenuStrip();
            dgvMachines.ContextMenuStrip.Items.Add("添加", null, (s, e) => AddMachine());
            dgvMachines.ContextMenuStrip.Items.Add("编辑", null, (s, e) => EditMachine());
            dgvMachines.ContextMenuStrip.Items.Add("删除", null, (s, e) => DeleteMachine());
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    var serializer = new XmlSerializer(typeof(MachineConfig));
                    using (var reader = XmlReader.Create(_configFilePath))
                    {
                        var config = (MachineConfig)serializer.Deserialize(reader);
                        _machineGroups.Clear();
                        foreach (var group in config.MachineGroups)
                            _machineGroups.Add((MachineGroup)group);
                        _machines.Clear();
                        foreach (object machine in config.Machines)
                            _machines.Add((Machine)machine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败: {ex.Message}");
            }
        }

        private void SaveData()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_configFilePath));
                var config = new MachineConfig
                {
                    MachineGroups = _machineGroups.ToList(),
                    Machines = _machines.ToList()
                };
                var serializer = new XmlSerializer(typeof(MachineConfig));
                using (var writer = XmlWriter.Create(_configFilePath, new XmlWriterSettings { Indent = true }))
                {
                    serializer.Serialize(writer, config);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存数据失败: {ex.Message}");
            }
        }

        private void AddMachineGroup()
        {
            var nextId = _machineGroups.Count > 0 ? _machineGroups.Max(g => g.Id) + 1 : 1;
            var group = new MachineGroup { Id = nextId, Name = "新组", Type = "SM6000/8000" };
            _machineGroups.Add(group);
            dgvMachineGroups.CurrentCell = dgvMachineGroups.Rows[dgvMachineGroups.Rows.Count - 1].Cells["Name"];
            dgvMachineGroups.BeginEdit(true);
        }

        private void EditMachineGroup()
        {
            if (dgvMachineGroups.CurrentRow == null) return;
            dgvMachineGroups.BeginEdit(true);
        }

        private void DeleteMachineGroup()
        {
            if (dgvMachineGroups.CurrentRow == null) return;
            var group = (MachineGroup)dgvMachineGroups.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"确定要删除机器组 '{group.Name}' 吗？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // 检查是否有机器属于该组
                if (_machines.Any(m => m.GroupId == group.Id))
                {
                    MessageBox.Show("该机器组下还有机器，不能删除。");
                    return;
                }
                _machineGroups.Remove(group);
            }
        }

        private void AddMachine()
        {
            var nextId = _machines.Count > 0 ? _machines.Max(m => m.Id) + 1 : 1;
            var machine = new Machine { Id = nextId, Name = "新机器", Number = 0, GroupId = _machineGroups.FirstOrDefault()?.Id ?? 0 };
            _machines.Add(machine);
            dgvMachines.CurrentCell = dgvMachines.Rows[dgvMachines.Rows.Count - 1].Cells["Name"];
            dgvMachines.BeginEdit(true);
        }

        private void EditMachine()
        {
            if (dgvMachines.CurrentRow == null) return;
            dgvMachines.BeginEdit(true);
        }

        private void DeleteMachine()
        {
            if (dgvMachines.CurrentRow == null) return;
            var machine = (Machine)dgvMachines.CurrentRow.DataBoundItem;
            if (MessageBox.Show($"确定要删除机器 '{machine.Name}' 吗？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _machines.Remove(machine);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveData();
            base.OnFormClosing(e);
        }

        private void dgvMachines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
