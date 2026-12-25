namespace Behavioral
{
    interface IMachineState
    {
        void SelectItem(VendingMachine context, string itemCode);
        void InsertCoin(VendingMachine context, double amount);
        void DispenseItem(VendingMachine context);
    }

    class IdleState : IMachineState
    {
        public void SelectItem(VendingMachine context, string itemCode)
        {
            Console.WriteLine("Item selected: " + itemCode);
            context.SetSelectedItem(itemCode);
            context.SetState(new ItemSelectedState());
        }

        public void InsertCoin(VendingMachine context, double amount)
        {
            Console.WriteLine("Please select an item before inserting coins.");
        }

        public void DispenseItem(VendingMachine context)
        {
            Console.WriteLine("No item selected. Nothing to dispense.");
        }
    }

    class ItemSelectedState : IMachineState
    {
        public void SelectItem(VendingMachine context, string itemCode)
        {
            Console.WriteLine("Item already selected: " + context.SelectedItem);
        }

        public void InsertCoin(VendingMachine context, double amount)
        {
            Console.WriteLine("Inserted $" + amount + " for item: " + context.SelectedItem);
            context.SetInsertedAmount(amount);
            context.SetState(new HasMoneyState());
        }

        public void DispenseItem(VendingMachine context)
        {
            Console.WriteLine("Insert coin before dispensing.");
        }
    }

    class HasMoneyState : IMachineState
    {
        public void SelectItem(VendingMachine context, string itemCode)
        {
            Console.WriteLine("Cannot change item after inserting money.");
        }

        public void InsertCoin(VendingMachine context, double amount)
        {
            Console.WriteLine("Money already inserted.");
        }

        public void DispenseItem(VendingMachine context)
        {
            Console.WriteLine("Dispensing item: " + context.SelectedItem);
            context.SetState(new DispensingState());
            Console.WriteLine("Item dispensed successfully.");
            context.Reset();
        }
    }

    class DispensingState : IMachineState
    {
        public void SelectItem(VendingMachine context, string itemCode)
        {
            Console.WriteLine("Please wait, dispensing in progress.");
        }

        public void InsertCoin(VendingMachine context, double amount)
        {
            Console.WriteLine("Please wait, dispensing in progress.");
        }

        public void DispenseItem(VendingMachine context)
        {
            Console.WriteLine("Already dispensing. Please wait.");
        }
    }

    class VendingMachine
    {
        public IMachineState CurrentState { get; private set; }
        public string SelectedItem { get; private set; } = "";
        public double InsertedAmount { get; private set; } = 0.0;

        public VendingMachine()
        {
            CurrentState = new IdleState();
        }

        public void SetState(IMachineState newState)
        {
            CurrentState = newState;
        }

        public void SetSelectedItem(string itemCode)
        {
            SelectedItem = itemCode;
        }

        public void SetInsertedAmount(double amount)
        {
            InsertedAmount = amount;
        }
        public void SelectItem(string itemCode)
        {
            CurrentState.SelectItem(this, itemCode);
        }

        public void InsertCoin(double amount)
        {
            CurrentState.InsertCoin(this, amount);
        }

        public void DispenseItem()
        {
            CurrentState.DispenseItem(this);
        }

        public void Reset()
        {
            SelectedItem = "";
            InsertedAmount = 0.0;
            CurrentState = new IdleState();
        }

    }


    internal class State
    {
        //public static void Main()
        //{
        //    VendingMachine vm = new VendingMachine();

        //    vm.InsertCoin(1.0);   // Rejected: no item selected
        //    vm.SelectItem("A1");  // Transitions to ItemSelectedState
        //    vm.InsertCoin(1.5);   // Transitions to HasMoneyState
        //    vm.DispenseItem();    // Dispenses, resets to IdleState

        //    Console.WriteLine("--- Second Transaction ---");
        //    vm.SelectItem("B2");
        //    vm.InsertCoin(2.0);
        //    vm.DispenseItem();
        //}
    }
}
