BankAccount ba = new BankAccount(100);
ba.deposit(50);
ba.deposit(25);
System.debug(ba);

ba.undo();
System.debug('Undo 1 - ' + ba);

ba.undo();
System.debug('Undo 2 - ' + ba);

ba.redo();
System.debug('Redo - ' + ba);