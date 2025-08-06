
namespace WindowsFormsApp13
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvMachines = new System.Windows.Forms.DataGridView();
            this.dgvMachineGroups = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineGroups)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMachines
            // 
            this.dgvMachines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachines.Location = new System.Drawing.Point(123, 12);
            this.dgvMachines.Name = "dgvMachines";
            this.dgvMachines.RowTemplate.Height = 23;
            this.dgvMachines.Size = new System.Drawing.Size(428, 198);
            this.dgvMachines.TabIndex = 0;
            this.dgvMachines.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMachines_CellContentClick);
            // 
            // dgvMachineGroups
            // 
            this.dgvMachineGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachineGroups.Location = new System.Drawing.Point(123, 231);
            this.dgvMachineGroups.Name = "dgvMachineGroups";
            this.dgvMachineGroups.RowTemplate.Height = 23;
            this.dgvMachineGroups.Size = new System.Drawing.Size(428, 166);
            this.dgvMachineGroups.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvMachineGroups);
            this.Controls.Add(this.dgvMachines);
            this.Name = "MainForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachineGroups)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMachines;
        private System.Windows.Forms.DataGridView dgvMachineGroups;
    }
}

