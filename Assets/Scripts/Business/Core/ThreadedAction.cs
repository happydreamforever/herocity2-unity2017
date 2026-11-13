using System;
using System.Threading;
using System.Collections;
public class ThreadedAction
{
    private bool _isDone = false;
    public ThreadedAction(Action action)
    {
        var thread = new Thread(() =>
        {
            if (action != null)
                action();
            _isDone = true;
        });
        thread.Start();
    }

    public IEnumerator WaitForComplete()
    {
        while (!_isDone)
            yield return null;
    }
}
