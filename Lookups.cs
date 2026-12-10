using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Expensoo
{
    public static class Lookups
    {
        public static readonly string[] PaymentMethods = {
            "Cash", "UPI", "Debit Card", "Credit Card", "Net Banking", "Wallet"
        };

        private static readonly string[] IncomeFallback = {
            "Salary", "Business", "Freelancing", "Interest", "Other Income"
        };

        private static readonly string[] ExpenseFallback = {
            "Food", "Shopping", "Travelling", "Transportation", "Electricity",
            "Mobile Recharge", "Rent", "Education", "Medical", "Entertainment",
            "Groceries", "Bills", "Other"
        };

        public static void BindPayments(DropDownList list, bool includeBlank)
        {
            list.Items.Clear();
            if (includeBlank)
                list.Items.Add(new ListItem("Select payment method", ""));
            foreach (string method in PaymentMethods)
                list.Items.Add(method);
        }

        public static void BindCategories(DropDownList list, string type, string placeholder)
        {
            list.Items.Clear();
            list.Items.Add(new ListItem(placeholder, ""));
            List<string> names;
            try
            {
                names = FinanceRepository.GetCategories(type);
            }
            catch
            {
                names = new List<string>();
            }

            if (names.Count == 0)
            {
                string[] fallback = type == "Income" ? IncomeFallback : ExpenseFallback;
                names.AddRange(fallback);
            }

            foreach (string name in names)
                list.Items.Add(name);
        }

        public static void Select(DropDownList list, string value)
        {
            ListItem item = list.Items.FindByValue(value);
            if (item != null)
                list.SelectedValue = value;
        }
    }
}
