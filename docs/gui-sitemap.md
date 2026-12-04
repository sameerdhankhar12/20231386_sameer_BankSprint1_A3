# Assessment 3 Task 4 GUI Sitemap

## Entry Point
- **Form1 (Main Dashboard)**
  - Shows account operations area (existing)
  - Provides navigation for staff workflows

## Primary Navigation from Main Dashboard
- **Customer Management** -> `CustomerForm`
- **Transfer Funds** -> `TransferForm`

## Customer Management (`CustomerForm`)
- Customer CRUD section
  - Add customer
  - Update customer
  - Delete customer
  - View customer list
- Customer accounts section (for selected customer)
  - View associated accounts
  - Add account (Everyday / Investment / Omni)
  - Delete selected account

## Transfer Funds (`TransferForm`)
- Customer selector
- Source account selector (accounts of selected customer only)
- Destination account selector (accounts of selected customer only)
- Transfer amount input
- Transfer action button
- Message area (success/error)

## Data/Logic Routing
- All customer operations -> `CustomerController`
- Transfer execution -> `CustomerController.TransferBetweenCustomerAccounts(...)`
- Account rules remain in existing model classes (`EverydayAccount`, `InvestmentAccount`, `OmniAccount`)
