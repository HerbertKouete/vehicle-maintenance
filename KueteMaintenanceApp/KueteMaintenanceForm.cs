using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KueteMaintenanceApp
{
    public sealed class KueteMaintenanceForm : Form
    {
        private readonly TextBox vehicle = new TextBox
        {
            Name = "KueteVehicle", AccessibleName = "KueteVehicle", Dock = DockStyle.Fill
        };
        private readonly TextBox cost = new TextBox
        {
            Name = "KueteCost", AccessibleName = "KueteCost", Dock = DockStyle.Fill
        };
        private readonly TextBox status = new TextBox
        {
            Name = "KueteStatus", AccessibleName = "KueteStatus", Dock = DockStyle.Fill,
            ReadOnly = true
        };
        private readonly ListBox records = new ListBox
        {
            Name = "KueteRecords", AccessibleName = "KueteRecords", Dock = DockStyle.Fill
        };

        public KueteMaintenanceForm()
        {
            Name = "KueteMaintenanceForm";
            Text = "Kuete Vehicle Maintenance";
            ClientSize = new Size(540, 335);
            StartPosition = FormStartPosition.CenterScreen;

            var fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2,
                RowCount = 6
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 5; i++)
                fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            AddField(fields, 0, "Vehicle number", vehicle);
            AddField(fields, 1, "Cost (e.g. 50.00)", cost);

            var reset = new Button { Name = "KueteReset", Text = "Reset", AutoSize = true };
            var save = new Button { Name = "KueteSave", Text = "Add record", AutoSize = true };
            reset.Click += (sender, args) =>
            {
                vehicle.Clear();
                cost.Clear();
                status.Clear();
                records.Items.Clear();
                vehicle.Focus();
            };
            save.Click += (sender, args) => SaveRecord();
            fields.Controls.Add(reset, 0, 2);
            fields.Controls.Add(save, 1, 2);
            AddField(fields, 3, "Result", status);
            AddField(fields, 5, "Session records", records);
            Controls.Add(fields);
        }

        private static void AddField(TableLayoutPanel fields, int row, string text, Control input)
        {
            fields.Controls.Add(new Label { Text = text, AutoSize = true }, 0, row);
            fields.Controls.Add(input, 1, row);
        }

        private void SaveRecord()
        {
            string result = KueteMaintenanceRules.Validate(vehicle.Text, cost.Text, out decimal amount);
            if (result == KueteMaintenanceRules.Saved)
                records.Items.Add(vehicle.Text.Trim() + " | " + amount.ToString("0.00", CultureInfo.InvariantCulture));
            status.Text = result;
        }
    }
}
