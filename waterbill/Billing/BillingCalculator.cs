using System;

namespace waterbill
{
    public enum CustomerType
    {
        Household,
        Administrative,
        Production,
        Business
    }

    public static class BillingCalculator
    {
        // Prices in VND per m3 (integers in VND)
        private const double HH_TIER1 = 5973;   // up to 10
        private const double HH_TIER2 = 7052;   // 10-20
        private const double HH_TIER3 = 8699;   // 20-30
        private const double HH_TIER4 = 15929;  // over 30

        private const double ADMIN_PRICE = 9955;
        private const double PRODUCTION_PRICE = 11615;
        private const double BUSINESS_PRICE = 22068;

        // Environment protection fees are fixed per customer (not per m3) as noted
        private const double HH_ENV = 597.3;
        private const double HH_ENV_TIER2 = 705.2; // not used per note but included if needed
        private const double HH_ENV_TIER3 = 866.9;
        private const double HH_ENV_TIER4 = 1592.9;

        private const double ADMIN_ENV = 995.5;
        private const double PRODUCTION_ENV = 1161.5;
        private const double BUSINESS_ENV = 2206.8;

        public static double CalculateTotal(double cubicMeters, CustomerType type)
        {
            if (cubicMeters < 0) throw new ArgumentOutOfRangeException(nameof(cubicMeters));

            double usageCharge = 0.0;
            double envFee = 0.0;

            switch (type)
            {
                case CustomerType.Household:
                    usageCharge = CalculateHouseholdUsageCharge(cubicMeters);
                    envFee = HH_ENV; // per note: environment protection fees are fixed, do not vary by quantity
                    break;
                case CustomerType.Administrative:
                    usageCharge = cubicMeters * ADMIN_PRICE;
                    envFee = ADMIN_ENV;
                    break;
                case CustomerType.Production:
                    usageCharge = cubicMeters * PRODUCTION_PRICE;
                    envFee = PRODUCTION_ENV;
                    break;
                case CustomerType.Business:
                    usageCharge = cubicMeters * BUSINESS_PRICE;
                    envFee = BUSINESS_ENV;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type));
            }

            return usageCharge + envFee;
        }

        private static double CalculateHouseholdUsageCharge(double m3)
        {
            double remaining = m3;
            double charge = 0.0;

            // Tier 1: up to 10
            double take = Math.Min(remaining, 10);
            charge += take * HH_TIER1;
            remaining -= take;
            if (remaining <= 0) return charge;

            // Tier 2: next 10 (10-20)
            take = Math.Min(remaining, 10);
            charge += take * HH_TIER2;
            remaining -= take;
            if (remaining <= 0) return charge;

            // Tier 3: next 10 (20-30)
            take = Math.Min(remaining, 10);
            charge += take * HH_TIER3;
            remaining -= take;
            if (remaining <= 0) return charge;

            // Tier 4: over 30
            charge += remaining * HH_TIER4;

            return charge;
        }
    }
}
