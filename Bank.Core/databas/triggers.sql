DELIMITER //
//den skall se till att vid varje ny transaktion som skapas (inserts) skall autmatiskt balanceattransaktion sättas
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


CREATE TRIGGER LogUpdatedAtOnUpdate
BEFORE UPDATE ON SupportTicket
FOR EACH ROW
BEGIN
    DECLARE CurTime DATETIME;
    SET CurTime = CURRENT_TIMESTAMP;
    SET NEW.UpdatedAt = CurTime;
END;
