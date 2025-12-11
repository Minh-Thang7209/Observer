namespace Observer
{
     class ConcreteObserverB : IObserver
    {
        public void Update(ISubject subject)
        {
            var state = (subject as Subject).State;
            if (state == 0 || state >= 2)
            {
                Console.WriteLine("ConcreteObserverB: Reacted to the event.");
            }
        }
    }
}