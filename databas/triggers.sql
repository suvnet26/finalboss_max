DELIMITER //
create trigger LogActiveBalanceOnTransaction
    before insert on Transactions
    for each row
    begin
        declare CurBalance decimal (10,2);
        select BankAccount.Balance into CurBalance
        from BankAccount where BankAccount.Id = COALESCE(NEW.FromBankAccountId, NEW.ToBankAccountId);
        SET NEW.BalanceAtTransaction = CurBalance;
    end //
delimiter ;