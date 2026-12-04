# Assessment 3 Task 4 GUI Wireframes (Basic)

## 1) Main Dashboard (`Form1`)

```text
+--------------------------------------------------------------------------------+
| BankSprint - Staff Dashboard                                                   |
+--------------------------------------------------------------------------------+
| Customer: [Current Customer / Selection]      [Customer Management] [Transfer] |
|                                                                                |
| Account: [Account ComboBox v]                                                |
| Amount : [____________] [Deposit] [Withdraw] [Interest]                       |
|                                                                                |
| Balance: $0.00                                                                 |
| Last Status: [..............................................................]  |
|                                                                                |
| Transaction History                                                            |
| +--------------------------------------------------------------------------+   |
| | listHistory                                                               |   |
| +--------------------------------------------------------------------------+   |
+--------------------------------------------------------------------------------+
```

## 2) Customer Management (`CustomerForm`)

```text
+------------------------------------------------------------------------------------------------+
| Customer Management                                                                            |
+------------------------------------------------------------------------------------------------+
| Customer Number: [______]   Name: [____________________]   Contact: [____________________]    |
| [Add Customer] [Update Customer] [Delete Customer] [Clear Fields]                              |
|                                                                                                |
| Customers                                                                                       |
| +--------------------------------------------------------------------------------------------+ |
| | DataGridView: CustomerNumber | Name | ContactDetails                                       | |
| +--------------------------------------------------------------------------------------------+ |
|                                                                                                |
| Accounts for Selected Customer                                                                 |
| +--------------------------------------------------------------------------------------------+ |
| | DataGridView: AccountId | AccountName | Type | Balance                                      | |
| +--------------------------------------------------------------------------------------------+ |
| Type:[Everyday/Investment/Omni v] Name:[___________] Opening Balance:[_______]               |
| Rate:[____] Overdraft:[____] Fee:[____]                                                        |
| [Add Account] [Delete Account]                                                                 |
+------------------------------------------------------------------------------------------------+
```

## 3) Transfer Form (`TransferForm`)

```text
+--------------------------------------------------------------------------------+
| Transfer Funds                                                                 |
+--------------------------------------------------------------------------------+
| Customer Number: [Customer ComboBox v]                                         |
| Source Account : [Source ComboBox v]                                           |
| Destination   : [Destination ComboBox v]                                       |
| Amount        : [______________]                                                |
|                                                                                |
| [Transfer] [Clear]                                                             |
|                                                                                |
| Message: [Success / Validation / Error output]                                 |
+--------------------------------------------------------------------------------+
```

## UX Notes
- Source and destination account dropdowns are repopulated whenever customer changes.
- Destination list excludes the currently selected source account when possible.
- Errors are shown with clear messages and icon dialogs.
- Transfer logic is delegated to `CustomerController` only.
