public class BankAccount {
    private Integer balance;
    private List<Memento> changes = new List<Memento>();
    private Integer current;
    
    public BankAccount(Integer balance)
    {
        this.balance = balance;
        this.changes.add(new Memento(balance));
        this.current = 0;
    }

    public Memento deposit(Integer amount)
    {
        this.balance += amount;
        Memento m = new Memento(this.balance);
        this.changes.add(m);
        ++this.current;
        return m;
    }

    public Memento restore(Memento m)
    {
        if(m != null)
        {
            this.balance = m.balance;
            this.changes.add(m);
            return m;
        }

        return null;
    }

    public Memento undo()
    {
        if(this.current > 0)
        {
            Memento m = this.changes[--current];
            this.balance = m.balance;
            return m;
        }

        return null;
    }

    public Memento redo()
    {
        if(this.current + 1 < this.changes.size())
        {
            Memento m = this.changes[++current];
            this.balance = m.balance;
            return m;
        }

        return null;
    }

    public override String toString()
    {
        return 'balance: ' + this.balance;
    }
}