# Azerbaijan Border Control — Will It Pass?

![Azerbaijan Border Control](docs/banner.png)

A **Windows Forms (C# / .NET Framework 4.7.2)** desktop utility that screens personal shipment descriptions against common prohibited, restricted, hazardous, medical, and commercial-threshold rules — and generates a formatted customs declaration example.

---

## What it checks

| Check Category | Examples & Thresholds |
| :--- | :--- |
| **Prohibited items** | Weapons, firearms, ammunition, explosives, knives, tasers, pepper spray — automatically flagged and blocked. |
| **Restricted / hazardous** | Lithium-ion batteries, power banks, liquids, aerosols, flammable fuels, chemicals, and strong magnets. |
| **Medical & currency** | Prescription medications, insulin, vaccines, banknotes, and cash-like items. |
| **Quantity & value limits** | Flags quantities above **20 units** (commercial intent) and total values above **1,000 ₼ (AZN)** for likely customs inspection. |
| **Declaration helper** | Outputs a structured customs declaration summary (description, category, quantity, total value in AZN, and sample HS code). |

> **Disclaimer:** This is an educational/personal text-based screening tool and is not an official State Customs Committee of Azerbaijan service. Always verify current import regulations before shipping.

---

## Getting started

### Requirements

- Windows 10/11
- Visual Studio with the **.NET desktop development** workload (.NET Framework 4.7.2)

### Run locally

1. Clone the repository:
   ```sh
   git clone https://github.com/Alivavi0054/Azerbaijan-Border-Control-Will-it-Pass.git
   ```
2. Open `Azer Border Control Will it Pass/Azer Border Control Will it Pass.sln` in Visual Studio.
3. Press **F5** (Start) to build and launch the app.

---

## License

This project is licensed under the [MIT License](LICENSE).
