/// CONSTRAINT för att inte låta överföringar vara mindre än 0 och inte överföra rån och till samma konto
ALTER TABLE Transactions
ADD CONSTRAINT constraint_check_transactions_amount_positive check ( Amount > 0),
ADD CONSTRAINT constraint_check_transactions_different_account check
( FromBankAccountId is null or ToBankAccountId is null or FromBankAccountId <> ToBankAccountId);

// constraint för ticket system
gör en trigger som sätter createdat till CURRENT_TIME
gör att ticket inte kan vara null på både adminaccountid och useraccountid bara en av dem;
set profiling?? ;

ADD CONSTRAINT checkk_ticket_single_sender
CHECK (
(UserAccountId IS NOT NULL AND AdminAccountId IS NULL)
OR
(UserAccountId IS NULL AND AdminAccountId IS NOT NULL)
);