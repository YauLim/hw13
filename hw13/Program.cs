namespace TicketVendingMachine
{
    public interface IState
    {
        void SelectTicket(TicketMachine machine);
        void InsertMoney(TicketMachine machine);
        void DispenseTicket(TicketMachine machine);
        void CancelTransaction(TicketMachine machine);
    }

    public class TicketMachine
    {
        public IState CurrentState { get; set; }
        public TicketMachine()
        {
            CurrentState = new IdleState();
            Console.WriteLine("Автомат включен. Готов к работе.");
        }
        public void SelectTicket() => CurrentState.SelectTicket(this);
        public void InsertMoney() => CurrentState.InsertMoney(this);
        public void DispenseTicket() => CurrentState.DispenseTicket(this);
        public void CancelTransaction() => CurrentState.CancelTransaction(this);
    }
    public class IdleState : IState
    {
        public void SelectTicket(TicketMachine machine)
        {
            Console.WriteLine("Билет выбран. Ожидаю оплату...");
            machine.CurrentState = new WaitingForMoneyState();
        }
        public void InsertMoney(TicketMachine machine)
        {
            Console.WriteLine("Сначала выберите билет!");
        }
        public void DispenseTicket(TicketMachine machine)
        {
            Console.WriteLine("Нечего выдавать. Выберите билет.");
        }
        public void CancelTransaction(TicketMachine machine)
        {
            Console.WriteLine("Нечего отменять.");
        }
    }

    public class WaitingForMoneyState : IState
    {
        public void SelectTicket(TicketMachine machine)
        {
            Console.WriteLine("Билет уже выбран. Внесите деньги.");
        }
        public void InsertMoney(TicketMachine machine)
        {
            Console.WriteLine("Деньги приняты.");
            machine.CurrentState = new MoneyReceivedState();
        }
        public void DispenseTicket(TicketMachine machine)
        {
            Console.WriteLine("Сначала внесите оплату!");
        }
        public void CancelTransaction(TicketMachine machine)
        {
            Console.WriteLine("Отмена операции...");
            machine.CurrentState = new TransactionCanceledState();
            machine.CurrentState.CancelTransaction(machine); 
        }
    }

    public class MoneyReceivedState : IState
    {
        public void SelectTicket(TicketMachine machine)
        {
            Console.WriteLine("Билет уже оплачен. Ожидайте выдачи.");
        }
        public void InsertMoney(TicketMachine machine)
        {
            Console.WriteLine("Сумма уже внесена полностью.");
        }
        public void DispenseTicket(TicketMachine machine)
        {
            Console.WriteLine("Печать билета... Пожалуйста, подождите.");
            machine.CurrentState = new TicketDispensedState();
            machine.CurrentState.DispenseTicket(machine); 
        }
        public void CancelTransaction(TicketMachine machine)
        {
            Console.WriteLine("Oтмена операции. Возврат средств...");
            machine.CurrentState = new TransactionCanceledState();
            machine.CurrentState.CancelTransaction(machine);
        }
    }
    public class TicketDispensedState : IState
    {
        public void SelectTicket(TicketMachine machine) => Console.WriteLine("Заберите билет.");
        public void InsertMoney(TicketMachine machine) => Console.WriteLine("Заберите билет.");
        public void DispenseTicket(TicketMachine machine)
        {
            Console.WriteLine("УСПЕШНО, cпасибо за покупку!");
            machine.CurrentState = new IdleState();
        }
        public void CancelTransaction(TicketMachine machine) => Console.WriteLine("Уже поздно отменять, билет выдан.");
    }
    public class TransactionCanceledState : IState
    {
        public void SelectTicket(TicketMachine machine) { }
        public void InsertMoney(TicketMachine machine) { }
        public void DispenseTicket(TicketMachine machine) { }
        public void CancelTransaction(TicketMachine machine)
        {
            Console.WriteLine("ТРАНЗАКЦИЯ СБРОШЕНА");
            machine.CurrentState = new IdleState();
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            TicketMachine atm = new TicketMachine();
            atm.SelectTicket();   
            atm.InsertMoney();  
            atm.DispenseTicket(); 

            atm.SelectTicket();      
            atm.CancelTransaction(); 
            
            atm.SelectTicket();      
            atm.InsertMoney();       
            atm.CancelTransaction();  
            
            atm.InsertMoney();     
            atm.DispenseTicket();     
            
            Console.ReadLine();
        }
    }
}