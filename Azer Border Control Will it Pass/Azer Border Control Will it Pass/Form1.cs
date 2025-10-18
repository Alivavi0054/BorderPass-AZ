using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Azer_Border_Control_Will_it_Pass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // --- Keyword lists for detection ---
        private readonly string[] prohibitedKeywords = new[]
        {
            "weapon","gun","firearm","ammo","ammunition","explosive","grenade","bomb",
            "knife","switchblade","taser","pepper spray","silencer"
        };

        private readonly string[] restrictedKeywords = new[]
        {
            "battery","li-ion","lithium","battery pack","power bank",
            "liquid","aerosol","gasoline","alcohol","solvent",
            "radioactive","chemical","pesticide"
        };

        private readonly string[] medicalKeywords = new[]
        {
            "vaccine","insulin","prescription","medication","drug"
        };

        private readonly string[] currencyKeywords = new[] { "banknote", "cash" };

        private IEnumerable<string> Tokens(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) yield break;
            var tokens = Regex.Split(text.ToLowerInvariant(), @"\W+");
            foreach (var t in tokens) if (!string.IsNullOrWhiteSpace(t)) yield return t;
        }

        // Detector logic
        private (bool blocked, List<string> reasons) DetectUnsafe(
            string itemName, string material, string description, int quantity, decimal totalValue)
        {
            var reasons = new List<string>();
            string allText = $"{itemName} {material} {description}".ToLowerInvariant();

            foreach (var pk in prohibitedKeywords)
                if (allText.Contains(pk))
                    reasons.Add($"Prohibited item keyword detected: \"{pk}\" — banned for transport.");

            foreach (var rk in restrictedKeywords)
                if (allText.Contains(rk))
                    reasons.Add($"Restricted/hazardous keyword: \"{rk}\" — may need special declaration and cannot be transported normally.");

            foreach (var mk in medicalKeywords)
                if (allText.Contains(mk))
                    reasons.Add($"Medical/prescription keyword: \"{mk}\" — transport may require permits.");

            foreach (var ck in currencyKeywords)
                if (allText.Contains(ck))
                    reasons.Add($"Currency or cash-like item detected: \"{ck}\" — often restricted.");

            if (quantity > 20)
                reasons.Add($"High quantity ({quantity}) suggests commercial intent — check import rules.");

            if (totalValue > 1000)
                reasons.Add($"High total value ({totalValue:0.00} ₼) — likely to trigger customs inspection.");

            if (Regex.IsMatch(allText, @"\bstrong magnet\b|\bpowerful magnet\b"))
                reasons.Add("Strong magnet wording detected — magnets may require special shipping rules.");

            if (reasons.Count == 0)
                reasons.Add("No immediate problems detected for standard personal shipments (text-based check).");

            bool hasProhibited = reasons.Exists(r => r.Contains("Prohibited item keyword"));
            bool hasHighRisk = reasons.Exists(r => r.Contains("hazardous") || r.Contains("High total value") || r.Contains("High quantity") || r.Contains("Strong magnet") || r.Contains("medical"));

            bool blocked = hasProhibited || (chkBlockTransport.Checked && (hasHighRisk || reasons.Exists(r => r.Contains("Restricted"))));

            return (blocked, reasons);
        }

        // Button click event
        private void btnCheck_Click(object sender, EventArgs e)
        {
            string item = txtItemName.Text.Trim();
            string material = txtMaterial.Text.Trim();
            string description = txtDescription.Text.Trim();
            int quantity = (int)numQuantity.Value;
            decimal unitPrice = numValue.Value;
            decimal totalValue = unitPrice * quantity;

            if (string.IsNullOrWhiteSpace(item) || string.IsNullOrWhiteSpace(material))
            {
                MessageBox.Show("Please fill in all fields (Item Name and Material).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (blocked, reasons) = DetectUnsafe(item, material, description, quantity, totalValue);

            var sb = new StringBuilder();
            sb.AppendLine(blocked ? "🚫 Transport BLOCKED by detector." : "✅ Transport allowed by detector (subject to real customs).");
            sb.AppendLine();
            sb.AppendLine("Detector reasons:");
            foreach (var r in reasons) sb.AppendLine($"- {r}");
            sb.AppendLine();
            sb.AppendLine("📦 Customs Declaration Example:");
            sb.AppendLine($"Description: {item} (non-electronic, {material}, includes small built-in magnetic ring for MagSafe attachment)");
            sb.AppendLine($"Category: Mobile phone accessories / protective covers");
            sb.AppendLine($"Quantity: {quantity}");
            sb.AppendLine($"Total Value: {totalValue:0.00} ₼");
            sb.AppendLine($"Purpose: Personal use (non-commercial)");
            sb.AppendLine($"HS Code: 3926.90");

            txtResult.Text = sb.ToString();

            if (blocked)
            {
                MessageBox.Show("This item is flagged and blocked from being transported by the app detector. Check reasons before proceeding.",
                    "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    }
}
