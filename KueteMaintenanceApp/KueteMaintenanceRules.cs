using System.Globalization;

namespace KueteMaintenanceApp
{
    public static class KueteMaintenanceRules
    {
        public const string Saved = "Saved";
        public const string MissingVehicle = "Enter a vehicle number";
        public const string InvalidCost = "Enter a positive cost";

        public static string Validate(string vehicleNumber, string costText, out decimal cost)
        {
            cost = 0;
            if (string.IsNullOrWhiteSpace(vehicleNumber))
                return MissingVehicle;

            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse((costText ?? string.Empty).Trim(), style, CultureInfo.InvariantCulture, out cost)
                || cost <= 0)
                return InvalidCost;

            return Saved;
        }
    }
}
