namespace Behavioral
{
    public sealed record FitnessDataSnapshot(int Steps, int ActiveMinutes, int Calories);

    interface IFitnessDataObserver
    {
        void Update(FitnessDataSnapshot data);
    }

    interface IFitnessDataSubject
    {
        void RegisterObserver(IFitnessDataObserver observer);
        void RemoveObserver(IFitnessDataObserver observer);
        void NotifyObservers(FitnessDataSnapshot data);
    }

    class FitnessData : IFitnessDataSubject
    {
        public int Steps { get; private set; }
        public int ActiveMinutes { get; private set; }
        public int Calories { get; private set; }

        private readonly HashSet<IFitnessDataObserver> _observers = [];
        private readonly Lock _lock = new();

        public void NotifyObservers(FitnessDataSnapshot data)
        {
            IFitnessDataObserver[] snapshot;

            lock (_lock)
            {
                snapshot = _observers.ToArray();
            }

            foreach (var observer in snapshot)
            {
                observer.Update(data);
            }
        }
        public void RegisterObserver(IFitnessDataObserver observer)
        {
            ArgumentNullException.ThrowIfNull(observer);

            lock(_lock)
            {
                _observers.Add(observer);
            }
        }

        public void RemoveObserver(IFitnessDataObserver observer)
        {
            ArgumentNullException.ThrowIfNull(observer);

            lock(_lock)
            {
                _observers.Remove(observer);
            }
        }

        public void NewFitnessDataPushed(int steps, int activeMinutes, int calories)
        {
            FitnessDataSnapshot data;

            lock (_lock)
            {
                Steps = steps;
                ActiveMinutes = activeMinutes;
                Calories = calories;

                data = new FitnessDataSnapshot(Steps, ActiveMinutes, Calories);
            }

            NotifyObservers(data);

        }

        public void DailyReset()
        {
            FitnessDataSnapshot data;

            lock (_lock)
            {
                Steps = 0;
                ActiveMinutes = 0;
                Calories = 0;

                data = new FitnessDataSnapshot(Steps, ActiveMinutes, Calories);
            }

            Console.WriteLine("FitnessData: Daily reset performed.");
            NotifyObservers(data);
        }
    }

    class LiveActivityDisplay : IFitnessDataObserver
    {
        public void Update(FitnessDataSnapshot data)
        {
            Console.WriteLine($"Live Display -> Steps: {data.Steps} | Active Minutes: {data.ActiveMinutes} | Calories: {data.Calories}");
        }
    }

    class ProgressLogger : IFitnessDataObserver
    {
        public void Update(FitnessDataSnapshot data)
        {
            Console.WriteLine($"Logger -> Saving to DB: Steps={data.Steps}, ActiveMinutes={data.ActiveMinutes}, Calories={data.Calories}");
        }
    }
    
    class GoalNotifier : IFitnessDataObserver
    {
        public int StepGoal { get; private set; } = 10000;
        public bool GoalReached { get; private set; } = false;

        public void Update(FitnessDataSnapshot data)
        {
            if (data.Steps >= StepGoal && !GoalReached)
            {
                Console.WriteLine($"Notifier -> 🎉 Goal Reached! You've hit {StepGoal} steps!");
                GoalReached = true;
            }
        }

        public void Reset()
        {
            GoalReached = false;
        }
    }

    class Observer
    {
        //static void Main()
        //{
        //    FitnessData fitnessData = new();

        //    LiveActivityDisplay display = new();
        //    ProgressLogger logger = new();
        //    GoalNotifier notifier = new();

        //    // Register observers
        //    fitnessData.RegisterObserver(display);
        //    fitnessData.RegisterObserver(logger);
        //    fitnessData.RegisterObserver(notifier);

        //    // Simulate updates
        //    fitnessData.NewFitnessDataPushed(500, 5, 20);
        //    Console.WriteLine();
        //    fitnessData.NewFitnessDataPushed(9800, 85, 350);
        //    Console.WriteLine();
        //    fitnessData.NewFitnessDataPushed(10100, 90, 380);
        //    Console.WriteLine();

        //    // Remove logger and reset notifier
        //    fitnessData.RemoveObserver(logger);
        //    notifier.Reset();
        //    fitnessData.DailyReset();
        //}
    }
}
