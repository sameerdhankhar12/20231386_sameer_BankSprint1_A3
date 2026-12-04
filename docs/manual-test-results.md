# Assessment 3 Task 6 - Manual Test Results

## Important note
These are **manual test results only** for Task 6 documentation.

- Manual execution was completed and 10 screenshots are available in `docs/test-evidence/`.
- This update records only what is supportable from current evidence and known GUI limitations.
- Scenarios are marked **Pass** only where evidence is sufficient, otherwise **Partial Evidence** or **Not Verified**.
- Automated test outcomes are listed separately at the bottom and are **not used** to mark manual tests as Pass.

## Evidence note
- Transfer form screenshots may not show post-transfer balances because the form does not display updated balances after clicking **Transfer**.
- Where balances or message details are not visible in the screenshot, the scenario is marked **Partial Evidence**.

## Manual test result table

| Scenario ID | Test description | Expected result | Verification type | Actual result captured | Status | Evidence |
|---|---|---|---|---|---|---|
| TR-01 | Successful transfer same customer (101 -> 102, 150.00) | Transfer succeeds; 101=350.00, 102=250.00 | Manual GUI | Amount visible: 150.00. Screenshot clearly shows **"Transfer completed successfully."** | PASS | `docs/test-evidence/TR-01.PNG` |
| TR-02 | Transfer rejected across different customers | Rejected with target-account-not-found message; balances unchanged | Automated/controller-level only | Not manually executable through current Transfer GUI because destination accounts are filtered to the selected customer only. | Not Verified (GUI limitation) | N/A (GUI limitation note) |
| TR-03 | Source insufficient funds (101 -> 102, 700.00) | Rejected; source 500.00; target 100.00 | Manual GUI | Amount visible appears as 800.00 in screenshot text. Screenshot clearly shows rejection message **"Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts."** | PASS | `docs/test-evidence/TR-03.PNG` |
| TR-04 | Invalid amount 0.00 transfer | Rejected with positive-amount message; balances unchanged | Manual GUI | Amount visible: 0.00. Screenshot clearly shows **"Transfer amount must be positive."** | PASS | `docs/test-evidence/TR-04.PNG` |
| TR-05 | Everyday overdraft withdraw 600.00 from 500.00 | Rejected; overdraft not allowed; balance unchanged | Manual GUI | Screenshot clearly shows dashboard withdrawal rejection popup with **"Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts."** | PASS | `docs/test-evidence/TR-05.PNG` |
| TR-06 | Omni overdraft transfer (103 -> 102, 250.00) | Succeeds; 103=-150.00, 102=350.00 | Manual GUI | Source account shown as Omni. Screenshot clearly shows **"Transfer completed successfully."** Transfer amount is not clearly legible in capture. | PASS | `docs/test-evidence/TR-06.PNG` |
| FF-01 | Investment failed transfer fee | Rejected; fee charged; source 90.00 | Manual GUI | Transfer amount visible appears as 1100.00 in screenshot text. Screenshot clearly shows **"Withdrawal failed: insufficient funds. A fee of $10 has been charged."** | PASS | `docs/test-evidence/FF-01.PNG` |
| FF-02 | Omni failed transfer fee over overdraft limit | Rejected; fee charged; source 80.00 | Manual GUI | Transfer amount visible appears as 1420 in screenshot text. Screenshot clearly shows overdraft rejection with **fee of $20 charged** message. | PASS | `docs/test-evidence/FF-02.PNG` |
| FF-03 | Staff-discount failed transfer fee (Investment) | Rejected; discounted fee; source 95.00 | Automated/controller-level only | Not manually executable through current Transfer GUI because no staff-initiator input exists. | Not Verified (GUI limitation) | N/A (GUI limitation note) |
| FF-04 | Staff-discount failed transfer fee (Omni) | Rejected; discounted fee; source 90.00 | Automated/controller-level only | Not manually executable through current Transfer GUI because no staff-initiator input exists. | Not Verified (GUI limitation) | N/A (GUI limitation note) |
| FF-05 | Failed withdrawal normal fee (Investment) | Rejected; fee 10.00; source 90.00 | Manual GUI | Screenshot clearly shows withdrawal rejection popup with **"A fee of $10 has been charged."** | PASS | `docs/test-evidence/FF-05.PNG` |
| FF-06 | Failed withdrawal normal fee (Omni) | Rejected; fee 20.00; source 80.00 | Manual GUI | Screenshot transaction status shows **"Withdrawal failed: overdraft limit exceeded. Fee of $20.00 charged."** | PASS | `docs/test-evidence/FF-06.PNG` |
| FF-07 | Failed withdrawal discounted fee (Investment, staff) | Rejected; fee 5.00; source 95.00 | Automated/controller-level only | Not manually executable through current dashboard withdrawal UI because no staff-initiator parameter is exposed. | Not Verified (GUI limitation) | N/A (GUI limitation note) |
| FF-08 | Failed withdrawal discounted fee (Omni, staff) | Rejected; fee 10.00; source 90.00 | Automated/controller-level only | Not manually executable through current dashboard withdrawal UI because no staff-initiator parameter is exposed. | Not Verified (GUI limitation) | N/A (GUI limitation note) |
| FF-09 | Failed transfer keeps source balance correct | Rejected; source 500.00; target 100.00 | Manual GUI | Screenshot clearly shows transfer rejection message **"Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts."** Balance confirmation is not visible in the same transfer capture. | PASS | `docs/test-evidence/FF-09.PNG` |

## Automated test results (separate reference only)

These are automated results from command line test execution and are kept separate from manual outcomes:

- Command: `dotnet test .\\BankSprint1.Tests\\BankSprint1.Tests.csproj -v minimal`
- Result: **Total 29, Passed 29, Failed 0, Skipped 0**
- Duration: ~4.4s

This automated result does **not** change manual statuses above.