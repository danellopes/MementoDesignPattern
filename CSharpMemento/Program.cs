using static System.Console;

public class Memento
{
    public int Balance {get;}

    public Memento(int balance)
    {
        Balance = balance;
    }
}

public class BankAccount
{
    private int Balance;
    private List<Memento> Changes = new List<Memento>();
    private int Current;
    public BankAccount(int balance)
    {
        this.Balance = balance;
        Changes.Add(new Memento(balance));
        Current = 0;
    }

    public Memento Deposit(int amount)
    {
        Balance += amount;
        var m = new Memento(Balance);
        Changes.Add(m);
        ++Current;
        return m;
    }

    public Memento Restore(Memento m)
    {
        if(m != null)
        {
            Balance = m.Balance;
            Changes.Add(m);
            return m;
        }

        return null;
    }

    public Memento Undo()
    {
        if(Current > 0)
        {
            var m = Changes[--Current];
            Balance = m.Balance;
            return m;
        }

        return null;
    }

    public Memento Redo()
    {
        if(Current + 1 < Changes.Count)
        {
            var m = Changes[++Current];
            Balance = m.Balance;
            return m;
        }

        return null;
    }

    public override string ToString()
    {
        return $"balance: {Balance}";
    }
}

class Demo
{
    static void Main(string[] args)
    {
        var ba = new BankAccount(100);
        ba.Deposit(50);
        ba.Deposit(25);
        WriteLine(ba);

        ba.Undo();
        WriteLine($"Undo 1: {ba}");

        ba.Undo();
        WriteLine($"Undo 2: {ba}");

        ba.Redo();
        WriteLine($"Redo: {ba}");
    }
}