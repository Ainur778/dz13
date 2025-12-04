public interface IState
{
    void SelectTicket();
    void InsertMoney();
    void DispenseTicket();
    void Cancel();
}

public class TicketMachine
{
    public IState IdleState { get; }
    public IState WaitingForMoneyState { get; }
    public IState MoneyReceivedState { get; }
    public IState TicketDispensedState { get; }
    public IState TransactionCanceledState { get; }

    public IState CurrentState { get; set; }

    public TicketMachine()
    {
        IdleState = new IdleState(this);
        WaitingForMoneyState = new WaitingForMoneyState(this);
        MoneyReceivedState = new MoneyReceivedState(this);
        TicketDispensedState = new TicketDispensedState(this);
        TransactionCanceledState = new TransactionCanceledState(this);

        CurrentState = IdleState;
    }

    public void SelectTicket() => CurrentState.SelectTicket();
    public void InsertMoney() => CurrentState.InsertMoney();
    public void DispenseTicket() => CurrentState.DispenseTicket();
    public void Cancel() => CurrentState.Cancel();
}

public class IdleState : IState
{
    private readonly TicketMachine _machine;

    public IdleState(TicketMachine machine) => _machine = machine;

    public void SelectTicket()
    {
        Console.WriteLine("Билет выбран. Ожидание внесения денег.");
        _machine.CurrentState = _machine.WaitingForMoneyState;
    }

    public void InsertMoney() => Console.WriteLine("Выберите билет сначала.");
    public void DispenseTicket() => Console.WriteLine("Недоступно.");
    public void Cancel() => Console.WriteLine("Нечего отменять.");
}

public class WaitingForMoneyState : IState
{
    private readonly TicketMachine _machine;

    public WaitingForMoneyState(TicketMachine machine) => _machine = machine;

    public void InsertMoney()
    {
        Console.WriteLine("Деньги внесены.");
        _machine.CurrentState = _machine.MoneyReceivedState;
    }

    public void SelectTicket() => Console.WriteLine("Билет уже выбран.");
    public void DispenseTicket() => Console.WriteLine("Недостаточно средств.");
    public void Cancel()
    {
        Console.WriteLine("Покупка отменена.");
        _machine.CurrentState = _machine.TransactionCanceledState;
    }
}

public class MoneyReceivedState : IState
{
    private readonly TicketMachine _machine;

    public MoneyReceivedState(TicketMachine machine) => _machine = machine;

    public void DispenseTicket()
    {
        Console.WriteLine("Билет выдан.");
        _machine.CurrentState = _machine.TicketDispensedState;
    }

    public void InsertMoney() => Console.WriteLine("Деньги уже внесены.");
    public void SelectTicket() => Console.WriteLine("Билет уже выбран.");
    public void Cancel()
    {
        Console.WriteLine("Покупка отменена.");
        _machine.CurrentState = _machine.TransactionCanceledState;
    }
}

public class TicketDispensedState : IState
{
    private readonly TicketMachine _machine;

    public TicketDispensedState(TicketMachine machine) => _machine = machine;

    public void SelectTicket() => Console.WriteLine("Операция завершена.");
    public void InsertMoney() => Console.WriteLine("Операция завершена.");
    public void DispenseTicket() => Console.WriteLine("Билет уже выдан.");
    public void Cancel() => Console.WriteLine("Отмена невозможна.");
}

public class TransactionCanceledState : IState
{
    private readonly TicketMachine _machine;

    public TransactionCanceledState(TicketMachine machine) => _machine = machine;

    public void SelectTicket() => Console.WriteLine("Ожидание нового выбора.");
    public void InsertMoney() => Console.WriteLine("Транзакция отменена.");
    public void DispenseTicket() => Console.WriteLine("Билет не выдается.");
    public void Cancel() => Console.WriteLine("Уже отменено.");
}
