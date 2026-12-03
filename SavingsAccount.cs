using System;

class SavingsAccount : Account
{
    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override bool Withdraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            return true;
        }
        return false;
    }
}
