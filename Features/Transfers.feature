Feature: Transfers between customer accounts
  To move money safely inside a customer's portfolio
  As a banking system
  I want transfers to follow customer ownership and account rules

  Background:
	Given customer 1001 exists with the following accounts
	  | AccountId | AccountType | AccountName | Balance | OverdraftLimit | FailedFee |
	  | 101       | Everyday    | Everyday A  | 500.00  | 0.00           | 0.00      |
	  | 102       | Everyday    | Everyday B  | 100.00  | 0.00           | 0.00      |
	  | 103       | Omni        | Omni A      | 100.00  | 200.00         | 20.00     |
	And customer 2002 exists with the following accounts
	  | AccountId | AccountType | AccountName | Balance | OverdraftLimit | FailedFee |
	  | 201       | Everyday    | Everyday C  | 100.00  | 0.00           | 0.00      |

  Scenario: Successful transfer between two accounts belonging to the same customer
	Given customer 1001 owns source account 101 and target account 102
	When customer 1001 transfers 150.00 from account 101 to account 102
	Then the transfer is successful
	And account 101 balance becomes 350.00
	And account 102 balance becomes 250.00

  Scenario: Transfer between different customers is rejected
	Given source account 101 belongs to customer 1001
	And target account 201 belongs to customer 2002
	When customer 1001 transfers 50.00 from account 101 to account 201
	Then the transfer is rejected
	And the error message contains "Target account was not found for this customer."
	And account 101 balance remains 500.00
	And account 201 balance remains 100.00

  Scenario Outline: Transfer is rejected when source account cannot provide funds
	Given customer 1001 owns source account <SourceAccountId> and target account 102
	When customer 1001 transfers <Amount> from account <SourceAccountId> to account 102
	Then the transfer is rejected
	And the error message contains "<ExpectedMessage>"
	And account <SourceAccountId> balance becomes <ExpectedSourceBalance>
	And account 102 balance remains 100.00

	Examples:
	  | SourceAccountId | Amount | ExpectedMessage                                                | ExpectedSourceBalance |
	  | 101             | 700.00 | Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts. | 500.00                |
	  | 101             | 0.00   | Transfer amount must be positive.                              | 500.00                |

  Scenario: Everyday account overdraft is rejected
	Given customer 1001 owns everyday account 101 with balance 500.00
	When customer 1001 withdraws 600.00 from account 101
	Then the withdrawal is rejected
	And the error message contains "Overdraft is not allowed for Everyday accounts."
	And account 101 balance remains 500.00

  Scenario: Omni account transfer uses overdraft facility
	Given customer 1001 owns source account 103 and target account 102
	And account 103 has balance 100.00 and overdraft limit 200.00
	When customer 1001 transfers 250.00 from account 103 to account 102
	Then the transfer is successful
	And account 103 balance becomes -150.00
	And account 102 balance becomes 350.00
