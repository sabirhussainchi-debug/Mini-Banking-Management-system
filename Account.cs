using System;

abstract class Account
{
    public int AccountId { get; set; }
    public decimal Balance { get; protected set; }

    public abstract void Deposit(decimal amount);
    public abstract bool Withdraw(decimal amount);
}

